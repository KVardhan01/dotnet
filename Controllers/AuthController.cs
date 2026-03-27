using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Token.businesslayer;
using Token.DTO;

namespace Token.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ManagerService _service;
        private readonly Token.Models.TokenContext _tokenContext;
        private readonly IConfiguration _Iconfiguration;

        public AuthController(ManagerService service, Token.Models.TokenContext tokenContext, IConfiguration Iconfiguration)
        {
            _service = service;
            _tokenContext = tokenContext;
            _Iconfiguration = Iconfiguration;
        }
        [HttpPost("GetToken")]
        public IActionResult LoginCredentials([FromBody] ManagerDTO managerDTO)
        {
            var manager = _tokenContext.Managers
                .FirstOrDefault(m => m.ManagerUserName == managerDTO.UserName
                                  && m.ManagerPassword == managerDTO.Password);

            var employee = _tokenContext.Employees
                .FirstOrDefault(e => e.EmployeeUserName == managerDTO.UserName
                                  && e.EmployeePassword == managerDTO.Password);

            if (manager == null && employee == null)
            {
                return Unauthorized("Invalid credentials");
            }

            string role;
            string userName;
            string department;
            if (manager != null &&
               (manager.Department == "IT" || manager.Department == "Finance" || manager.Department == "HR"))
            {
                role = "Manager";
                userName = manager.ManagerUserName;
                department = manager.Department ?? "";
            }
            else
            {
                role = "Employee";
                userName = employee.EmployeeUserName;
                department = employee.Role ?? "";
            }
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_Iconfiguration["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, userName),
                new Claim("department", department),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: _Iconfiguration["Jwt:Issuer"],
                audience: _Iconfiguration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(50),
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new { token = jwt });
        }
    }
}
