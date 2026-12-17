using ShopApi.Behavior.Support;
using static ShopApi.Behavior.Support.GherkinHelpers;

namespace ShopApi.Behavior.StepDefinitions;

/* Mặt hàng và tồn kho. */
[Binding]
public sealed class ProductSteps(ShopDriver shop)
{
    [Given("cửa hàng có các mặt hàng sau:")]
    public async Task GivenShopHasProducts(DataTable table)
    {
        foreach (var row in Rows(table))
            await shop.AddProduct(row["Tên"], Money(row["Giá"]), int.Parse(row["Tồn"].Replace(".", "")));
    }

    [Then("tồn kho của {string} là {int}")]
    public async Task ThenStockIs(string productName, int expectedStock)
    {
        var products = await shop.GetJson("/api/products");
        var product = products.EnumerateArray().Single(p => p.GetProperty("name").GetString() == productName);

        Assert.Equal(expectedStock, product.GetProperty("stock").GetInt32());
    }
}
