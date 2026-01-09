using System.Net;
using Dapper;
using WebApi.Data;
using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Services;

public class ProductService(ApplicationDbContext applicationDbContext) : IProductService
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    public async Task<Response<string>> AddProductAsync(Product product)
    {
        using var conn = _dbContext.Connection();
        var query = """
            insert into products
            (name, price, description, createdat, categoryid, isdeleted)
            values
            (@name, @price, @description, @createdat, @categoryid, false)
        """;

        var res = await conn.ExecuteAsync(query, new
        {
            name = product.Name,
            price = product.Price,
            description = product.Description,
            createdat = product.CreatedAt,
            categoryid = product.CategoryId
        });

        return res == 0
            ? new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong!")
            : new Response<string>(HttpStatusCode.OK, "Product added successfully!");
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        using var conn = _dbContext.Connection();
        var query = "select * from products where isdeleted=false";
        var res = await conn.QueryAsync<Product>(query);
        return res.ToList();
    }

    public async Task<Response<Product>> GetProductByIdAsync(int productId)
    {
        using var conn = _dbContext.Connection();
        var query = "select * from products where id=@id and isdeleted=false";
        var res = await conn.QueryAsync<Product>(query, new { id = productId });

        return new Response<Product>(HttpStatusCode.OK, "The data:", res.ToList());
    }

    public async Task<Response<string>> UpdateAsync(Product product)
    {
        using var conn = _dbContext.Connection();
        var query = """
            update products
            set name=@name,
                price=@price,
                description=@description,
                categoryid=@categoryid
            where id=@id and isdeleted=false
        """;

        var res = await conn.ExecuteAsync(query, new
        {
            id = product.Id,
            name = product.Name,
            price = product.Price,
            description = product.Description,
            categoryid = product.CategoryId
        });

        return res == 0
            ? new Response<string>(HttpStatusCode.NotFound, "Product not found")
            : new Response<string>(HttpStatusCode.OK, "Product updated successfully!");
    }

    public async Task<Response<string>> DeleteAsync(int productId)
    {
        using var conn = _dbContext.Connection();
        var query = "update products set isdeleted=true where id=@id";
        var res = await conn.ExecuteAsync(query, new { id = productId });

        return res == 0
            ? new Response<string>(HttpStatusCode.NotFound, "Product not found")
            : new Response<string>(HttpStatusCode.OK, "Product deleted successfully!");
    }
}
