namespace libCompEmp;

/// <summary>Employee belonging to one company.</summary>
public sealed class Employee
{
    private string _name;

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set
        {
            ValidateName(value, nameof(value));
            _name = value;
        }
    }

    public int CompanyId { get; set; }

    public Company? Company { get; set; }

    public Employee(string name, int id, int companyId)
    {
        ValidateName(name, nameof(name));
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "ID must be positive.");
        if (companyId <= 0)
            throw new ArgumentOutOfRangeException(nameof(companyId), "Company ID must be positive.");

        _name = name;
        Id = id;
        CompanyId = companyId;
    }

    public Employee(string name, int id, Company company)
        : this(name, id, company?.Id ?? throw new ArgumentNullException(nameof(company)))
    {
        Company = company;
    }

    private static void ValidateName(string? name, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", parameterName);
    }
}
