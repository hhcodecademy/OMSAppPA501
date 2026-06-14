using OMSApp.BLL.Dtos;

namespace OMSApp.BLL.Services.Interfaces
{
    public interface IProductService
    {
        //crud operations 
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto> GetByIdAsync(int id);
        Task AddAsync(ProductDto dto);
        Task UpdateAsync(ProductDto dto);
        Task DeleteAsync(int id);


    }
}
