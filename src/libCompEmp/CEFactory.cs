namespace libCompEmp;

/// <summary>Creates entities and immediately adds them to the shared context.</summary>
public sealed class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        ThrowIfDisposed();
        var id = _repo.Context.Companies.Count == 0
            ? 1
            : _repo.Context.Companies.Max(company => company.Id) + 1;

        var company = new Company(companyName, id);
        _repo.Context.Companies.Add(company);
        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ThrowIfDisposed();
        var company = _repo.GetCompany(companyId);
        return company is null ? null : CreateEmployee(employeeName, company);
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        ThrowIfDisposed();
        if (company is null || string.IsNullOrWhiteSpace(employeeName))
            return null;

        var storedCompany = _repo.GetCompany(company.Id);
        if (storedCompany is null)
            return null;

        var id = storedCompany.Employees.Count == 0
            ? 1
            : storedCompany.Employees.Max(employee => employee.Id) + 1;

        var employee = new Employee(employeeName, id, storedCompany);
        storedCompany.Employees.Add(employee);
        return employee;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));
    }
}
