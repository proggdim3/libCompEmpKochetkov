namespace libCompEmp;
public interface IRepository
{
    ApplicationContext Context { get; }
    void FactoryRegistration(CEFactory factory);

    //компания
    Company? AddCompany(string companyName);
    int AddCompanies(List<Company> companiesList);
    Company? UpdateCompany(Company company);
    void RemoveCompany(Company company);
    IEnumerable<Company> GetCompanies();
    Company? GetCompany(int id);

    //сотрудники
    Employee? AddEmployee(string employeeName, Company company);
    Employee? AddEmployee(string employeeName, int companyId);
    int AddEmployees(List<Employee> empList, Company company);
    Employee? UpdateEmployee(Employee employee, Company company);
    void RemoveEmployee(Employee employee, Company company);
    IEnumerable<Employee> GetEmployees(Company company);
    Employee? GetEmployee(int employeeId, int companyId);
}