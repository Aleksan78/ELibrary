using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELibrary.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }

        // навигационное свойство: один автор может иметь много книг
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
