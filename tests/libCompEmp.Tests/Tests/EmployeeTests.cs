using libCompEmp;

namespace libCompEmp.Tests;

public sealed class EmployeeTests
{
    [Fact]
    public void Constructor_WithCompanyId_SetsIdentityWithoutObjectLink()
    {
        var employee = new Employee("Ivan Petrov", 3, 8);

        Assert.Equal(3, employee.Id);
        Assert.Equal("Ivan Petrov", employee.Name);
        Assert.Equal(8, employee.CompanyId);
        Assert.Null(employee.Company);
    }

    [Fact]
    public void Constructor_WithCompany_SetsBothCompanyReferences()
    {
        var company = new Company("Northwind", 4);
        var employee = new Employee("Ivan Petrov", 1, company);

        Assert.Same(company, employee.Company);
        Assert.Equal(company.Id, employee.CompanyId);
    }

    [Fact]
    public void Constructor_WithNullCompany_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new Employee("Ivan", 1, (Company)null!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructors_RejectEmptyName(string? name)
    {
        Assert.Throws<ArgumentException>(() => new Employee(name!, 1, 2));
        Assert.Throws<ArgumentException>(() => new Employee(name!, 1, new Company("Northwind", 2)));
    }

    [Fact]
    public void NameSetter_RejectsEmptyNameWithoutChangingValue()
    {
        var employee = new Employee("Ivan", 1, 2);

        Assert.Throws<ArgumentException>(() => employee.Name = "\t");
        Assert.Equal("Ivan", employee.Name);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, 2)]
    public void Constructor_RejectsNonPositiveIds(int employeeId, int companyId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Employee("Ivan", employeeId, companyId));
    }
}
