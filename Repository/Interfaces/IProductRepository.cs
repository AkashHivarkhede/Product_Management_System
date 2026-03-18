using Core.Entities;
public interface IProductRepository
{
    IEnumerable<Product> GetAllProducts();
    IEnumerable<Product> GetAllProducts(string? search, int? pageNumber, int? pageSize, out int totalPages);

    Product GetProductById(int id);

    void AddProduct(Product product);

    void UpdateProduct(Product product);

    void DeleteProduct(int id);

}