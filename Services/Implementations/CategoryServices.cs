using Core.Entities;
public class CategoryServices : ICategoryServices
{

    private readonly ICategoryRepository _categoryRepository;

    public CategoryServices(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    public void AddCategory(Category category)
    {
        _categoryRepository.AddCategory(category);
    }

    public void DeleteCategory(int id)
    {
        _categoryRepository.DeleteCategory(id);
    }

    public IEnumerable<Category> GetAllCategories(string search, int pageNumber, int pageSize, out int totalPages)
    {
        return _categoryRepository.GetAllCategories(search, pageNumber, pageSize , out totalPages);
    }

    public IEnumerable<Category> GetAllCategories()
    {
        return _categoryRepository.GetAllCategories();
    }

    public Category GetById(int id)
    {
        return _categoryRepository.GetById(id);
    }

    public void UpdateCategory(Category category)
    {
        _categoryRepository.UpdateCategory(category);
    }
}