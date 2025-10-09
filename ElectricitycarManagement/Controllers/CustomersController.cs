using Application.DTOs;
using Application.UseCases.Customers;
using Microsoft.AspNetCore.Mvc;

namespace ElectricitycarManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly CreateCustomerUseCase _createCustomerUseCase;
        private readonly GetAllCustomersUseCase _getAllCustomersUseCase;

        public CustomersController(
            CreateCustomerUseCase createCustomerUseCase,
            GetAllCustomersUseCase getAllCustomersUseCase)
        {
            _createCustomerUseCase = createCustomerUseCase;
            _getAllCustomersUseCase = getAllCustomersUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll()
        {
            var customers = await _getAllCustomersUseCase.ExecuteAsync();
            return Ok(customers);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerDto dto)
        {
            var customer = await _createCustomerUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = customer.CustomerId }, customer);
        }
    }
}

