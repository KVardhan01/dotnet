using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Token.businesslayer;
using Token.DTO;

namespace Token.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly ManagerService _service;
        public EmployeesController(ManagerService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Manager, Employee")]
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _service.GetAllEmployees();
            return Ok(employees);
        }

        [Authorize(Roles = "Manager")]
        [HttpPut]
        public async Task<IActionResult> UpdateEmployee([FromBody] UpdateEmployeeDTO dto)
        {
            var employees = await _service.UpdateEmployees(dto);
            if (employees == null)
                return NotFound("Employee not present");
            return Ok(employees);
        }

        [Authorize(Roles = "Manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _service.DeleteEmployee(id);
            if (!result)
                return NotFound("Employee not present");
            return Ok("Employee deleted successfully");
        }
    }
}
