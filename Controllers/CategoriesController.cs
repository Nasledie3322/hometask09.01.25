using Microsoft.AspNetCore.Mvc; 
using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await categoryService.GetCategorysAsync();
    }

    [HttpGet("{categoryId}")]
    public async Task<Response<Category>> GetByIdAsync(int categoryId)
    {
        return await categoryService.GetCategoryByIdAsync(categoryId);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(Category category)
    {
        return await categoryService.AddCategoryAsync(category);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(Category category)
    {
        return await categoryService.UpdateAsync(category);
    }

    [HttpDelete("{categoryId}")]
    public async Task<Response<string>> DeleteAsync(int categoryId)
    {
        return await categoryService.DeleteAsync(categoryId);
    }
}
