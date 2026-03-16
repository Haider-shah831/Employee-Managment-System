using EmployeeManagmentSystem.Models;
using EmployeeManagmentSystem.Models.ViewModels;
using EmployeeManagmentSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
namespace EmployeeManagmentSystem.Controllers;

public class EmployeeController : Controller
{
    private readonly IEmployeeRepository _employeeRepository;
    public EmployeeController(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }
    public async Task<IActionResult> Index(string searchString, string sortorder, int pageNumber)
    {
        var emp = _employeeRepository.GetAllAsync();

        if (!String.IsNullOrEmpty(searchString))
        {
            emp = emp.Where(x => x.FirstName.Contains(searchString) ||
                                 x.LastName.Contains(searchString));
        }

        ViewData["namesortparam"] = string.IsNullOrEmpty(sortorder) ? "name_desc" : "";
        ViewData["dateofbirthsortparam"] = sortorder == "date_asc" ? "date_desc" : "date_asc";
        ViewData["isactivesortparam"] = sortorder == "isactive_asc" ? "isactive_desc" : "isactive_asc";

        switch (sortorder)
        {
            case "name_desc":
                emp = emp.OrderByDescending(x => x.FirstName);
                break;

            case "date_asc":
                emp = emp.OrderBy(x => x.DateOfBirth);
                break;

            case "date_desc":
                emp = emp.OrderByDescending(x => x.DateOfBirth);
                break;

            case "isactive_desc":
                emp = emp.OrderByDescending(e => e.IsActive);
                break;

            case "isactive_asc":
                emp = emp.OrderBy(e => e.IsActive);
                break;

            default:
                emp = emp.OrderBy(x => x.FirstName);
                break;
        }

        if (pageNumber < 1)
        {
            pageNumber = 1;
        }

        int pageSize = 5;

        return View(await PaginatedList<EmployeeViewModel>.CreateAsync(emp, pageNumber, pageSize));
    }
    [HttpGet]
    public async Task<IActionResult> Add()
    {
        var departments=await _employeeRepository.getAllDepartments();
        ViewBag.departments = new SelectList(departments, "DepartmentId","Name");
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Add(EmployeeViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _employeeRepository.AddAsync(model);
            return RedirectToAction("Index","Employee");
        }
        else
        {
            return View(model);
        }
        return View();
    }

    // Edit 
    public async Task<IActionResult> Edit(int id)
    {
        // Fetch Department List
        var departments = await _employeeRepository.getAllDepartments();
        ViewBag.departments = new SelectList(departments,"DepartmentId","Name");
        // Fetch Employee
        var employe=await _employeeRepository.GetByIdAsync(id);
        return View(employe);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(EmployeeViewModel emp)
    {
        if (ModelState.IsValid)
        {
            await _employeeRepository.UpdateAsync(emp);
            return RedirectToAction("Index","Employee");
        }
        return View(emp);
    }

    // Delete
    public async Task<IActionResult> Delete(int id)
    {
        await _employeeRepository.DeleteAsync(id);
        return RedirectToAction("Index","Employee");
    }

    

}
