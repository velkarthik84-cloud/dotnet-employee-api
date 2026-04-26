// Services/EmployeeService.cs
using Microsoft.EntityFrameworkCore;
using EmployeeApi.Data;
using EmployeeApi.Models;

namespace EmployeeApi.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllAsync(string? department);
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> CreateAsync(EmployeeCreateDto dto);
        Task<Employee?> UpdateAsync(int id, EmployeeUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> EmailExistsAsync(string email);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        // Get all employees with optional department filter
        public async Task<List<Employee>> GetAllAsync(string? department)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(department))
            {
                query = query.Where(e =>
                    e.Department.ToLower()
                    .Contains(department.ToLower()));
            }

            return await query
                .OrderBy(e => e.LastName)
                .ToListAsync();
        }

        // Get one employee by ID
        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        // Create new employee
        public async Task<Employee> CreateAsync(EmployeeCreateDto dto)
        {
            var employee = new Employee
            {
                FirstName  = dto.FirstName.Trim(),
                LastName   = dto.LastName.Trim(),
                Email      = dto.Email.Trim().ToLower(),
                Department = dto.Department.Trim(),
                JobTitle   = dto.JobTitle.Trim(),
                Salary     = dto.Salary,
                IsActive   = true,
                CreatedAt  = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        // Update existing employee
        public async Task<Employee?> UpdateAsync(int id, EmployeeUpdateDto dto)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null) return null;

            // Only update fields that were provided
            if (dto.FirstName  != null) employee.FirstName  = dto.FirstName.Trim();
            if (dto.LastName   != null) employee.LastName   = dto.LastName.Trim();
            if (dto.Email      != null) employee.Email      = dto.Email.Trim().ToLower();
            if (dto.Department != null) employee.Department = dto.Department.Trim();
            if (dto.JobTitle   != null) employee.JobTitle   = dto.JobTitle.Trim();
            if (dto.Salary     != null) employee.Salary     = dto.Salary.Value;
            if (dto.IsActive   != null) employee.IsActive   = dto.IsActive.Value;

            await _context.SaveChangesAsync();
            return employee;
        }

        // Delete employee
        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null) return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }

        // Check if email already exists
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Employees
                .AnyAsync(e => e.Email == email.ToLower());
        }
    }
}