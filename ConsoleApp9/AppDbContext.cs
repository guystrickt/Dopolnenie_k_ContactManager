using ContactManager.Models;       // Убедитесь, что используете нужное пространство имен для моделей
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging; // Добавьте это using

namespace ContactManager.Data // Убедитесь, что пространство имен соответствует вашему проекту
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Contact> Contacts => Set<Contact>();

        // --- Добавленное свойство ---
        public DbSet<Department> Departments => Set<Department>();
        // ----------------------------

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
             base.OnConfiguring(optionsBuilder);
             optionsBuilder.UseSqlite("Data Source=contacts.db")
                          .LogTo(Console.WriteLine, LogLevel.Information)
                        .EnableDetailedErrors();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- Описание связи ---
            modelBuilder.Entity<Contact>()
                .HasOne(c => c.Department)      // Контакт имеет один отдел
                .WithMany(d => d.Contacts)      // Отдел имеет много контактов
                .HasForeignKey(c => c.DepartmentId) // Внешний ключ - DepartmentId
                .OnDelete(DeleteBehavior.Restrict); // Запрет удаления отдела, если есть связи
            // -----------------------

            // Если у вас уже есть конфигурация для Contact, добавьте эту связь в неё.

            base.OnModelCreating(modelBuilder); // Важно оставить это
        }
    }
}
