using ShopApi.Features.Orders.Application;

namespace ShopApi.Framework.Persistence;

/// Cài cổng IOrderRepository (order) trên phần "Orders" của file dữ liệu.
internal sealed class OrderRepository(JsonFileStore store) : IOrderRepository
{
    private const string Section = "Orders";

    public IReadOnlyList<OrderData> GetAll() => store.ReadList<OrderData>(Section);

    public OrderData? Find(Guid id) => GetAll().FirstOrDefault(stored => stored.Id == id);

    public void Add(OrderData order)
    {
        var orders = GetAll().Append(order);
        store.WriteList(Section, orders);
    }

    public void Update(OrderData order)
    {
        var orders = GetAll().Select(stored => stored.Id == order.Id ? order : stored);
        store.WriteList(Section, orders);
    }
}
