using System.ComponentModel.DataAnnotations;

namespace EmployeeManagmentSystem.Models.ViewModels;

public class DepartmentViewModel
{
    [Key]
    public int DepartmentId { get; set; }
    [Required(ErrorMessage ="Department Name Is Required")]
    public string Name { get; set; }
   
}
