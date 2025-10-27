using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELibrary.Models
{
    public class Genre
    {
        public int GenreId { get; set; }
        public string Name { get; set; }

        // навигационное свойство: один жанр может включать много книг
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
