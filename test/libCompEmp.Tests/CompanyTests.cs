using libCompEmp;
using Xunit;

namespace libCompEmp.Tests
{
    public class CompanyTests
    {
        //тест 1 добавление без фабрики
        [Fact]
        public void AddCompany_WithoutFactory_ReturnsNull()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var result = repo.AddCompany("Test");
            Assert.Null(result);
        }

        //тест 2 и 3 добавление с фабрикой и проверка ид
        [Fact]
        public void AddCompany_WithFactory_CreatesAndAddsToContext()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var comp1 = repo.AddCompany("Comp1");
            var comp2 = repo.AddCompany("Comp2");
            Assert.NotNull(comp1);
            Assert.Equal(1, comp1.Id);
            Assert.Equal(2, comp2!.Id);
            Assert.Equal(2, context.Companies.Count);
        }

        //тест 5 получение по ид
        [Fact]
        public void GetCompany_ById_ReturnsCompany()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var comp = repo.AddCompany("Test");
            var found = repo.GetCompany(comp!.Id);
            Assert.Same(comp, found);
        }

        //тест 6 некорректный ид
        [Fact]
        public void GetCompany_InvalidId_ReturnsNull()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            Assert.Null(repo.GetCompany(0));
            Assert.Null(repo.GetCompany(-1));
        }

        //тест 7 обновление
        [Fact]
        public void UpdateCompany_ChangesName()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var comp = repo.AddCompany("OldName");
            var updateComp = new Company("NewName", comp!.Id);

            var updated = repo.UpdateCompany(updateComp);

            Assert.Equal("NewName", updated!.Name);
            Assert.Equal(comp.Id, updated.Id);
        }
    }
}