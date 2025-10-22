using ProductApi.DTOs;
using ProductApi.Entities;
using ProductApi.Interfaces;

namespace ProductApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto createProductDto)
        {
            var entitiy = new Product
            {
                Id = Guid.NewGuid(),
                Name = createProductDto.Name,
                Description = createProductDto.Description,
                Price = createProductDto.Price,
                CreatedAt = DateTime.UtcNow
            };

            var addedEntity = await _productRepository.AddAsync(entitiy);

            return new ProductDto
            {
                Id = addedEntity.Id,
                Name = addedEntity.Name,
                Description = addedEntity.Description,
                Price = addedEntity.Price,
                CreatedAt = addedEntity.CreatedAt
            };
        }

        public async Task DeleteAsync(Guid id)
        {
            await _productRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var list = await _productRepository.GetAllAsync();
            return list.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CreatedAt = p.CreatedAt
            });
        }

        public async Task<ProductDto?> GetByIdAsync(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null) return null;
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CreatedAt = product.CreatedAt
            };
        }

        public async Task UpdateAsync(Guid id, CreateProductDto updateProductDto)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product is null) return;

            product.Name = updateProductDto.Name;
            product.Description = updateProductDto.Description;
            product.Price = updateProductDto.Price;

            await _productRepository.UpdateAsync(product);
        }
    }
}
