using System.Net;
using Dapper;
using WebApi.Data;
using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Services;

public class AttributeService(ApplicationDbContext applicationDbContext) : IAttributeService
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    public async Task<Response<string>> AddAttributeAsync(ProductAttribute attribute)
    {
        using var conn = _dbContext.Connection();
        var query = "insert into productattributes(productid, attributeid, value) values(@productid, @attributeid, @value)";
        var res = await conn.ExecuteAsync(query, new
        {
            productid = attribute.ProductId,
            attributeid = attribute.AttributeId,
            value = attribute.Value
        });

        return res == 0
            ? new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong!")
            : new Response<string>(HttpStatusCode.OK, "Attribute added successfully!");
    }

    public async Task<List<ProductAttribute>> GetAttributesAsync()
    {
        using var conn = _dbContext.Connection();
        var query = "select * from productattributes";
        var res = await conn.QueryAsync<ProductAttribute>(query);
        return res.ToList();
    }

    public async Task<Response<ProductAttribute>> GetAttributeByIdAsync(int attributeId)
    {
        using var conn = _dbContext.Connection();
        var query = "select * from productattributes where id=@id";
        var res = await conn.QueryAsync<ProductAttribute>(query, new { id = attributeId });

        var list = res.ToList();
        if (list.Count == 0)
            return new Response<ProductAttribute>(HttpStatusCode.NotFound, "Attribute not found", list);

        return new Response<ProductAttribute>(HttpStatusCode.OK, "The data:", list);
    }

    public async Task<Response<string>> UpdateAsync(ProductAttribute attribute)
    {
        using var conn = _dbContext.Connection();
        var query = "update productattributes set productid=@productid, attributeid=@attributeid, value=@value where id=@id";
        var res = await conn.ExecuteAsync(query, new
        {
            id = attribute.Id,
            productid = attribute.ProductId,
            attributeid = attribute.AttributeId,
            value = attribute.Value
        });

        return res == 0
            ? new Response<string>(HttpStatusCode.NotFound, "Attribute not found")
            : new Response<string>(HttpStatusCode.OK, "Attribute updated successfully!");
    }

    public async Task<Response<string>> DeleteAsync(int attributeId)
    {
        using var conn = _dbContext.Connection();
        var query = "delete from productattributes where id=@id";
        var res = await conn.ExecuteAsync(query, new { id = attributeId });

        return res == 0
            ? new Response<string>(HttpStatusCode.NotFound, "Attribute not found")
            : new Response<string>(HttpStatusCode.OK, "Attribute deleted successfully!");
    }
}
