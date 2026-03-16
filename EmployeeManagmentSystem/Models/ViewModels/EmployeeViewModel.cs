using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagmentSystem.Models.ViewModels;

public class EmployeeViewModel
{
    public int EmployeeId { get; set; }
    [Required(ErrorMessage ="First Name Is Required")]
    [StringLength(50,ErrorMessage ="Firstname can not be more than 50")]
    public string FirstName { get; set; }
    [Required(ErrorMessage = "Last Name Is Required")]
    [StringLength(50, ErrorMessage = "Last Name can not be more than 50")]
    public string LastName { get; set; }
    [Required(ErrorMessage = "Date Of Birth Is Required")]
    [Display(Name ="Date Of Birth")]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }
    [Required(ErrorMessage = "Gender Is Required")]
    public string Gender { get; set; }
    [Required(ErrorMessage = "Email Address Is Required")]
    public string Email { get; set; }
    [Required(ErrorMessage = "Phone Number Is Required")]
    [Phone(ErrorMessage ="Invalid Phone Number")]
    public string PhoneNumber { get; set; }
    [Required(ErrorMessage = "Address Is Required")]
    public string Address { get; set; }
    public bool IsActive { get; set; }
    // Relationship with department table
   
    public int DepartmentId { get; set; }
    
}
