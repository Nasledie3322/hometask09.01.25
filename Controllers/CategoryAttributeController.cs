using Microsoft.AspNetCore.Mvc;
using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryAttributesController(ICategoryAttribute categoryAttributeService) : ControllerBase
{
    [HttpGet]
    public async Task<List<CategoryAttribute>> GetAsync()
    {
        return await categoryAttributeService.GetCategoryAttributesAsync();
    }

    [HttpGet("{id}")]
    public async Task<Response<CategoryAttribute>> GetByIdAsync(int id)
    {
        return await categoryAttributeService.GetCategoryAttributeByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(CategoryAttribute categoryAttribute)
    {
        return await categoryAttributeService.AddCategoryAttributeAsync(categoryAttribute);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(CategoryAttribute categoryAttribute)
    {
        return await categoryAttributeService.UpdateAsync(categoryAttribute);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteAsync(int id)
    {
        return await categoryAttributeService.DeleteAsync(id);
    }
}
