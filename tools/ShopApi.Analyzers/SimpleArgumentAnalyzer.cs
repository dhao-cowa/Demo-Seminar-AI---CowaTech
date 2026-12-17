using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace ShopApi.Analyzers;

/// SHOP002: đối số truyền vào hàm / constructor phải là giá trị đơn giản, không xử lý dữ liệu tại chỗ.
/// Được: biến, tham số, field, thuộc tính (kể cả ?.), hằng, nameof, typeof, this, default, lambda, method group.
/// Không được (phải tách ra biến có tên trước): gọi hàm, new, phép tính, ??, ?:, ép kiểu, await, chuỗi nội suy...
/// Chuỗi gọi nối tiếp (a.Select(...).ToList()) vẫn được: phần đứng trước dấu chấm không phải đối số.
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SimpleArgumentAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "SHOP002";

    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        title: "Đối số không được xử lý dữ liệu tại chỗ",
        messageFormat: "Đối số '{0}' có xử lý dữ liệu (gọi hàm, new, phép tính...); tách ra một biến có tên rồi truyền biến vào",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Không viết hàm trong hàm hay xử lý dữ liệu ở chỗ truyền đối số; mỗi bước xử lý gán vào một biến có tên.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterOperationAction(AnalyzeArgument, OperationKind.Argument);
    }

    private static void AnalyzeArgument(OperationAnalysisContext ctx)
    {
        var argument = (IArgumentOperation)ctx.Operation;

        // params dạng mở rộng: Roslyn gói các phần tử vào một mảng ngầm; kiểm từng phần tử người viết truyền vào.
        if (argument.ArgumentKind == ArgumentKind.ParamArray && argument.Value is IArrayCreationOperation { IsImplicit: true } array)
        {
            foreach (var element in array.Initializer?.ElementValues ?? ImmutableArray<IOperation>.Empty)
                Report(ctx, element);
            return;
        }

        if (argument.IsImplicit || argument.ArgumentKind == ArgumentKind.DefaultValue)
            return;

        // `a` trong a.Extension(...) là receiver, không phải đối số người viết truyền vào.
        if (IsExtensionReceiver(argument))
            return;

        Report(ctx, argument.Value);
    }

    private static void Report(OperationAnalysisContext ctx, IOperation value)
    {
        if (IsSimple(value))
            return;

        ctx.ReportDiagnostic(Diagnostic.Create(Rule, value.Syntax.GetLocation(), value.Syntax.ToString()));
    }

    private static bool IsExtensionReceiver(IArgumentOperation argument)
        => argument.Parent is IInvocationOperation { TargetMethod.IsExtensionMethod: true } invocation
           && argument.Parameter is { Ordinal: 0 }
           && invocation.Instance is null;

    private static bool IsSimple(IOperation value)
    {
        switch (value)
        {
            case IConversionOperation { IsImplicit: true } conversion:
                return IsSimple(conversion.Operand);
            case ILocalReferenceOperation:
            case IParameterReferenceOperation:
            case ILiteralOperation:
            case IDefaultValueOperation:
            case INameOfOperation:
            case ITypeOfOperation:
            case IInstanceReferenceOperation:
            case IAnonymousFunctionOperation:
            case IDelegateCreationOperation:
            case IMethodReferenceOperation:
            case IConditionalAccessInstanceOperation:
            case IDeclarationExpressionOperation:   // out var x: chỉ khai báo biến nhận kết quả
            case IDiscardOperation:                  // out _
                return true;
            case IFieldReferenceOperation field:
                return field.Instance is null || IsSimple(field.Instance);
            case IPropertyReferenceOperation property:
                return (property.Instance is null || IsSimple(property.Instance))
                       && property.Arguments.All(a => IsSimple(a.Value));
            case IConditionalAccessOperation conditional:
                return IsSimple(conditional.Operation) && IsSimple(conditional.WhenNotNull);
            default:
                return false;
        }
    }
}
