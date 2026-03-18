

using Core;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Category> GetAllCategories(string? search, int? pageNumber, int? pageSize, out int totalPages)
    {
        try
        {
            pageNumber = pageNumber ?? 1; // Default to page 1 if not provided
            pageSize = pageSize ?? 8;
            if (pageNumber < 1) pageNumber = 1;

            var query = _context.Categories.AsQueryable();

            if(!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.Name.Contains(search));
            }

            int totalCategories = query.Count();

            totalPages = (int)Math.Ceiling(totalCategories / (double)pageSize);
            if(pageNumber > totalPages && totalPages > 0)
                pageNumber = totalPages;

            var categories = query
                .OrderBy(c => c.Name) // Optional: order by name or any other property
                .Skip((int)((pageNumber - 1) * pageSize))
                .Take((int)((pageSize)))
                .ToList();

            return categories;
            //return _context.Categories.ToList();
        }
        catch(Exception ex)
        {
            // Log the exception (you can use a logging framework like Serilog, NLog, etc.)
            Console.WriteLine($"An error occurred while fetching categories: {ex.Message}");
            return new List<Category>(totalPages = 0); // Return an empty list in case of error
        }
    }


    public IEnumerable<Category> GetAllCategories()
    {
        try
        {
            return _context.Categories
                .OrderBy(c => c.Name)
                .AsNoTracking()
                .ToList();
        }catch(Exception ex)
        {
            return new List<Category>();
        }
    }

    public Category GetById(int id)
    {
        return _context.Categories.Find(id);
    }

    public void AddCategory(Category category)
    {
        _context.Categories.Add(category);
        _context.SaveChanges();
    }

    public void UpdateCategory(Category category)
    {
        _context.Categories.Update(category);
        _context.SaveChanges();
    }
    public void DeleteCategory(int id)
    {
        var category = _context.Categories.Find(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
            _context.SaveChanges();
        }
    }

}