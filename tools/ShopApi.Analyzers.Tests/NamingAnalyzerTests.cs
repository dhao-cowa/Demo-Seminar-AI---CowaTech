using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace ShopApi.Analyzers.Tests;

/*
 * Luật đặt tên: SHOP003 (dài ≥ 2), SHOP004 (snake_case trong hàm), SHOP005 (tên hàm PascalCase),
 * SHOP006 (bool có tiền tố). Mỗi test biên dịch một đoạn code nhỏ rồi lấy danh sách mã lỗi.
 */
public class NamingAnalyzerTests
{
    private static async Task<string[]> NamingErrorsIn(string members)
    {
        var code = $$"""
            using System.Collections.Generic;
            using System.Linq;
            record Line(int Id, bool IsGift);
            class Sample
            {
                {{members}}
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
            .WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new NamingAnalyzer()))
            .GetAnalyzerDiagnosticsAsync();

        return diagnostics.Select(d => d.Id).Where(id => id.StartsWith("SHOP")).OrderBy(id => id).ToArray();
    }

    /* Code đặt tên đúng thì không có lỗi. */
    [Fact]
    public async Task WellNamedCode_HasNoErrors()
    {
        // Arrange
        var members = """
            public bool IsReady { get; }
            private bool _isLoaded;
            int CountLines(List<Line> order_lines, bool has_gift)
            {
                var gift_lines = order_lines.Where(line => line.IsGift).ToList();
                var is_empty = gift_lines.Count == 0;
                foreach (var gift_line in gift_lines) { }
                var is_parsed = int.TryParse("1", out var parsed_value);
                try { } catch (System.Exception error) { }
                int AddOne(int input_value) => input_value + 1;
                return AddOne(gift_lines.Count);
            }
            """;

        // Act
        var errors = await NamingErrorsIn(members);

        // Assert
        Assert.Empty(errors);
    }

    /* Tên một ký tự (biến, lambda, catch) thì lỗi SHOP003; discard _ được phép. */
    [Fact]
    public async Task OneLetterNames_AreReportedAsTooShort()
    {
        // Arrange
        var members = """
            void Run(List<Line> lines)
            {
                var n = lines.Count;
                var ids = lines.Select(l => l.Id);
                var count = lines.Count(_ => true);
                try { } catch (System.Exception e) { }
            }
            """;

        // Act
        var errors = await NamingErrorsIn(members);

        // Assert
        Assert.Equal(new[] { "SHOP003", "SHOP003", "SHOP003" }, errors);
    }

    /* camelCase / PascalCase trong hàm (biến, tham số, lambda, out var) thì lỗi SHOP004. */
    [Fact]
    public async Task NonSnakeCaseNames_AreReported()
    {
        // Arrange
        var members = """
            void Run(List<Line> orderLines)
            {
                var lineCount = orderLines.Count;
                var ids = orderLines.Select(orderLine => orderLine.Id);
                var is_ok = int.TryParse("1", out var parsedValue);
            }
            """;

        // Act
        var errors = await NamingErrorsIn(members);

        // Assert
        Assert.Equal(new[] { "SHOP004", "SHOP004", "SHOP004", "SHOP004" }, errors);
    }

    /* Tên hàm và local function không PascalCase thì lỗi SHOP005. */
    [Fact]
    public async Task NonPascalCaseMethods_AreReported()
    {
        // Arrange
        var members = """
            void calculate_price() { void helper() { } }
            void doWork() { }
            """;

        // Act
        var errors = await NamingErrorsIn(members);

        // Assert
        Assert.Equal(new[] { "SHOP005", "SHOP005", "SHOP005" }, errors);
    }

    /* bool thiếu tiền tố (biến, tham số, thuộc tính, field, tham số record) thì lỗi SHOP006. */
    [Fact]
    public async Task BoolWithoutPrefix_IsReported()
    {
        // Arrange
        var members = """
            public bool Valid { get; }
            private bool _loaded;
            void Run(bool received)
            {
                var done = true;
                bool? maybe_gift = null;
            }
            """;
        var record = "record Preview(bool Valid);";

        // Act
        var errors = await NamingErrorsIn(members + "\n}\n" + record + "\nclass Tail {");

        // Assert
        Assert.Equal(new[] { "SHOP006", "SHOP006", "SHOP006", "SHOP006", "SHOP006", "SHOP006" }, errors);
    }

    /* Tham số record / primary constructor không bị bắt snake_case (đó là tên thuộc tính). */
    [Fact]
    public async Task PrimaryConstructorParameters_KeepPascalCase()
    {
        // Arrange
        var members = "}\nrecord OrderView(int OrderId, string CustomerName);\nclass Service(int retryCount) {";

        // Act
        var errors = await NamingErrorsIn(members);

        // Assert
        Assert.Empty(errors);
    }
}
