namespace libCompEmp;

/// <summary>Data-transfer representation of a company.</summary>
public sealed class CompanyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<EmployeeDto> Employees { get; set; } = new();
}
