using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace ShopApi.Analyzers.Tests;

/*
 * SHOP002: đối số phải là giá trị đơn giản (biến, thuộc tính, hằng, lambda...), không gọi hàm / new / phép tính tại chỗ.
 * Mỗi test biên dịch một method nhỏ rồi đếm cảnh báo SHOP002.
 */
public class SimpleArgumentAnalyzerTests
{
    private static async Task<ImmutableArray<Diagnostic>> Shop002In(string body)
    {
        var code = $$"""
            using System.Collections.Generic;
            using System.Linq;
            record Line(int Id, int Quantity);
            record Price(decimal Subtotal, decimal Tax);
            record Terms(string Code);
            class Sample
            {
                int Twice(int x) => x * 2;
                void Use(object a, object b = null) { }
                void Many(params object[] items) { }
                void Run(List<Line> lines, Price price, Terms terms, int n)
                {
                    {{body}}
                }
            }
            """;
        var compilation = CSharpCompilation.Create(
            "Sample",
            new[] { CSharpSyntaxTree.ParseText(code) },
            ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
                .Split(Path.PathSeparator)
                .Select(path => MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var diagnostics = await compilation
            .WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new SimpleArgumentAnalyzer()))
            .GetAnalyzerDiagnosticsAsync();

        return diagnostics.Where(d => d.Id == SimpleArgumentAnalyzer.DiagnosticId).ToImmutableArray();
    }

    /* Gọi hàm trong đối số của hàm khác thì cảnh báo (ví dụ Decide(Discount(terms))). */
    [Fact]
    public async Task InvocationAsArgument_IsReported()
    {
        // Arrange
        var body = "Use(Twice(n));";

        // Act
        var warnings = await Shop002In(body);

        // Assert
        var warning = Assert.Single(warnings);
        Assert.Equal(DiagnosticSeverity.Warning, warning.Severity);
        Assert.Contains("Twice(n)", warning.GetMessage());
    }

    /* new, LINQ, phép tính, ??, ?:, ép kiểu, chuỗi nội suy trong đối số đều cảnh báo. */
    [Theory]
    [InlineData("Use(new Line(1, 2));")]
    [InlineData("Use(lines.Select(l => l.Id).ToList());")]
    [InlineData("Use(n + 1);")]
    [InlineData("Use(terms?.Code ?? \"\");")]
    [InlineData("Use(n > 0 ? 1 : 2);")]
    [InlineData("Use((long)n);")]
    [InlineData("Use($\"#{n}\");")]
    public async Task ProcessingAsArgument_IsReported(string body)
    {
        // Arrange: body truyền vào

        // Act
        var warnings = await Shop002In(body);

        // Assert
        Assert.Single(warnings);
    }

    /* Đối số lồng nhiều tầng thì cảnh báo ở tầng ngoài; đối số bên trong new cũng được kiểm. */
    [Fact]
    public async Task NestedCreationWithLinq_ReportsOuterAndInner()
    {
        // Arrange: giống new OrderRecord(..., decision.Lines.Select(...).ToList(), ...) truyền vào Record(...)
        var body = "Use(new List<int>(lines.Select(l => l.Id)));";

        // Act
        var warnings = await Shop002In(body);

        // Assert
        Assert.Equal(2, warnings.Length);
    }

    /* Biến, tham số, thuộc tính (kể cả ?.), hằng, nameof, this, default, lambda đều được. */
    [Theory]
    [InlineData("Use(n);")]
    [InlineData("Use(price.Subtotal, price.Tax);")]
    [InlineData("Use(terms?.Code);")]
    [InlineData("Use(\"text\", 1);")]
    [InlineData("Use(nameof(n));")]
    [InlineData("Use(this);")]
    [InlineData("Use(default(int));")]
    [InlineData("Use(lines[0]);")]
    [InlineData("var ids = lines.Select(l => l.Id).Where(id => id > 0).ToList();")]
    [InlineData("var q = lines.Select(Map);")]
    [InlineData("var ok = int.TryParse(\"1\", out var parsed);")]
    [InlineData("var ok = int.TryParse(\"1\", out _);")]
    public async Task SimpleArguments_AreAllowed(string body)
    {
        // Arrange: body truyền vào (Map dùng làm method group)
        var bodyWithHelper = body + " int Map(Line l) => l.Id;";

        // Act
        var warnings = await Shop002In(bodyWithHelper);

        // Assert
        Assert.Empty(warnings);
    }

    /* params: kiểm từng phần tử người viết truyền vào. */
    [Fact]
    public async Task ParamsArguments_AreCheckedOneByOne()
    {
        // Arrange
        var body = "Many(n, Twice(n), price.Tax);";

        // Act
        var warnings = await Shop002In(body);

        // Assert
        var warning = Assert.Single(warnings);
        Assert.Contains("Twice(n)", warning.GetMessage());
    }
}
