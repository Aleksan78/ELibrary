using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELibrary.Models
{/// <summary>
/// Класс для зранения истории выдач книг
/// </summary>
    public class UserBook
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public DateTime BorrowedAt { get; set; }   // дата получения
        public DateTime? ReturnedAt { get; set; }  // дата возврата
    }

}
