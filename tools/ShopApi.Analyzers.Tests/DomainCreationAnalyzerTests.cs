using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace ShopApi.Analyzers.Tests;

/*
 * SHOP001 (API-AD-4): class trong ShopApi.Features.<A>.Domain chỉ được khởi tạo (new / factory) từ ShopApi.Features.<A>.
 * Mỗi test biên dịch một đoạn code nhỏ (feature Products có Domain.Product) rồi đếm lỗi SHOP001.
 */
public class DomainCreationAnalyzerTests
{
    private const string ProductDomain = """
        namespace ShopApi.Features.Products.Domain
        {
            public sealed class Product
            {
                private Product() { }
                public static Product Create() => new Product();
                public static int Count() => 0;
                public void DeductStock() { }
            }
        }
        """;

    private static async Task<ImmutableArray<Diagnostic>> Shop001In(string callerCode)
    {
        var compilation = CSharpCompilation.Create(
            "Sample",
            new[] { CSharpSyntaxTree.ParseText(ProductDomain), CSharpSyntaxTree.ParseText(callerCode) },
            ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
                .Split(Path.PathSeparator)
                .Select(path => MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var diagnostics = await compilation
            .WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new DomainCreationAnalyzer()))
            .GetAnalyzerDiagnosticsAsync();

        return diagnostics.Where(d => d.Id == DomainCreationAnalyzer.DiagnosticId).ToImmutableArray();
    }

    /* Feature khác gọi factory của Domain thì báo lỗi. */
    [Fact]
    public async Task FactoryCall_FromOtherFeature_IsReported()
    {
        // Arrange
        var caller = """
            namespace ShopApi.Features.Checkout.Application
            {
                class PlaceOrder { object Run() => ShopApi.Features.Products.Domain.Product.Create(); }
            }
            """;

        // Act
        var errors = await Shop001In(caller);

        // Assert
        var error = Assert.Single(errors);
        Assert.Equal(DiagnosticSeverity.Error, error.Severity);
        Assert.Contains("Products", error.GetMessage());
    }

    /* new trực tiếp (kể cả new() rút gọn) từ feature khác thì báo lỗi. */
    [Fact]
    public async Task ObjectCreation_FromOtherFeature_IsReported()
    {
        // Arrange: Domain có constructor public để new được từ ngoài
        var caller = """
            namespace ShopApi.Features.Products.Domain { public sealed class Tag { } }
            namespace ShopApi.Features.Orders.Application
            {
                class A
                {
                    object One() => new ShopApi.Features.Products.Domain.Tag();
                    ShopApi.Features.Products.Domain.Tag Two() => new();
                }
            }
            """;

        // Act
        var errors = await Shop001In(caller);

        // Assert
        Assert.Equal(2, errors.Length);
    }

    /* Code ngoài mọi feature (shared, Program) cũng không được khởi tạo Domain. */
    [Fact]
    public async Task FactoryCall_FromShared_IsReported()
    {
        // Arrange
        var caller = """
            namespace ShopApi.Shared
            {
                class Seed { object Run() => ShopApi.Features.Products.Domain.Product.Create(); }
            }
            """;

        // Act
        var errors = await Shop001In(caller);

        // Assert
        Assert.Single(errors);
    }

    /* Trong chính feature sở hữu (Application, Infrastructure...) thì được khởi tạo. */
    [Fact]
    public async Task FactoryCall_FromSameFeature_IsAllowed()
    {
        // Arrange
        var caller = """
            namespace ShopApi.Features.Products.Infrastructure
            {
                class Repo { object Run() => ShopApi.Features.Products.Domain.Product.Create(); }
            }
            """;

        // Act
        var errors = await Shop001In(caller);

        // Assert
        Assert.Empty(errors);
    }

    /* Gọi method không phải factory (static trả kiểu khác, hoặc method của đối tượng) thì không tính là khởi tạo. */
    [Fact]
    public async Task NonFactoryCalls_FromOtherFeature_AreAllowed()
    {
        // Arrange
        var caller = """
            namespace ShopApi.Features.Checkout.Application
            {
                class A
                {
                    int Count() => ShopApi.Features.Products.Domain.Product.Count();
                    void Use(ShopApi.Features.Products.Domain.Product p) => p.DeductStock();
                }
            }
            """;

        // Act
        var errors = await Shop001In(caller);

        // Assert
        Assert.Empty(errors);
    }

    /* Khởi tạo type ở tầng khác Domain của feature khác (vd record trong Application) thì được. */
    [Fact]
    public async Task ObjectCreation_OfOtherFeatureApplicationType_IsAllowed()
    {
        // Arrange
        var caller = """
            namespace ShopApi.Features.Products.Application { public sealed record StockDeduction(int Id, int Quantity); }
            namespace ShopApi.Features.Checkout.Application
            {
                class A { object Run() => new ShopApi.Features.Products.Application.StockDeduction(1, 1); }
            }
            """;

        // Act
        var errors = await Shop001In(caller);

        // Assert
        Assert.Empty(errors);
    }
}
