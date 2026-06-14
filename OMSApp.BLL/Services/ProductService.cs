using AutoMapper;
using Microsoft.Extensions.Logging;
using OMSApp.BLL.Dtos;
using OMSApp.BLL.Services.Interfaces;
using OMSApp.DAL.Entities;
using OMSApp.DAL.Repository;

namespace OMSApp.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _productRepository;
        private IMapper _mapper;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IMapper mapper, IGenericRepository<Product> productRepository, ILogger<ProductService> logger)
        {
            _mapper = mapper;
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task AddAsync(ProductDto dto)
        {

            var product = _mapper.Map<Product>(dto);
            await _productRepository.AddAsync(product);
            _logger.LogInformation("Product added successfully: {ProductName}", product.Name);
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation("Attempting to delete product with ID: {ProductId}", id);
            await _productRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {

            var products = await _productRepository.GetAllAsync();
            var productDtos = _mapper.Map<IEnumerable<ProductDto>>(products);
            return productDtos;
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found.", id);
                return null;
            }
            var productDto = _mapper.Map<ProductDto>(product);
            return productDto;
        }

        public async Task UpdateAsync(ProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _productRepository.UpdateAsync(product);
            _logger.LogInformation("Product updated successfully: {ProductName}", product.Name);

        }
    }
}
