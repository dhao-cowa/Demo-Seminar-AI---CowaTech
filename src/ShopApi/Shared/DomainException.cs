namespace ShopApi.Shared;

/// Lỗi nghiệp vụ do domain ném ra khi dữ liệu hoặc thao tác vi phạm luật. API đổi thành 400 { error }.
public class DomainException(string message) : Exception(message);
