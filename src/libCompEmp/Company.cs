namespace libCompEmp;

/// <summary>Company that owns a collection of employees.</summary>
public sealed class Company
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

    public List<Employee> Employees { get; set; } = new();

    public Company(string name, int id)
    {
        ValidateName(name, nameof(name));
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "ID must be positive.");

        _name = name;
        Id = id;
    }

    private static void ValidateName(string? name, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", parameterName);
    }
}
