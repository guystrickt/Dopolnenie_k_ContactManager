using ContactManager.Data;
using ContactManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging; 

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=contacts.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString)
           .LogTo(Console.WriteLine, LogLevel.Information) 
           .EnableDetailedErrors() 
           );

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate(); 
}

using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
dbContext.Database.Migrate();

if (!dbContext.Departments.Any())
{
    var hrDepartment = new Department { Name = "HR" };
    var itDepartment = new Department { Name = "IT" };
    var salesDepartment = new Department { Name = "Sales" };

    dbContext.Departments.AddRange(hrDepartment, itDepartment, salesDepartment);
    await dbContext.SaveChangesAsync(); 
}


Console.WriteLine("\n--- Контакты с отделами (с Include) ---");
var contactsWithDepartments = await dbContext.Contacts
                                             .Include(c => c.Department) 
                                             .ToListAsync();

foreach (var contact in contactsWithDepartments)
{
    Console.WriteLine($"Имя: {contact.FullName} | Отдел: {contact.Department?.Name ?? "Нет отдела"}");
}

Console.WriteLine("\n--- Контакты с отделами (без Include) ---");
var contactsWithoutInclude = await dbContext.Contacts.ToListAsync();

foreach (var contact in contactsWithoutInclude)
{
    Console.WriteLine($"Имя: {contact.FullName} | Отдел: {contact.Department?.Name ?? "Нет отдела"}");
}

Console.WriteLine("--------------------------------------");

var itDept = await dbContext.Departments.FirstOrDefaultAsync(d => d.Name == "IT");
if (itDept != null)
{
    var newContact = new Contact
    {
        FullName = "Alice Wonderland",
        Email = "alice@example.com",
        DepartmentId = itDept.Id 
    };
    dbContext.Contacts.Add(newContact);
    await dbContext.SaveChangesAsync();

    Console.WriteLine($"\nНовый контакт 'Альберт Эпштейн' добавлен в отдел '{itDept.Name}'.");

    Console.WriteLine("\n--- Список контактов после добавления нового ---");
    var updatedContacts = await dbContext.Contacts
                                         .Include(c => c.Department)
                                         .ToListAsync();
    foreach (var contact in updatedContacts)
    {
        Console.WriteLine($"Имя: {contact.FullName} | Отдел: {contact.Department?.Name ?? "Нет отдела"}");
    }
}
else
{
    Console.WriteLine("\nОтдел 'IT' не найден для добавления нового контакта.");
}
Console.WriteLine("-------------------------------------------");

Console.WriteLine("\n--- Отделы с контактами ---");
var departmentsWithContacts = await dbContext.Departments
                                             .Include(d => d.Contacts.OrderBy(c => c.FullName)) 
                                             .ToListAsync();

foreach (var department in departmentsWithContacts)
{
    Console.WriteLine($"\nОтдел: {department.Name}");
    if (department.Contacts.Any())
    {
        Console.WriteLine("  Контакты:");
        foreach (var contact in department.Contacts)
        {
            Console.WriteLine($"    - {contact.FullName}");
        }
    }
    else
    {
        Console.WriteLine("  (Нет контактов)");
    }
}
Console.WriteLine("-------------------------");

Console.WriteLine("\n--- Попытка удаления отдела ---");
var targetDepartment = await dbContext.Departments.FirstOrDefaultAsync(d => d.Name == "HR");

if (targetDepartment != null)
{
    try
    {
        dbContext.Departments.Remove(targetDepartment);
        await dbContext.SaveChangesAsync();
        Console.WriteLine($"Отдел '{targetDepartment.Name}' успешно удален.");
    }
    catch (DbUpdateException ex)
    {
        Console.WriteLine($"Ошибка при удалении отдела '{targetDepartment.Name}': {ex.Message}");
        Console.WriteLine("Это ожидаемо, так как отдел связан с контактами (DeleteBehavior.Restrict).");

        var salesDepartment = await dbContext.Departments.FirstOrDefaultAsync(d => d.Name == "Sales");
        if (salesDepartment != null)
        {
            var contactsToReassign = await dbContext.Contacts.Where(c => c.DepartmentId == targetDepartment.Id).ToListAsync();
            foreach (var contact in contactsToReassign)
            {
                contact.DepartmentId = salesDepartment.Id;
            }
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Контакты из отдела '{targetDepartment.Name}' переназначены в отдел '{salesDepartment.Name}'.");

            try
            {
                var deptToReRemove = await dbContext.Departments.FindAsync(targetDepartment.Id);
                if (deptToReRemove != null)
                {
                    dbContext.Departments.Remove(deptToReRemove);
                    await dbContext.SaveChangesAsync();
                    Console.WriteLine($"Отдел '{targetDepartment.Name}' успешно удален после переназначения контактов.");
                }
            }
            catch (DbUpdateException innerEx)
            {
                Console.WriteLine($"Повторная попытка удаления не удалась: {innerEx.Message}");
            }
        }
        else
        {
            Console.WriteLine("Не удалось найти отдел 'Sales' для переназначения контактов.");
        }
    }
}
else
{
    Console.WriteLine("Отдел 'HR' не найден для удаления.");
}
Console.WriteLine("------------------------------");
