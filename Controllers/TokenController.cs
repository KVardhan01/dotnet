using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Token.businesslayer;
using Token.DTO;
using Token.Models;

namespace Token.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly ManagerService _service;
        private readonly Token.Models.TokenContext _tokenContext;
        private readonly IConfiguration _Iconfiguration;

        public TokenController(ManagerService service, Token.Models.TokenContext tokenContext, IConfiguration Iconfiguration)
        {
            _service = service;
            _tokenContext = tokenContext;
            _Iconfiguration = Iconfiguration;
        }
        string role;
        [HttpPost("GetToken")]
        public async Task<IActionResult> LoginCredentials([FromBody] ManagerDTO managerDTO)
        {
            var manager = _tokenContext.Managers.FirstOrDefault(m => m.ManagerUserName == managerDTO.UserName && m.ManagerPassword == managerDTO.Password);
            if (manager == null)
            {
                return Unauthorized("Invalid credentials");
            }
            if (manager.Department == "IT" || manager.Department == "Finance" || manager.Department == "HR")
            {
                role = "Manager";
            }
            else
            {
                role = "Employee";
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Iconfiguration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, manager.ManagerUserName),
            new Claim("department", manager.Department ?? ""),
            new Claim("role", role)
            };
            var token = new JwtSecurityToken(
            issuer: _Iconfiguration["Jwt:Issuer"],
            audience: _Iconfiguration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(1),
            signingCredentials: creds
            );
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new { token = jwt });
        }
        [Authorize(Roles = "Manager, Employee")]
        [HttpGet("employees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _service.GetAllEmployees();
            return Ok(employees);
        }
        [HttpPut("updateemployees")]
        public async Task<IActionResult> GetAllEmployees([FromBody] UpdateEmployeeDTO dto)
        {
            var employees = await _service.UpdateEmployees(dto);
            if (employees == null)
                return NotFound("Employee not present");
            return Ok(employees);
        }
        [Authorize(Roles = "Manager")]
        [HttpDelete("deleteemployee/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _service.DeleteEmployee(id);

            if (!result)
                return NotFound("Employee not present");

            return Ok("Employee deleted successfully");
        }
        [HttpGet("managers")]
        public async Task<IActionResult> GetAllManagers()
        {
            var managers = await _service.GetAllManagers();
            return Ok(managers);
        }

        [HttpGet("manager-by-name/{name}")]
        public async Task<IActionResult> GetManagerByName(string name)
        {
            var manager = await _service.GetManagerByName(name);

            if (manager == null)
                return NotFound("Manager not found");

            return Ok(manager);
        }
    }
}
