using EmployeeManagmentSystem.Models;
using EmployeeManagmentSystem.Models.ViewModels;

namespace EmployeeManagmentSystem.Repositories;

public interface IDepartmentRepository
{
    Task<DepartmentViewModel> GetByIdAsync(int id);
    Task<List<DepartmentViewModel>> GetAllAsync();
    Task AddAsync(DepartmentViewModel department);
    Task UpdateAsync(DepartmentViewModel department);
    Task DeleteAsync(int id);
    
}
