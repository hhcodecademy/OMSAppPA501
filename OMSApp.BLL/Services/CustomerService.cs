using AutoMapper;
using Microsoft.Extensions.Logging;
using OMSApp.BLL.Dtos;
using OMSApp.BLL.Services.Interfaces;
using OMSApp.DAL.Entities;
using OMSApp.DAL.Repository;

namespace OMSApp.BLL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IGenericRepository<Customer> _customerRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(IGenericRepository<Customer> customerRepository, IMapper mapper, ILogger<CustomerService> logger)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task AddAsync(CustomerDto dto)
        {
            var customerEntity = _mapper.Map<Customer>(dto);
            await _customerRepository.AddAsync(customerEntity);
            _logger.LogInformation("Added new customer with ID {CustomerId}", customerEntity.Id);
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation("Attempting to delete customer with ID {CustomerId}", id);
            await _customerRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<CustomerDto>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            var customerDtos = _mapper.Map<IEnumerable<CustomerDto>>(customers);
            return customerDtos;
        }

        public async Task<CustomerDto> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                _logger.LogWarning("Customer with ID {CustomerId} not found.", id);
                return null;
            }
            var customerDto = _mapper.Map<CustomerDto>(customer);
            return customerDto;
        }

        public async Task UpdateAsync(CustomerDto dto)
        {
            var customerEntity = _mapper.Map<Customer>(dto);
            await _customerRepository.UpdateAsync(customerEntity);
            _logger.LogInformation("Updated customer with ID {CustomerId}", customerEntity.Id);
        }
    }
}
