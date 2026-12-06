using libCompEmp; //моя библиотека

namespace CEConsole;

public static class AppContextInitializer
{
    public static Repository CreateRepository()
    {
        var context = new ApplicationContext(); //хранилище
        var repo = new Repository(context); //репозиторий
        var factory = new CEFactory(repo); //фабрика
        repo.FactoryRegistration(factory); //связь фабрика и репозиторий
        return repo; //возвращение готовый репозиторий
    }
}