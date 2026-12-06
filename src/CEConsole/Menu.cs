using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository repo;

    public Menu()
    {
        repo = AppContextInitializer.CreateRepository();
    }

    //глав цикл программ
    public void Run()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");
            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1: CompanyMenu(); break;
                case 2: EmployeeMenu(); break;
                case 3: ViewData(); break;
                case 4: ClearData(); break;
                case 5: return; //выход
                default:
                    ViewUtils.PrintError("Такого пункта нет.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    //меню компан
    private void CompanyMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");
            int choice = ConsoleInput.ReadInt("Выберите пункт: ");
            if (choice == 5) return;

            switch (choice)
            {
                case 1:
                    string? name = ConsoleInput.ReadString("Введите название компании: ");
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        ViewUtils.PrintError("Название не может быть пустым.");
                    }
                    else
                    {
                        var comp = repo.AddCompany(name);
                        if (comp != null) ViewUtils.PrintMessage($"Компания '{comp.Name}' добавлена (ID: {comp.Id}).");
                    }
                    break;

                case 2:
                    var comps = repo.GetCompanies();
                    if (!comps.Any()) ViewUtils.PrintMessage("Список пуст.");
                    foreach (var c in comps)
                    {
                        Console.WriteLine($"[ID: {c.Id}] {c.Name} (Сотрудников: {c.Employees.Count})");
                    }
                    break;

                case 3:
                    int idUpd = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
                    var compToUpd = repo.GetCompany(idUpd);
                    if (compToUpd == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    string? newName = ConsoleInput.ReadString("Введите новое название: ");
                    if (string.IsNullOrWhiteSpace(newName)) { ViewUtils.PrintError("Название пустое."); break; }

                    //временный объект для обновления
                    var tempComp = new Company(newName, idUpd);
                    repo.UpdateCompany(tempComp);
                    ViewUtils.PrintMessage("Компания обновлена.");
                    break;

                case 4:
                    int idDel = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
                    var compToDel = repo.GetCompany(idDel);
                    if (compToDel == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    if (ConsoleInput.Confirm($"Удалить '{compToDel.Name}'? Все сотрудники тоже удалятся. (y(да)/n(нет)): "))
                    {
                        repo.RemoveCompany(compToDel);
                        ViewUtils.PrintMessage("Компания удалена.");
                    }
                    break;
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения.");
            Console.ReadKey();
        }
    }

    //меню сотрулники
    private void EmployeeMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            if (choice == 5) return;

            switch (choice)
            {
                case 1:
                    int compId = ConsoleInput.ReadInt("Введите ID компании: ");
                    var comp = repo.GetCompany(compId);
                    if (comp == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    string? empName = ConsoleInput.ReadString("Введите имя сотрудника: ");
                    if (string.IsNullOrWhiteSpace(empName)) { ViewUtils.PrintError("Имя пустое."); break; }
                    var newEmp = repo.AddEmployee(empName, comp);
                    if (newEmp != null) ViewUtils.PrintMessage($"Сотрудник '{newEmp.Name}' добавлен (ID: {newEmp.Id}).");
                    break;

                case 2:
                    int compIdView = ConsoleInput.ReadInt("Введите ID компании: ");
                    var compView = repo.GetCompany(compIdView);
                    if (compView == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    var emps = repo.GetEmployees(compView);
                    if (!emps.Any()) ViewUtils.PrintMessage("В компании нет сотрудников.");

                    foreach (var e in emps)
                    {
                        Console.WriteLine($"[ID: {e.Id}] {e.Name}");
                    }
                    break;

                case 3:
                    int cId = ConsoleInput.ReadInt("Введите ID компании: ");
                    var cObj = repo.GetCompany(cId);
                    if (cObj == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    int eId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
                    var empToUpd = repo.GetEmployee(eId, cId);
                    if (empToUpd == null) { ViewUtils.PrintError("Сотрудник не найден."); break; }
                    string? newEmpName = ConsoleInput.ReadString("Введите новое имя: ");
                    if (string.IsNullOrWhiteSpace(newEmpName)) { ViewUtils.PrintError("Имя пустое."); break; }
                    var tempEmp = new Employee(newEmpName, eId, cObj);
                    repo.UpdateEmployee(tempEmp, cObj);
                    ViewUtils.PrintMessage("Сотрудник обновлен.");
                    break;

                case 4:
                    int cIdDel = ConsoleInput.ReadInt("Введите ID компании: ");
                    var cDel = repo.GetCompany(cIdDel);
                    if (cDel == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    int eIdDel = ConsoleInput.ReadInt("Введите ID сотрудника: ");
                    var empToDel = repo.GetEmployee(eIdDel, cIdDel);
                    if (empToDel == null) { ViewUtils.PrintError("Сотрудник не найден."); break; }
                    if (ConsoleInput.Confirm("Удалить сотрудника? (y(да)/n(нет): "))
                    {
                        repo.RemoveEmployee(empToDel, cDel);
                        ViewUtils.PrintMessage("Сотрудник удален.");
                    }
                    break;
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения.");
            Console.ReadKey();
        }
    }

    //просмотрр данных
    private void ViewData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var comps = repo.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {comps.Count}\n");

        foreach (var c in comps)
        {
            Console.WriteLine($"[ID: {c.Id}] {c.Name} (сотрудников: {c.Employees.Count})");
            foreach (var e in c.Employees)
            {
                Console.WriteLine($"[Emp.ID: {e.Id}] {e.Name} → Компания: [{c.Name}]");
            }
        }
        Console.WriteLine("\nНажмите любую клавишу для продолжения.");
        Console.ReadKey();
    }

    //очистка
    private void ClearData()
    {
        ViewUtils.PrintHeader("Очистка всех данных");
        if (ConsoleInput.Confirm("Вы уверены, что хотите удалить все компании и сотрудников? (y(да)/n(нет)): "))
        {
            repo.Context.Companies.Clear();
            ViewUtils.PrintMessage("Все данные успешно очищены.");
        }
        else
        {
            ViewUtils.PrintMessage("Действие отменено.");
        }
        Console.WriteLine("\nНажмите любую клавишу для продолжения.");
        Console.ReadKey();
    }
}