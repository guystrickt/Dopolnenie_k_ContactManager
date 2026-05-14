using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ContactManager.Models // Убедитесь, что пространство имен соответствует вашему проекту
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // Инициализация

        public List<Contact> Contacts { get; set; } = new List<Contact>(); // Инициализация
    }
}
