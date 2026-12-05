namespace libCompEmp;

/// <summary>Repository that reads and updates the shared application context.</summary>
public sealed class Repository : IRepository, IDisposable
{
    private CEFactory? _factory;
    private bool _disposed;

    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void FactoryRegistration(CEFactory factory)
    {
        ThrowIfDisposed();
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public Company? AddCompany(string companyName)
    {
        ThrowIfDisposed();
        return _factory?.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(companieslist);
        if (companieslist.Any(company => company is null))
            throw new ArgumentException("The collection cannot contain null companies.", nameof(companieslist));

        var replacement = companieslist.ToList();
        if (replacement.Select(company => company.Id).Distinct().Count() != replacement.Count)
            throw new ArgumentException("Company IDs must be unique.", nameof(companieslist));

        foreach (var oldCompany in Context.Companies)
        {
            if (replacement.Contains(oldCompany))
                continue;
            foreach (var employee in oldCompany.Employees)
                employee.Company = null;
            oldCompany.Employees.Clear();
        }

        Context.Companies.Clear();
        foreach (var company in replacement)
        {
            foreach (var employee in company.Employees)
            {
                employee.CompanyId = company.Id;
                employee.Company = company;
            }
            Context.Companies.Add(company);
        }
        return replacement.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(company);
        var existing = GetCompany(company.Id);
        if (existing is null)
            return null;

        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        ThrowIfDisposed();
        if (company is null)
            return;

        var existing = GetCompany(company.Id);
        if (existing is null)
            return;

        foreach (var employee in existing.Employees)
            employee.Company = null;
        existing.Employees.Clear();
        Context.Companies.Remove(existing);
    }

    public IEnumerable<Company> GetCompanies()
    {
        ThrowIfDisposed();
        return Context.Companies.ToList();
    }

    public Company? GetCompany(int id)
    {
        ThrowIfDisposed();
        return id <= 0 ? null : Context.Companies.FirstOrDefault(company => company.Id == id);
    }

    public Employee? AddEmployee(string employeeName, Company company)
    {
        ThrowIfDisposed();
        if (_factory is null || company is null)
            return null;
        return _factory.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        ThrowIfDisposed();
        return _factory?.CreateEmployee(employeeName, companyId);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(emplist);
        ArgumentNullException.ThrowIfNull(company);
        if (emplist.Any(employee => employee is null))
            throw new ArgumentException("The collection cannot contain null employees.", nameof(emplist));

        var storedCompany = GetCompany(company.Id)
            ?? throw new ArgumentException("The company must be present in the context.", nameof(company));
        var replacement = emplist.ToList();
        if (replacement.Select(employee => employee.Id).Distinct().Count() != replacement.Count)
            throw new ArgumentException("Employee IDs must be unique within a company.", nameof(emplist));

        foreach (var employee in replacement)
        {
            if (employee.Company is { } previousCompany && !ReferenceEquals(previousCompany, storedCompany))
                previousCompany.Employees.Remove(employee);
        }
        foreach (var oldEmployee in storedCompany.Employees)
            oldEmployee.Company = null;
        storedCompany.Employees.Clear();
        foreach (var employee in replacement)
        {
            employee.CompanyId = storedCompany.Id;
            employee.Company = storedCompany;
            storedCompany.Employees.Add(employee);
        }
        return replacement.Count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(company);
        var storedCompany = GetCompany(company.Id);
        if (storedCompany is null)
            return null;

        var existing = storedCompany.Employees.FirstOrDefault(item => item.Id == employee.Id);
        if (existing is null)
            return null;

        existing.Name = employee.Name;
        existing.CompanyId = storedCompany.Id;
        existing.Company = storedCompany;
        return existing;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        ThrowIfDisposed();
        if (employee is null || company is null)
            return;

        var storedCompany = GetCompany(company.Id);
        var existing = storedCompany?.Employees.FirstOrDefault(item => item.Id == employee.Id);
        if (existing is null)
            return;

        storedCompany!.Employees.Remove(existing);
        existing.Company = null;
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        ThrowIfDisposed();
        if (company is null)
            return Array.Empty<Employee>();

        var storedCompany = GetCompany(company.Id);
        return storedCompany is null
            ? Array.Empty<Employee>()
            : storedCompany.Employees.ToList();
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        ThrowIfDisposed();
        if (employeeId <= 0 || companyId <= 0)
            return null;

        var company = GetCompany(companyId);
        return company?.Employees.FirstOrDefault(employee => employee.Id == employeeId);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _factory?.Dispose();
        Context.Dispose();
        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
    }
}
