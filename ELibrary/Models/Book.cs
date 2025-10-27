namespace ELibrary.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int ManufactYear { get; set; }

        // Связь "многие к одному" с Author
        public int AuthorId { get; set; }
        public Author Author { get; set; }

        // Связь "многие к одному" с Genre
        public int GenreId { get; set; }
        public Genre Genre { get; set; }

        // Связь "многие ко многим" через UserBook
        public List<UserBook> UserBooks { get; set; } = new List<UserBook>();
    }
}
