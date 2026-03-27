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
    public class ManagersController : ControllerBase
    {
        private readonly ManagerService _service;

        public ManagersController(ManagerService service)
        {
            _service = service;
        }
        string role;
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
