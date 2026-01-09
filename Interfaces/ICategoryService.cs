using WebApi.Enities;
using WebApi.Responses;

namespace WebApi.Interfaces;

public interface ICategoryService
{
    
    Task<Response<string>> AddCategoryAsync(Category category);
    Task<List<Category>> GetCategorysAsync();
    Task<Response<Category>> GetCategoryByIdAsync(int categoryId);
    Task<Response<string>> UpdateAsync(Category category);
    Task<Response<string>> DeleteAsync(int categoryId);
}
