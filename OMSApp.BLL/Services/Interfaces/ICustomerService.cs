using OMSApp.BLL.Dtos;

namespace OMSApp.BLL.Services.Interfaces
{
    public interface ICustomerService
    {
        //crud operations 
        Task<IEnumerable<CustomerDto>> GetAllAsync();
        Task<CustomerDto> GetByIdAsync(int id);
        Task AddAsync(CustomerDto dto);
        Task UpdateAsync(CustomerDto dto);
        Task DeleteAsync(int id);
    }
}
