using EmployeeManagmentSystem.Data;
using EmployeeManagmentSystem.Models;
using EmployeeManagmentSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagmentSystem.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;
    public EmployeeRepository(AppDbContext context)
    {
        _context = context;   
    }
    public async Task AddAsync(EmployeeViewModel employee)
    {
        Employee emp = new Employee()
        {
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            DateOfBirth = employee.DateOfBirth,
            PhoneNumber = employee.PhoneNumber,
            Email = employee.Email,
            Address = employee.Address,
            IsActive = employee.IsActive,
            Gender = employee.Gender,
            DepartmentId = employee.DepartmentId,   
        };
    await _context.Employees.AddAsync(emp);
     await _context.SaveChangesAsync();    
    }

    public async Task DeleteAsync(int id)
    {
     Employee employee=await _context.Employees.FindAsync(id);
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
    }

    public IQueryable<EmployeeViewModel> GetAllAsync()
    {
        var emp = _context.Employees
        .Select(e => new EmployeeViewModel
        {
            EmployeeId = e.EmployeeId,
            FirstName = e.FirstName,
            LastName = e.LastName,
            DateOfBirth = e.DateOfBirth,
            Gender = e.Gender,
            Email = e.Email,
            PhoneNumber = e.PhoneNumber,
            Address = e.Address,
            IsActive = e.IsActive,
            DepartmentId = e.DepartmentId
        });

        return emp;
    }

    public async Task<List<Department>> getAllDepartments()
    {
      return await _context.Departments.ToListAsync();
    }

    public async Task<EmployeeViewModel> GetByIdAsync(int id)
    {
        var emp= await _context.Employees.FindAsync(id);
        var empviewmodel = new EmployeeViewModel
        {
            EmployeeId=emp.EmployeeId,
            FirstName=emp.FirstName,
            LastName=emp.LastName,
            Gender=emp.Gender,
            Email=emp.Email,
            Address=emp.Address,
            IsActive=emp.IsActive,
            PhoneNumber=emp.PhoneNumber,
            DateOfBirth=emp.DateOfBirth,
        };
        return empviewmodel;
    }

    public async Task UpdateAsync(EmployeeViewModel employeeUpdated)
    {
        Employee employee = await _context.Employees.FindAsync(employeeUpdated.EmployeeId);
        employee.FirstName = employeeUpdated.FirstName;
        employee.LastName = employeeUpdated.LastName;
        employee.Email = employeeUpdated.Email;
        employee.DateOfBirth = employeeUpdated.DateOfBirth;
        employee.PhoneNumber = employeeUpdated.PhoneNumber;
        employee.Address = employeeUpdated.Address;
        employee.DepartmentId = employeeUpdated.DepartmentId;
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();
    }
}
