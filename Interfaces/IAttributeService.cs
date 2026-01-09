using WebApi.Enities;
using WebApi.Responses;

namespace WebApi.Interfaces;

public interface IAttributeService
{
    Task<Response<string>> AddAttributeAsync(ProductAttribute attribute);
    Task<List<ProductAttribute>> GetAttributesAsync();
    Task<Response<ProductAttribute>> GetAttributeByIdAsync(int attributeId);
    Task<Response<string>> UpdateAsync(ProductAttribute attribute);
    Task<Response<string>> DeleteAsync(int attributeId);
}
