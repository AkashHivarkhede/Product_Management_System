using Core.Entities;

public class ProductService : IProductServeice
{
    private readonly IProductRepository _productRepository;
    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public IEnumerable<Product> GetAllProducts(string? search, int? pageNumber, int? pageSize, out int totalPages)
    {
        return _productRepository.GetAllProducts(search, pageNumber, pageSize, out totalPages);
    }
    public IEnumerable<Product> GetAllProducts()
    {
        return _productRepository.GetAllProducts();
    }
    public Product GetProductById(int id)
    {
        return _productRepository.GetProductById(id);
    }
    public void AddProduct(Product product)
    {
        _productRepository.AddProduct(product);
    }
    public void UpdateProduct(Product product)
    {
        _productRepository.UpdateProduct(product);
    }
    public void DeleteProduct(int id)
    {
        _productRepository.DeleteProduct(id);
    }
}