namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? factory; 
    public ApplicationContext Context { get; } 
    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    //подключ фабрику
    public void FactoryRegistration(CEFactory newFactory)
    {
        factory = newFactory;
    }

    //компании
    public Company? AddCompany(string companyName)
    {
        if (factory == null) return null;
        return factory.CreateCompany(companyName);
    }

    //список компаний полностью заменяет старые
    public int AddCompanies(List<Company> companiesList)
    {
        if (companiesList == null) throw new ArgumentNullException(nameof(companiesList));
        Context.Companies.Clear();
        foreach (var comp in companiesList)
        {
            Context.Companies.Add(comp);
        }
        return Context.Companies.Count;
    }

    //обновить название компании
    public Company? UpdateCompany(Company company)
    {
        if (company == null) throw new ArgumentNullException(nameof(company));
        if (string.IsNullOrWhiteSpace(company.Name)) throw new ArgumentException("Имя пустое", nameof(company));
        var oldCompany = GetCompany(company.Id);
        if (oldCompany == null) return null;

        oldCompany.Name = company.Name;
        return oldCompany;
    }

    //удалить компанию и отвязать сотрудников
    public void RemoveCompany(Company company)
    {
        if (company == null) return;
        foreach (var emp in company.Employees)
        {
            emp.Company = null; 
        }
        company.Employees.Clear();
        Context.Companies.Remove(company); 
    }

    //все компании
    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies.ToList();
    }

    //найти компан по ид
    public Company? GetCompany(int id)
    {
        if (id <= 0) return null;
        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    //сотрудники
    //добавить сотрудника в компанию
    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (factory == null || company == null) return null;
        return factory.CreateEmployee(employeeName, company);
    }

    //добавить сотрудника по ид компании
    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (factory == null) return null;
        var comp = GetCompany(companyId);
        if (comp == null) return null;
        return factory.CreateEmployee(employeeName, comp);
    }

    //добавить список сотрудников в компанию заменяет старых
    public int AddEmployees(List<Employee> empList, Company company)
    {
        if (company == null) throw new ArgumentNullException(nameof(company));
        if (empList == null) throw new ArgumentNullException(nameof(empList));
        company.Employees.Clear();
        foreach (var emp in empList)
        {
            company.Employees.Add(emp);
        }
        return company.Employees.Count;
    }

    //обновить имя сотрудника
    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee == null) throw new ArgumentNullException(nameof(employee));
        if (company == null) throw new ArgumentNullException(nameof(company));
        var oldEmp = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (oldEmp == null) return null;
        oldEmp.Name = employee.Name;
        return oldEmp;
    }

    //удалить сотрудника
    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee == null || company == null) return;
        var oldEmp = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (oldEmp != null)
        {
            company.Employees.Remove(oldEmp);
        }
    }

    //получить всех сотрудников компании
    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company == null) return new List<Employee>();
        return company.Employees.ToList();
    }

    //найти сотрудника по ид и ид компании
    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0 || companyId <= 0) return null;
        var comp = GetCompany(companyId);
        if (comp == null) return null;
        return comp.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}