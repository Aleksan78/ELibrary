using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELibrary.Models
{/// <summary>
/// Перечисление допустимых документов для регистрации пользоватлей
/// </summary>
    public enum Documents
    {
        Passport,

        Driverslicense,

        ResidentCard

    }
    public class User
    {
        public int Id { get; set; }
        public Documents Document { get; set; }
        public string NumberDoc { get; set; }
        public string FirstName { get; set; }
        public string LasttName { get; set; }
        public string? Email { get; set; }

        // Навигационное свойство для связи с UserBook
        public List<UserBook> UserBooks { get; set; } = new List<UserBook>();
    }
}
