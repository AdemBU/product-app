using ProductApi.DTOs;

namespace ProductApi.Services
{
    public interface IProductService
    {
        Task<ProductDto> CreateAsync(CreateProductDto createProductDto);
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task UpdateAsync(Guid id, CreateProductDto updateProductDto);
        Task DeleteAsync(Guid id);
    }
}
