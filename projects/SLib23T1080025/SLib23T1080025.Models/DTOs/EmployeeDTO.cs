using SLib23T1080025.Models.Entities;
namespace SLib23T1080025.Models.DTOs;
public class EmployeeDTO : Employee
{
    public int LoanCount { get; set; }
    public string FullName => string.Join(" ", new[] { LastName, FirstName }.Where(x => !string.IsNullOrWhiteSpace(x)));
}
