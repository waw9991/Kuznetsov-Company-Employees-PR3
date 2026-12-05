using libCompEmp;

namespace libCompEmp.Tests;

public sealed class CompanyTests
{
    [Fact]
    public void Constructor_SetsIdNameAndInitializesEmployees()
    {
        var company = new Company("Northwind", 7);

        Assert.Equal(7, company.Id);
        Assert.Equal("Northwind", company.Name);
        Assert.Empty(company.Employees);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsEmptyName(string? name)
    {
        Assert.Throws<ArgumentException>(() => new Company(name!, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RejectsNonPositiveId(int id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Company("Northwind", id));
    }

    [Fact]
    public void NameSetter_RejectsWhitespace()
    {
        var company = new Company("Northwind", 1);

        Assert.Throws<ArgumentException>(() => company.Name = " \t ");
        Assert.Equal("Northwind", company.Name);
    }
}
