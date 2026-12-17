using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace ShopApi.Analyzers;

/// SHOP001 (API-AD-4): class nằm trong ShopApi.Features.&lt;A&gt;.Domain chỉ được khởi tạo từ code trong ShopApi.Features.&lt;A&gt;.
/// "Khởi tạo" gồm: new (kể cả new() rút gọn), và gọi static method của class đó trả về chính class đó (factory).
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DomainCreationAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "SHOP001";

    private const string FeaturesPrefix = "ShopApi.Features.";

    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        title: "Không khởi tạo domain của feature khác",
        messageFormat: "Không được khởi tạo '{0}' (Domain của feature {1}) từ ngoài feature {1}; dùng interface công khai của feature đó (API-AD-4)",
        category: "Architecture",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Domain của một feature chỉ được tạo bên trong chính feature đó. Feature khác dùng interface công khai ghi trong codebase.md.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterOperationAction(ctx =>
        {
            var creation = (IObjectCreationOperation)ctx.Operation;
            Check(ctx, creation.Type as INamedTypeSymbol);
        }, OperationKind.ObjectCreation);

        context.RegisterOperationAction(ctx =>
        {
            var method = ((IInvocationOperation)ctx.Operation).TargetMethod;
            var isFactory = method.IsStatic
                && SymbolEqualityComparer.Default.Equals(method.ReturnType.OriginalDefinition, method.ContainingType.OriginalDefinition);
            if (isFactory)
                Check(ctx, method.ContainingType);
        }, OperationKind.Invocation);
    }

    private static void Check(OperationAnalysisContext ctx, INamedTypeSymbol? created)
    {
        if (created is null)
            return;

        var owner = DomainOwner(created.ContainingNamespace);
        if (owner is null)
            return;

        var caller = FeatureOf(ctx.ContainingSymbol.ContainingNamespace);
        if (caller == owner)
            return;

        ctx.ReportDiagnostic(Diagnostic.Create(Rule, ctx.Operation.Syntax.GetLocation(), created.Name, owner));
    }

    /// Tên feature nếu namespace là ShopApi.Features.&lt;A&gt;.Domain hoặc con của nó; còn lại null.
    private static string? DomainOwner(INamespaceSymbol? ns)
    {
        var parts = FeatureParts(ns);
        return parts is { Length: >= 2 } && parts[1] == "Domain" ? parts[0] : null;
    }

    /// Tên feature nếu namespace nằm trong ShopApi.Features.&lt;A&gt;; còn lại null (shared, Program...).
    private static string? FeatureOf(INamespaceSymbol? ns)
    {
        var parts = FeatureParts(ns);
        return parts is { Length: >= 1 } ? parts[0] : null;
    }

    private static string[]? FeatureParts(INamespaceSymbol? ns)
    {
        var name = ns is null || ns.IsGlobalNamespace ? "" : ns.ToDisplayString();
        return name.StartsWith(FeaturesPrefix, System.StringComparison.Ordinal)
            ? name.Substring(FeaturesPrefix.Length).Split('.')
            : null;
    }
}
