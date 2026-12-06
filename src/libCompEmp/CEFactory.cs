namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository repo;
    private bool disposed;

    public CEFactory(Repository repository)
    {
        repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    //компания
    public Company CreateCompany(string companyName)
    {
        if (disposed) throw new ObjectDisposedException(nameof(CEFactory));

        int newId = 1;
        //если компании уже есть берем максимальный ид и прибавляем 1
        if (repo.Context.Companies.Count > 0)
        {
            newId = repo.Context.Companies.Max(c => c.Id) + 1;
        }

        var newCompany = new Company(companyName, newId);
        repo.Context.Companies.Add(newCompany); //добав в контекст
        return newCompany;
    }

    //сотрудники по ID компании
    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        if (disposed) throw new ObjectDisposedException(nameof(CEFactory));

        var comp = repo.GetCompany(companyId);
        if (comp == null) return null;

        return CreateEmployee(employeeName, comp);
    }

    //создать сотрудника по объекту компании
    public Employee? CreateEmployee(string employeeName, Company company)
    {
        if (disposed) throw new ObjectDisposedException(nameof(CEFactory));
        if (company == null) return null;

        int newId = 1;
        //максимальный ид сотрудника внутри этой компании
        if (company.Employees.Count > 0)
        {
            newId = company.Employees.Max(e => e.Id) + 1;
        }

        var newEmp = new Employee(employeeName, newId, company);
        company.Employees.Add(newEmp); //добав в список компании
        return newEmp;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        GC.SuppressFinalize(this);
    }
}