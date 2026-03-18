using Core.Entities;

public interface ICategoryRepository
{
    IEnumerable<Category> GetAllCategories(string? search, int? pageNumber , int? pageSize , out int totalPages);

    IEnumerable<Category> GetAllCategories();

    Category GetById(int id);

    void AddCategory(Category category);

    void UpdateCategory(Category category);

    void DeleteCategory(int id);    
}