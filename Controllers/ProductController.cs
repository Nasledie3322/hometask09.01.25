using Microsoft.AspNetCore.Mvc;
using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Product>> GetAsync()
    {
        return await productService.GetProductsAsync();
    }

    [HttpGet("{productId}")]
    public async Task<Response<Product>> GetByIdAsync(int productId)
    {
        return await productService.GetProductByIdAsync(productId);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(Product product)
    {
        return await productService.AddProductAsync(product);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(Product product)
    {
        return await productService.UpdateAsync(product);
    }

    [HttpDelete("{productId}")]
    public async Task<Response<string>> DeleteAsync(int productId)
    {
        return await productService.DeleteAsync(productId);
    }
}
