using System.Net;
using Dapper;
using WebApi.Data;
using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Services;

public class CategoryAttributeService(ApplicationDbContext applicationDbContext) : ICategoryAttribute
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    public async Task<Response<string>> AddCategoryAttributeAsync(CategoryAttribute categoryAttribute)
    {
        using var conn = _dbContext.Connection();
        var query = "insert into categoryattributes(categoryid, attributeid) values(@categoryid, @attributeid)";
        var res = await conn.ExecuteAsync(query, new
        {
            categoryid = categoryAttribute.CategoryId,
            attributeid = categoryAttribute.AttributeId
        });

        return res == 0
            ? new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong!")
            : new Response<string>(HttpStatusCode.OK, "CategoryAttribute added successfully!");
    }

    public async Task<List<CategoryAttribute>> GetCategoryAttributesAsync()
    {
        using var conn = _dbContext.Connection();
        var query = "select * from categoryattributes";
        var res = await conn.QueryAsync<CategoryAttribute>(query);
        return res.ToList();
    }

    public async Task<Response<CategoryAttribute>> GetCategoryAttributeByIdAsync(int categoryAttributeId)
    {
        using var conn = _dbContext.Connection();
        var query = "select * from categoryattributes where id=@id";
        var res = await conn.QueryAsync<CategoryAttribute>(query, new { id = categoryAttributeId });

        return new Response<CategoryAttribute>(HttpStatusCode.OK, "The data:", res.ToList());
    }

    public async Task<Response<string>> UpdateAsync(CategoryAttribute categoryAttribute)
    {
        using var conn = _dbContext.Connection();
        var query = "update categoryattributes set categoryid=@categoryid, attributeid=@attributeid where id=@id";
        var res = await conn.ExecuteAsync(query, new
        {
            id = categoryAttribute.Id,
            categoryid = categoryAttribute.CategoryId,
            attributeid = categoryAttribute.AttributeId
        });

        return res == 0
            ? new Response<string>(HttpStatusCode.NotFound, "CategoryAttribute not found")
            : new Response<string>(HttpStatusCode.OK, "CategoryAttribute updated successfully!");
    }

    public async Task<Response<string>> DeleteAsync(int categoryAttributeId)
    {
        using var conn = _dbContext.Connection();
        var query = "delete from categoryattributes where id=@id";
        var res = await conn.ExecuteAsync(query, new { id = categoryAttributeId });

        return res == 0
            ? new Response<string>(HttpStatusCode.NotFound, "CategoryAttribute not found")
            : new Response<string>(HttpStatusCode.OK, "CategoryAttribute deleted successfully!");
    }
}
