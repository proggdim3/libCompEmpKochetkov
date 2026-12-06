using libCompEmp;
using Xunit;

namespace libCompEmp.Tests
{
    public class EmployeeTests
    {
        //тест 1 без фабрики
        [Fact]
        public void AddEmployee_WithoutFactory_ReturnsNull()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var comp = new Company("Test", 1);

            var result = repo.AddEmployee("Ivan", comp);
            Assert.Null(result);
        }

        //тест 2 и 4 добавление сотрудника и генерация ид
        [Fact]
        public void AddEmployee_WithFactory_CreatesAndAdds()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var comp = repo.AddCompany("Test");
            var emp1 = repo.AddEmployee("Ivan", comp!);
            var emp2 = repo.AddEmployee("Petr", comp!);
            Assert.NotNull(emp1);
            Assert.Equal(1, emp1.Id);
            Assert.Equal(2, emp2!.Id);
            Assert.Equal(2, comp.Employees.Count);
            Assert.Same(comp, emp1.Company);
        }

        //тест 6 получение по ид
        [Fact]
        public void GetEmployee_ById_ReturnsEmployee()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var comp = repo.AddCompany("Test");
            var emp = repo.AddEmployee("Ivan", comp!);
            var found = repo.GetEmployee(emp!.Id, comp.Id);
            Assert.Same(emp, found);
        }

        //тест 7 некорректные ид
        [Fact]
        public void GetEmployee_InvalidIds_ReturnsNull()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            Assert.Null(repo.GetEmployee(0, 1));
            Assert.Null(repo.GetEmployee(1, 0));
            Assert.Null(repo.GetEmployee(-1, -1));
        }

        //тест 8 обновление сотрудника
        [Fact]
        public void UpdateEmployee_ChangesName()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var comp = repo.AddCompany("Test");
            var emp = repo.AddEmployee("OldName", comp!);
            var updateEmp = new Employee("NewName", emp!.Id, comp!);
            var updated = repo.UpdateEmployee(updateEmp, comp);
            Assert.Equal("NewName", updated!.Name);
            Assert.Equal(emp.Id, updated.Id);
        }

        //тест 9 удаление сотрудника
        [Fact]
        public void RemoveEmployee_RemovesFromCompanyList()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var comp = repo.AddCompany("Test");
            var emp = repo.AddEmployee("Ivan", comp!);
            repo.RemoveEmployee(emp!, comp!);
            Assert.Empty(comp!.Employees);
        }
    }
}