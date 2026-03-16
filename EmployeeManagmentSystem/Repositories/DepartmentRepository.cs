using EmployeeManagmentSystem.Data;
using EmployeeManagmentSystem.Models;
using EmployeeManagmentSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagmentSystem.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _context;
    public DepartmentRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task AddAsync(DepartmentViewModel department)
    {
        var newDepartment = new Department()
        {
            Name = department.Name
        };
        await _context.Departments.AddAsync(newDepartment);
       await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Department department =await _context.Departments.FindAsync(id);
        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
    }
    
    public async Task<List<DepartmentViewModel>> GetAllAsync()
    {
        var departments= await _context.Departments.ToListAsync();
        List<DepartmentViewModel> dpts=new List<DepartmentViewModel>();
        foreach (var item in departments)
        {
            var department = new DepartmentViewModel
            {
                DepartmentId = item.DepartmentId,
                Name = item.Name,
                
            };
            dpts.Add(department);
        }
        return dpts;
    }

    public async Task<DepartmentViewModel> GetByIdAsync(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        var departmentViewModel = new DepartmentViewModel
        {
            DepartmentId = department.DepartmentId,
            Name = department.Name
        };
        return departmentViewModel;
    }

    public async Task UpdateAsync(DepartmentViewModel updatedDepartment)
    {
        Department department = await _context.Departments.FindAsync(updatedDepartment.DepartmentId);
        department.Name = updatedDepartment.Name;
        _context.Departments.Update(department);
        await _context.SaveChangesAsync();  
    }
}
