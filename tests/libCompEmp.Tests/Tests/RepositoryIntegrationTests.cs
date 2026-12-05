using libCompEmp;

namespace libCompEmp.Tests;

public sealed class RepositoryIntegrationTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        using var context = new ApplicationContext();
        var repository = new Repository(context);

        Assert.Null(repository.AddCompany("Northwind"));
        Assert.Empty(context.Companies);
    }

    [Fact]
    public void AddCompany_WithFactory_AssignsIncreasingIdsAndUpdatesContext()
    {
        using var repository = CreateRepository();

        var first = repository.AddCompany("Northwind");
        var second = repository.AddCompany("Contoso");

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
        Assert.Same(first, repository.GetCompany(first.Id));
        Assert.Equal(2, repository.Context.Companies.Count);
    }

    [Fact]
    public void AddCompanies_ReplacesCollectionAndRepairsEmployeeLinks()
    {
        using var repository = CreateRepository();
        repository.AddCompany("Old");
        var first = new Company("Northwind", 10);
        var employee = new Employee("Ivan", 1, 99);
        first.Employees.Add(employee);
        var second = new Company("Contoso", 11);

        var count = repository.AddCompanies([first, second]);

        Assert.Equal(2, count);
        Assert.Collection(repository.GetCompanies(), item => Assert.Same(first, item), item => Assert.Same(second, item));
        Assert.Same(first, employee.Company);
        Assert.Equal(first.Id, employee.CompanyId);
    }

    [Fact]
    public void AddCompanies_NullList_ThrowsArgumentNullException()
    {
        using var repository = CreateRepository();

        Assert.Throws<ArgumentNullException>(() => repository.AddCompanies(null!));
    }

    [Fact]
    public void AddCompanies_EmptyList_ClearsContext()
    {
        using var repository = CreateRepository();
        repository.AddCompany("Northwind");

        Assert.Equal(0, repository.AddCompanies([]));
        Assert.Empty(repository.GetCompanies());
    }

    [Fact]
    public void GetCompanies_ReturnsSnapshot()
    {
        using var repository = CreateRepository();
        repository.AddCompany("Northwind");
        var snapshot = repository.GetCompanies();
        repository.AddCompany("Contoso");

        Assert.Single(snapshot);
        Assert.Equal(2, repository.GetCompanies().Count());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(20)]
    public void GetCompany_InvalidOrMissingId_ReturnsNull(int id)
    {
        using var repository = CreateRepository();

        Assert.Null(repository.GetCompany(id));
    }

    [Fact]
    public void UpdateCompany_ChangesExistingNameAndKeepsId()
    {
        using var repository = CreateRepository();
        var company = repository.AddCompany("Old")!;
        var update = new Company("New", company.Id);

        var result = repository.UpdateCompany(update);

        Assert.Same(company, result);
        Assert.Equal(company.Id, result!.Id);
        Assert.Equal("New", result.Name);
    }

    [Fact]
    public void UpdateCompany_MissingId_ReturnsNull()
    {
        using var repository = CreateRepository();

        Assert.Null(repository.UpdateCompany(new Company("Missing", 99)));
    }

    [Fact]
    public void UpdateCompany_NullArgument_ThrowsArgumentNullException()
    {
        using var repository = CreateRepository();

        Assert.Throws<ArgumentNullException>(() => repository.UpdateCompany(null!));
    }

    [Fact]
    public void RemoveCompany_RemovesCompanyAndDetachesEmployees()
    {
        using var repository = CreateRepository();
        var company = repository.AddCompany("Northwind")!;
        var first = repository.AddEmployee("Ivan", company)!;
        var second = repository.AddEmployee("Maria", company)!;

        repository.RemoveCompany(company);

        Assert.Null(repository.GetCompany(company.Id));
        Assert.Null(repository.GetEmployee(first.Id, company.Id));
        Assert.Null(repository.GetEmployee(second.Id, company.Id));
        Assert.Null(first.Company);
        Assert.Null(second.Company);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void RemoveCompany_MissingCompany_DoesNothing()
    {
        using var repository = CreateRepository();

        repository.RemoveCompany(new Company("Detached", 99));

        Assert.Empty(repository.Context.Companies);
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        using var context = new ApplicationContext();
        var company = new Company("Northwind", 1);
        context.Companies.Add(company);
        var repository = new Repository(context);

        Assert.Null(repository.AddEmployee("Ivan", company));
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyAndById_AssignsIdsAndMaintainsRelationships()
    {
        using var repository = CreateRepository();
        var firstCompany = repository.AddCompany("Northwind")!;
        var secondCompany = repository.AddCompany("Contoso")!;

        var first = repository.AddEmployee("Ivan", firstCompany)!;
        var second = repository.AddEmployee("Maria", firstCompany.Id)!;
        var otherCompanyEmployee = repository.AddEmployee("Alex", secondCompany.Id)!;

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
        Assert.Equal(1, otherCompanyEmployee.Id);
        Assert.Same(firstCompany, first.Company);
        Assert.Equal(firstCompany.Id, second.CompanyId);
        Assert.Contains(first, firstCompany.Employees);
        Assert.Same(secondCompany, otherCompanyEmployee.Company);
    }

    [Fact]
    public void AddEmployee_InvalidCompanyOrName_ReturnsNull()
    {
        using var repository = CreateRepository();
        var detached = new Company("Detached", 55);
        var company = repository.AddCompany("Northwind")!;

        Assert.Null(repository.AddEmployee("Ivan", 55));
        Assert.Null(repository.AddEmployee("Ivan", detached));
        Assert.Null(repository.AddEmployee("  ", company));
    }

    [Fact]
    public void AddEmployees_ReplacesEmployeesAndReturnsCount()
    {
        using var repository = CreateRepository();
        var company = repository.AddCompany("Northwind")!;
        var old = repository.AddEmployee("Old", company)!;
        var first = new Employee("Ivan", 10, company.Id);
        var second = new Employee("Maria", 11, company.Id);

        var count = repository.AddEmployees([first, second], company);

        Assert.Equal(2, count);
        Assert.Null(old.Company);
        Assert.Equal(new[] { first, second }, repository.GetEmployees(company));
        Assert.All(repository.GetEmployees(company), employee => Assert.Same(company, employee.Company));
    }

    [Fact]
    public void AddEmployees_EmptyList_ClearsCollection()
    {
        using var repository = CreateRepository();
        var company = repository.AddCompany("Northwind")!;
        var old = repository.AddEmployee("Ivan", company)!;

        Assert.Equal(0, repository.AddEmployees([], company));
        Assert.Empty(repository.GetEmployees(company));
        Assert.Null(old.Company);
    }

    [Fact]
    public void AddEmployees_NullArguments_ThrowArgumentNullException()
    {
        using var repository = CreateRepository();
        var company = repository.AddCompany("Northwind")!;

        Assert.Throws<ArgumentNullException>(() => repository.AddEmployees(null!, company));
        Assert.Throws<ArgumentNullException>(() => repository.AddEmployees([], null!));
    }

    [Fact]
    public void GetEmployees_NullOrUnknownCompany_ReturnsEmptyCollection()
    {
        using var repository = CreateRepository();

        Assert.Empty(repository.GetEmployees(null!));
        Assert.Empty(repository.GetEmployees(new Company("Detached", 99)));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    public void GetEmployee_InvalidIds_ReturnsNull(int employeeId, int companyId)
    {
        using var repository = CreateRepository();

        Assert.Null(repository.GetEmployee(employeeId, companyId));
    }

    [Fact]
    public void GetEmployee_FindsByBothIdsInContext()
    {
        using var repository = CreateRepository();
        var companyA = repository.AddCompany("A")!;
        var companyB = repository.AddCompany("B")!;
        var employeeA = repository.AddEmployee("Ivan", companyA)!;
        var employeeB = repository.AddEmployee("Maria", companyB)!;

        Assert.Same(employeeA, repository.GetEmployee(1, companyA.Id));
        Assert.Same(employeeB, repository.GetEmployee(1, companyB.Id));
        Assert.Null(repository.GetEmployee(2, companyB.Id));
    }

    [Fact]
    public void UpdateEmployee_ChangesExistingEmployeeAndKeepsIds()
    {
        using var repository = CreateRepository();
        var company = repository.AddCompany("Northwind")!;
        var employee = repository.AddEmployee("Old", company)!;
        var update = new Employee("New", employee.Id, company.Id);

        var result = repository.UpdateEmployee(update, company);

        Assert.Same(employee, result);
        Assert.Equal("New", result!.Name);
        Assert.Equal(employee.Id, result.Id);
        Assert.Equal(company.Id, result.CompanyId);
    }

    [Fact]
    public void UpdateEmployee_MissingEmployee_ReturnsNull()
    {
        using var repository = CreateRepository();
        var company = repository.AddCompany("Northwind")!;

        Assert.Null(repository.UpdateEmployee(new Employee("Missing", 99, company.Id), company));
    }

    [Fact]
    public void UpdateEmployee_NullArguments_ThrowArgumentNullException()
    {
        using var repository = CreateRepository();
        var company = repository.AddCompany("Northwind")!;
        var employee = repository.AddEmployee("Ivan", company)!;

        Assert.Throws<ArgumentNullException>(() => repository.UpdateEmployee(null!, company));
        Assert.Throws<ArgumentNullException>(() => repository.UpdateEmployee(employee, null!));
    }

    [Fact]
    public void RemoveEmployee_RemovesExistingEmployeeAndIsSafeForMissingOne()
    {
        using var repository = CreateRepository();
        var company = repository.AddCompany("Northwind")!;
        var employee = repository.AddEmployee("Ivan", company)!;

        repository.RemoveEmployee(new Employee("Unknown", 99, company.Id), company);
        Assert.Single(company.Employees);

        repository.RemoveEmployee(employee, company);

        Assert.Empty(company.Employees);
        Assert.Null(employee.Company);
        Assert.Null(repository.GetEmployee(employee.Id, company.Id));
    }

    [Fact]
    public void Factory_ThrowsAfterDispose()
    {
        using var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        factory.Dispose();

        Assert.Throws<ObjectDisposedException>(() => factory.CreateCompany("Northwind"));
        Assert.Throws<ObjectDisposedException>(() => factory.CreateEmployee("Ivan", 1));
    }

    [Fact]
    public void Repository_ThrowsAfterDispose()
    {
        var repository = CreateRepository();
        repository.Dispose();

        Assert.Throws<ObjectDisposedException>(() => repository.GetCompanies());
    }

    [Fact]
    public void ApplicationContext_DisposeCanBeCalledMoreThanOnce()
    {
        var context = new ApplicationContext();

        context.Dispose();
        var exception = Record.Exception(context.Dispose);

        Assert.Null(exception);
    }

    private static Repository CreateRepository()
    {
        var repository = new Repository(new ApplicationContext());
        repository.FactoryRegistration(new CEFactory(repository));
        return repository;
    }
}
