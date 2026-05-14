using System.ComponentModel.DataAnnotations;

namespace ContactManager.Models // Убедитесь, что пространство имен соответствует вашему проекту
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; } // Nullable

        [MaxLength(50)]
        public string? Phone { get; set; } // Nullable

        // --- Добавленные свойства ---
        public int? DepartmentId { get; set; } // Внешний ключ

        public Department? Department { get; set; } // Ссылочная навигация
        // ---------------------------
    }
}
