using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace ShopApi.Analyzers;

/// Luật đặt tên:
///  SHOP003 — tên biến / tham số dài ít nhất 2 ký tự (discard `_` được phép).
///  SHOP004 — biến cục bộ, tham số hàm, tham số lambda viết snake_case.
///  SHOP005 — tên hàm (method, local function) viết PascalCase.
///  SHOP006 — tên kiểu bool có tiền tố is / has / can / should / was / will / are / does / need
///            (biến, tham số: is_received; thuộc tính, field: IsReceived).
/// Tham số của record / primary constructor không theo SHOP003, SHOP004 (đó là tên thuộc tính), vẫn theo SHOP006.
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NamingAnalyzer : DiagnosticAnalyzer
{
    public const string ShortNameId = "SHOP003";
    public const string SnakeCaseId = "SHOP004";
    public const string PascalCaseId = "SHOP005";
    public const string BoolPrefixId = "SHOP006";

    private const string Prefixes = "is|has|can|should|was|will|are|does|need";

    private static readonly Regex SnakeCase = new("^[a-z][a-z0-9]*(_[a-z0-9]+)*$");
    private static readonly Regex PascalCase = new("^[A-Z][A-Za-z0-9]*$");
    private static readonly Regex SnakeBool = new("^(" + Prefixes + ")(_[a-z0-9]+)+$");
    private static readonly Regex PascalBool = new("^(Is|Has|Can|Should|Was|Will|Are|Does|Need)[A-Z0-9]");

    private static readonly DiagnosticDescriptor ShortName = Rule(ShortNameId,
        "Tên quá ngắn", "Tên '{0}' phải dài ít nhất 2 ký tự");
    private static readonly DiagnosticDescriptor NotSnakeCase = Rule(SnakeCaseId,
        "Biến / tham số phải viết snake_case", "Tên '{0}' phải viết snake_case (vd order_lines)");
    private static readonly DiagnosticDescriptor NotPascalCase = Rule(PascalCaseId,
        "Tên hàm phải viết PascalCase", "Tên hàm '{0}' phải viết PascalCase (vd CalculatePrice)");
    private static readonly DiagnosticDescriptor NoBoolPrefix = Rule(BoolPrefixId,
        "Tên kiểu bool phải có tiền tố", "Tên '{0}' kiểu bool phải bắt đầu bằng is / has / can / should / was / will / are / does / need ({1})");

    private static DiagnosticDescriptor Rule(string id, string title, string message)
        => new(id, title, message, "Naming", DiagnosticSeverity.Error, isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
        => ImmutableArray.Create(ShortName, NotSnakeCase, NotPascalCase, NoBoolPrefix);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeParameter, SyntaxKind.Parameter);
        context.RegisterSyntaxNodeAction(AnalyzeLocalDeclarator, SyntaxKind.VariableDeclarator);
        context.RegisterSyntaxNodeAction(AnalyzeDesignation, SyntaxKind.SingleVariableDesignation);
        context.RegisterSyntaxNodeAction(AnalyzeForEach, SyntaxKind.ForEachStatement);
        context.RegisterSyntaxNodeAction(AnalyzeCatch, SyntaxKind.CatchDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeProperty, SyntaxKind.PropertyDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeMethod, SyntaxKind.MethodDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeLocalFunction, SyntaxKind.LocalFunctionStatement);
    }

    private static void AnalyzeParameter(SyntaxNodeAnalysisContext ctx)
    {
        var parameter = (ParameterSyntax)ctx.Node;
        if (parameter.Identifier.IsMissing || parameter.Identifier.ValueText == "_")
            return;
        if (ctx.SemanticModel.GetDeclaredSymbol(parameter) is not IParameterSymbol symbol)
            return;

        // Tham số của record / primary constructor là tên thuộc tính: chỉ áp luật bool (dạng PascalCase).
        if (parameter.Parent?.Parent is TypeDeclarationSyntax)
        {
            if (IsBool(symbol.Type))
                CheckPascalBool(ctx, parameter.Identifier);
            return;
        }

        CheckFunctionScopeName(ctx, parameter.Identifier, symbol.Type);
    }

    private static void AnalyzeLocalDeclarator(SyntaxNodeAnalysisContext ctx)
    {
        var declarator = (VariableDeclaratorSyntax)ctx.Node;
        var symbol = ctx.SemanticModel.GetDeclaredSymbol(declarator);
        switch (symbol)
        {
            case ILocalSymbol local:
                CheckFunctionScopeName(ctx, declarator.Identifier, local.Type);
                break;
            case IFieldSymbol field when IsBool(field.Type) && !field.IsImplicitlyDeclared:
                CheckPascalBool(ctx, declarator.Identifier);
                break;
        }
    }

    private static void AnalyzeDesignation(SyntaxNodeAnalysisContext ctx)
    {
        var designation = (SingleVariableDesignationSyntax)ctx.Node;
        if (ctx.SemanticModel.GetDeclaredSymbol(designation) is ILocalSymbol local)
            CheckFunctionScopeName(ctx, designation.Identifier, local.Type);
    }

    private static void AnalyzeForEach(SyntaxNodeAnalysisContext ctx)
    {
        var loop = (ForEachStatementSyntax)ctx.Node;
        if (ctx.SemanticModel.GetDeclaredSymbol(loop) is ILocalSymbol local)
            CheckFunctionScopeName(ctx, loop.Identifier, local.Type);
    }

    private static void AnalyzeCatch(SyntaxNodeAnalysisContext ctx)
    {
        var declaration = (CatchDeclarationSyntax)ctx.Node;
        if (declaration.Identifier.IsKind(SyntaxKind.None) || declaration.Identifier.IsMissing)
            return;
        if (ctx.SemanticModel.GetDeclaredSymbol(declaration) is ILocalSymbol local)
            CheckFunctionScopeName(ctx, declaration.Identifier, local.Type);
    }

    private static void AnalyzeProperty(SyntaxNodeAnalysisContext ctx)
    {
        var property = (PropertyDeclarationSyntax)ctx.Node;
        if (property.ExplicitInterfaceSpecifier is not null)
            return;
        if (ctx.SemanticModel.GetDeclaredSymbol(property) is IPropertySymbol symbol && IsBool(symbol.Type) && !symbol.IsOverride)
            CheckPascalBool(ctx, property.Identifier);
    }

    private static void AnalyzeMethod(SyntaxNodeAnalysisContext ctx)
    {
        var method = (MethodDeclarationSyntax)ctx.Node;
        if (method.ExplicitInterfaceSpecifier is not null)
            return;
        CheckPascalName(ctx, method.Identifier);
    }

    private static void AnalyzeLocalFunction(SyntaxNodeAnalysisContext ctx)
        => CheckPascalName(ctx, ((LocalFunctionStatementSyntax)ctx.Node).Identifier);

    /// Biến cục bộ, tham số hàm, tham số lambda: dài ≥ 2, snake_case, bool có tiền tố (snake).
    private static void CheckFunctionScopeName(SyntaxNodeAnalysisContext ctx, SyntaxToken identifier, ITypeSymbol type)
    {
        var name = identifier.ValueText;
        if (name == "_" || name.Length == 0)
            return;

        if (name.Length < 2)
            Report(ctx, ShortName, identifier);
        if (!SnakeCase.IsMatch(name))
            Report(ctx, NotSnakeCase, identifier);
        if (IsBool(type) && !SnakeBool.IsMatch(name))
            Report(ctx, NoBoolPrefix, identifier, "vd is_received");
    }

    private static void CheckPascalBool(SyntaxNodeAnalysisContext ctx, SyntaxToken identifier)
    {
        var name = identifier.ValueText.TrimStart('_');
        var pascal = name.Length == 0 ? name : char.ToUpperInvariant(name[0]) + name.Substring(1);
        if (!PascalBool.IsMatch(pascal))
            Report(ctx, NoBoolPrefix, identifier, "vd IsReceived");
    }

    private static void CheckPascalName(SyntaxNodeAnalysisContext ctx, SyntaxToken identifier)
    {
        if (!PascalCase.IsMatch(identifier.ValueText))
            Report(ctx, NotPascalCase, identifier);
    }

    private static bool IsBool(ITypeSymbol type)
        => type.SpecialType == SpecialType.System_Boolean
           || (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
               && nullable.TypeArguments.FirstOrDefault()?.SpecialType == SpecialType.System_Boolean);

    private static void Report(SyntaxNodeAnalysisContext ctx, DiagnosticDescriptor rule, SyntaxToken identifier, string hint = "")
        => ctx.ReportDiagnostic(Diagnostic.Create(rule, identifier.GetLocation(), identifier.ValueText, hint));
}
