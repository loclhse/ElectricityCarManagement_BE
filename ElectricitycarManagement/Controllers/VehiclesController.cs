using Application.DTOs;
using Application.UseCases.Vehicles;
using Microsoft.AspNetCore.Mvc;

namespace ElectricitycarManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly GetAllVehiclesUseCase _getAllVehiclesUseCase;

        public VehiclesController(GetAllVehiclesUseCase getAllVehiclesUseCase)
        {
            _getAllVehiclesUseCase = getAllVehiclesUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehicleDto>>> GetAll()
        {
            var vehicles = await _getAllVehiclesUseCase.ExecuteAsync();
            return Ok(vehicles);
        }
    }
}

