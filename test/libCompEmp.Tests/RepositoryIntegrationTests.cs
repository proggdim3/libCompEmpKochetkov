using libCompEmp;
using Xunit;

namespace libCompEmp.Tests
{
    public class RepositoryIntegrationTests
    {
        //полный сценарий
        [Fact]
        public void FullScenario_WorksCorrectly()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var comp1 = repo.AddCompany("Tech");
            var comp2 = repo.AddCompany("Soft");
            repo.AddEmployee("Ivan", comp1!);
            repo.AddEmployee("Petr", comp1!);
            repo.AddEmployee("Alex", comp2!);
            Assert.Equal(2, repo.GetCompanies().Count());
            Assert.Equal(2, repo.GetEmployees(comp1!).Count());
            Assert.Equal(1, repo.GetEmployees(comp2!).Count());
            Assert.NotNull(repo.GetEmployee(1, comp1!.Id));
        }

        //удаление компании со связанными сотрудниками
        [Fact]
        public void RemoveCompany_WithEmployees_RemovesEverything()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var comp = repo.AddCompany("CascadeCompany");
            var emp1 = repo.AddEmployee("Employee 1", comp!);
            var emp2 = repo.AddEmployee("Employee 2", comp!);
            repo.RemoveCompany(comp!);
            Assert.Null(repo.GetCompany(comp!.Id));
            Assert.Null(repo.GetEmployee(emp1!.Id, comp.Id));
            Assert.Null(emp1.Company);
            Assert.Null(emp2!.Company);
        }
    }
}