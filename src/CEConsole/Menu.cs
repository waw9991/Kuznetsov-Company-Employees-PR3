using libCompEmp;

namespace CEConsole;

public sealed class Menu
{
    private readonly Repository _repository;

    public Menu(Repository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public void Run()
    {
        var running = true;
        while (running)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: CompanyMenu(); break;
                case 2: EmployeeMenu(); break;
                case 3: ShowAllData(); break;
                case 4: ClearAllData(); break;
                case 5: running = false; break;
                default: ViewUtils.PrintError("Выберите пункт от 1 до 5."); ViewUtils.WaitForKey(); break;
            }
        }
    }

    private void CompanyMenu()
    {
        var back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: AddCompany(); break;
                case 2: ShowCompanies(); break;
                case 3: UpdateCompany(); break;
                case 4: DeleteCompany(); break;
                case 5: back = true; break;
                default: ViewUtils.PrintError("Выберите пункт от 1 до 5."); ViewUtils.WaitForKey(); break;
            }
        }
    }

    private void EmployeeMenu()
    {
        var back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников компании");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: AddEmployee(); break;
                case 2: ShowEmployees(); break;
                case 3: UpdateEmployee(); break;
                case 4: DeleteEmployee(); break;
                case 5: back = true; break;
                default: ViewUtils.PrintError("Выберите пункт от 1 до 5."); ViewUtils.WaitForKey(); break;
            }
        }
    }

    private void AddCompany()
    {
        var name = ConsoleInput.ReadString("Название компании: ");
        if (string.IsNullOrWhiteSpace(name))
            ViewUtils.PrintError("Название компании не может быть пустым.");
        else
        {
            var company = _repository.AddCompany(name);
            ViewUtils.PrintMessage(company is null
                ? "Не удалось создать компанию."
                : $"Компания добавлена с ID {company.Id}.");
        }
        ViewUtils.WaitForKey();
    }

    private void ShowCompanies()
    {
        var companies = _repository.GetCompanies().ToList();
        if (companies.Count == 0)
            ViewUtils.PrintMessage("Список компаний пуст.");
        else
            companies.ForEach(ViewUtils.PrintCompanyInfo);
        ViewUtils.WaitForKey();
    }

    private void UpdateCompany()
    {
        var company = _repository.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
            ViewUtils.PrintError("Компания не найдена.");
        else
        {
            var name = ConsoleInput.ReadString("Новое название: ");
            if (string.IsNullOrWhiteSpace(name))
                ViewUtils.PrintError("Название компании не может быть пустым.");
            else
            {
                company.Name = name;
                _repository.UpdateCompany(company);
                ViewUtils.PrintMessage("Компания обновлена.");
            }
        }
        ViewUtils.WaitForKey();
    }

    private void DeleteCompany()
    {
        var company = _repository.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
            ViewUtils.PrintError("Компания не найдена.");
        else if (ConsoleInput.Confirm($"Удалить компанию «{company.Name}» и её сотрудников? (да/нет): "))
        {
            _repository.RemoveCompany(company);
            ViewUtils.PrintMessage("Компания и связанные сотрудники удалены.");
        }
        else
            ViewUtils.PrintMessage("Действие отменено.");
        ViewUtils.WaitForKey();
    }

    private void AddEmployee()
    {
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(companyId);
        if (company is null)
            ViewUtils.PrintError("Компания не найдена.");
        else
        {
            var name = ConsoleInput.ReadString("Имя сотрудника: ");
            var employee = _repository.AddEmployee(name ?? string.Empty, companyId);
            ViewUtils.PrintMessage(employee is null
                ? "Не удалось добавить сотрудника. Проверьте имя."
                : $"Сотрудник добавлен с ID {employee.Id}.");
        }
        ViewUtils.WaitForKey();
    }

    private void ShowEmployees()
    {
        var company = _repository.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
            ViewUtils.PrintError("Компания не найдена.");
        else
        {
            var employees = _repository.GetEmployees(company).ToList();
            if (employees.Count == 0)
                ViewUtils.PrintMessage("У компании пока нет сотрудников.");
            else
                employees.ForEach(ViewUtils.PrintEmployeeInfo);
        }
        ViewUtils.WaitForKey();
    }

    private void UpdateEmployee()
    {
        var company = _repository.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
            ViewUtils.PrintError("Компания не найдена.");
        else
        {
            var employee = _repository.GetEmployee(ConsoleInput.ReadInt("ID сотрудника: "), company.Id);
            if (employee is null)
                ViewUtils.PrintError("Сотрудник не найден.");
            else
            {
                var name = ConsoleInput.ReadString("Новое имя: ");
                if (string.IsNullOrWhiteSpace(name))
                    ViewUtils.PrintError("Имя сотрудника не может быть пустым.");
                else
                {
                    var update = new Employee(name, employee.Id, company);
                    _repository.UpdateEmployee(update, company);
                    ViewUtils.PrintMessage("Сотрудник обновлён.");
                }
            }
        }
        ViewUtils.WaitForKey();
    }

    private void DeleteEmployee()
    {
        var company = _repository.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
            ViewUtils.PrintError("Компания не найдена.");
        else
        {
            var employee = _repository.GetEmployee(ConsoleInput.ReadInt("ID сотрудника: "), company.Id);
            if (employee is null)
                ViewUtils.PrintError("Сотрудник не найден.");
            else if (ConsoleInput.Confirm($"Удалить сотрудника «{employee.Name}»? (да/нет): "))
            {
                _repository.RemoveEmployee(employee, company);
                ViewUtils.PrintMessage("Сотрудник удалён.");
            }
            else
                ViewUtils.PrintMessage("Действие отменено.");
        }
        ViewUtils.WaitForKey();
    }

    private void ShowAllData()
    {
        var companies = _repository.GetCompanies().ToList();
        ViewUtils.PrintHeader("Просмотр данных");
        ViewUtils.PrintMessage($"Всего компаний: {companies.Count}");
        foreach (var company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);
            foreach (var employee in _repository.GetEmployees(company))
                ViewUtils.PrintEmployeeInfo(employee);
        }
        if (companies.Count == 0)
            ViewUtils.PrintMessage("Контекст пуст.");
        ViewUtils.WaitForKey();
    }

    private void ClearAllData()
    {
        if (!ConsoleInput.Confirm("Очистить все компании и сотрудников? (да/нет): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
        }
        else
        {
            foreach (var company in _repository.GetCompanies().ToList())
                _repository.RemoveCompany(company);
            ViewUtils.PrintMessage("Все данные удалены.");
        }
        ViewUtils.WaitForKey();
    }
}
