namespace libCompEmp;

/// <summary>Data-transfer representation of an employee.</summary>
public sealed class EmployeeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CompanyId { get; set; }
}
