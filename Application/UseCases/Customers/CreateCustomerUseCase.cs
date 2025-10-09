using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.UseCases.Customers
{
    public class CreateCustomerUseCase
    {
        private readonly ICustomerRepository _customerRepository;

        public CreateCustomerUseCase(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerDto> ExecuteAsync(CreateCustomerDto dto)
        {
            var customer = new Customer
            {
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth
            };

            var createdCustomer = await _customerRepository.AddAsync(customer);

            return new CustomerDto
            {
                CustomerId = createdCustomer.CustomerId,
                FullName = createdCustomer.FullName,
                PhoneNumber = createdCustomer.PhoneNumber,
                Email = createdCustomer.Email,
                Address = createdCustomer.Address,
                DateOfBirth = createdCustomer.DateOfBirth
            };
        }
    }
}

