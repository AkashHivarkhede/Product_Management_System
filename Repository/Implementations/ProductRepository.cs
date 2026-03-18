

using Core;
using Core.Entities;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }


     public IEnumerable<Product> GetAllProducts(string? search, int? pageNumber, int? pageSize, out int totalPages)
    {
        try
        {
            pageNumber = pageNumber ?? 1; // Default to page 1 if not provided
            pageSize = pageSize ?? 8;
            if (pageNumber < 1) pageNumber = 1;

            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Name.Contains(search));
            }

            int totalProducts = query.Count();

            totalPages = (int)Math.Ceiling(totalProducts / (double)pageSize);

            if (pageNumber > totalPages && totalPages > 0)
                pageNumber = totalPages;

            var products = query
                .OrderBy(p => p.Name) // Optional: order by name or any other property
                .Skip((int)((pageNumber - 1) * pageSize))
                .Take((int)(pageSize))
                .ToList();

            return products;
        }
        catch (Exception ex)
        {
                // Log the exception (you can use a logging framework like Serilog, NLog, etc.)
                Console.WriteLine($"An error occurred while fetching products: {ex.Message}");
                totalPages = 0; // Set totalPages to 0 in case of an error
                return new List<Product>(); // Return an empty list in case of an error
        }
     }

    public IEnumerable<Product> GetAllProducts()
    {
        try
        {
            return _context.Products.ToList();
        }
        catch (Exception ex)
        {
            // Log the exception (you can use a logging framework like Serilog, NLog, etc.)
            Console.WriteLine($"An error occurred while fetching products: {ex.Message}");
            return new List<Product>(); // Return an empty list in case of an error
        }
    }

    public Product GetProductById(int id)
    {
        return _context.Products.Find(id);
    }

    public void AddProduct(Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();
    }

    public void UpdateProduct(Product product)
    {
        _context.Products.Update(product);
        _context.SaveChanges();
    }

    public void DeleteProduct(int id)
    {
        var product = _context.Products.Find(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }
    }

}