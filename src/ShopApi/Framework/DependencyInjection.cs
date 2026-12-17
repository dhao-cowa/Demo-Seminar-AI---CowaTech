using ShopApi.Features.Checkout.Application;
using ShopApi.Features.CustomerCare.Application;
using ShopApi.Features.Orders.Application;
using ShopApi.Features.Products.Application;
using ShopApi.Features.Vouchers.Application;
using ShopApi.Framework.Persistence;

namespace ShopApi.Framework;

/// Vòng ngoài đăng ký mọi thứ: lưu trữ (cài cổng repository) và service của từng feature.
/// Feature không biết DI container.
public static class DependencyInjection
{
    public static IServiceCollection AddShop(this IServiceCollection services, string data_file)
    {
        services.AddSingleton(TimeProvider.System);

        // Lưu trữ: một file JSON, mỗi repository một phần.
        var store = new JsonFileStore(data_file);
        services.AddSingleton(store);
        services.AddSingleton<IProductRepository, ProductRepository>();
        services.AddSingleton<IVoucherRepository, VoucherRepository>();
        services.AddSingleton<IOrderRepository, OrderRepository>();
        services.AddHostedService<ProductSeeder>();

        // Service của từng feature (mỗi feature một service).
        services.AddScoped<IProductServices, ProductServices>();
        services.AddScoped<IVoucherServices, VoucherServices>();
        services.AddScoped<IOrderServices, OrderServices>();
        services.AddScoped<ICheckoutServices, CheckoutServices>();
        services.AddScoped<ICustomerCareServices, CustomerCareServices>();

        return services;
    }
}
