using EmployeeManagmentSystem.Models.ViewModels;
using EmployeeManagmentSystem.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagmentSystem.Controllers;

public class DepartmentController : Controller
{
    private readonly IDepartmentRepository _departmentRepository;
    public DepartmentController(IDepartmentRepository departmentRepository)
    {
     _departmentRepository=departmentRepository;   
    }
    public async Task<IActionResult> Index()
    {
        var dpt=await _departmentRepository.GetAllAsync();
        return View(dpt);
    }

    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Add(DepartmentViewModel model)
    {
        if (ModelState.IsValid) {
           await _departmentRepository.AddAsync(model);
            return RedirectToAction("Index","Department");
        }
        else
        {
            return View(model);
        }
        return View();
    }

    // Edit
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    { 
        var dpt=await _departmentRepository.GetByIdAsync(id);
        return View(dpt);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(DepartmentViewModel department)
    {
        if (ModelState.IsValid)
        {
            await _departmentRepository.UpdateAsync(department);
            return RedirectToAction("Index", "Department");
        }
        return View(department);
    }
    // Delete
    public async Task<IActionResult> Delete(int id)
    {
        await _departmentRepository.DeleteAsync(id);
        return RedirectToAction("Index", "Department");
    }
}
