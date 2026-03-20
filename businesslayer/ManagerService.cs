using Microsoft.EntityFrameworkCore;
using Token.DTO;
using Token.Models;

namespace Token.businesslayer
{
    public class ManagerService
    {
        private readonly TokenContext _context;

        public ManagerService(TokenContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeDTO>> GetAllEmployees()
        {
            return await _context.Employees
                .Include(e => e.Manager)
                .Select(e => new EmployeeDTO
                {
                    Id = e.Id,
                    Role = e.Role,
                    EmployeeUserName = e.EmployeeUserName,
                    ManagerName = e.Manager.ManagerName
                })
                .ToListAsync();
        }
        public async Task<EmployeeDTO> UpdateEmployees(UpdateEmployeeDTO dto)
        {
            var employee = await _context.Employees.Include(e => e.Manager).FirstOrDefaultAsync(e => e.Id == dto.Id);
            if (employee == null)
                return null;
            employee.Role = dto.Role;
            employee.EmployeeUserName = dto.EmployeeUserName;
            await _context.SaveChangesAsync();
            return new EmployeeDTO
            {
                Id = employee.Id,
                Role = employee.Role,
                EmployeeUserName = employee.EmployeeUserName,
                ManagerName = employee.Manager?.ManagerName
            };
        }
        public async Task<bool> DeleteEmployee(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
                return false;

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<List<Manager>> GetAllManagers()
        {
            return await _context.Managers.ToListAsync();
        }

        public async Task<Manager?> GetManagerByName(string managerName)
        {
            return await _context.Managers
                .FirstOrDefaultAsync(m => m.ManagerName == managerName);
        }
    }
}
