//using System;
//using System.Collections.Generic;
//using System.Linq;
//using ELibrary.Models;
//using Microsoft.EntityFrameworkCore;

//namespace ELibrary.Repositories
//{
//    public class BookRepository
//    {
//        private readonly AppContext _context;

//        public BookRepository(AppContext context)
//        {
//            _context = context;
//        }

//        //  Получить список книг определённого жанра и вышедших между годами
//        public List<Book> GetBooksByGenreAndYearRange(string genre, int yearFrom, int yearTo)
//        {
//            return _context.Books
//                .Include(b => b.Genre)
//                .Where(b => b.Genre.Name == genre &&
//                            int.Parse(b.ManufactYear) >= yearFrom &&
//                            int.Parse(b.ManufactYear) <= yearTo)
//                .ToList();
//        }

//        //  Получить количество книг определённого автора
//        public int GetBooksCountByAuthor(string authorName)
//        {
//            return _context.Books
//                .Include(b => b.Author)
//                .Count(b => b.Author.Name == authorName);
//        }

//        // Получить количество книг определённого жанра
//        public int GetBooksCountByGenre(string genreName)
//        {
//            return _context.Books
//                .Include(b => b.Genre)
//                .Count(b => b.Genre.Name == genreName);
//        }

//        // Проверить, есть ли книга определённого автора и названия
//        public bool HasBookByAuthorAndTitle(string authorName, string title)
//        {
//            return _context.Books
//                .Include(b => b.Author)
//                .Any(b => b.Author.Name == authorName && b.Name == title);
//        }

//        // Проверить, есть ли книга на руках у пользователя
//        public bool IsBookBorrowedByUser(int userId, int bookId)
//        {
//            return _context.UserBooks
//                .Any(ub => ub.UserId == userId && ub.BookId == bookId && ub.ReturnedAt == null);
//        }

//        // Количество книг на руках у пользователя
//        public int GetBorrowedBooksCountByUser(int userId)
//        {
//            return _context.UserBooks
//                .Count(ub => ub.UserId == userId && ub.ReturnedAt == null);
//        }

//        // Последняя вышедшая книга
//        public Book? GetLatestBook()
//        {
//            return _context.Books
//                .OrderByDescending(b => int.Parse(b.ManufactYear))
//                .FirstOrDefault();
//        }

//        // Все книги по алфавиту
//        public List<Book> GetAllBooksAlphabetically()
//        {
//            return _context.Books
//                .OrderBy(b => b.Name)
//                .ToList();
//        }

//        // Все книги по убыванию года выпуска
//        public List<Book> GetAllBooksByYearDescending()
//        {
//            return _context.Books
//                .OrderByDescending(b => int.Parse(b.ManufactYear))
//                .ToList();
//        }
//    }
//}


using ELibrary.Models;
using Microsoft.EntityFrameworkCore;


namespace ELibrary.Repositories
{
    public class BookRepository
    {
        private readonly AppContext _context;

        public BookRepository(AppContext context)
        {
            _context = context;
        }

        // CRUD
        public Book? GetById(int id) => _context.Books.FirstOrDefault(b => b.BookId == id);

        public List<Book> GetAll() => _context.Books.Include(b => b.Author).Include(b => b.Genre).ToList();

        public void Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.BookId == id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }

        public void UpdateYear(int id, int newYear)
        {
            var book = _context.Books.FirstOrDefault(b => b.BookId == id);
            if (book != null)
            {
                book.ManufactYear = newYear;
                _context.SaveChanges();
            }
        }

        // 🔍 Аналитические методы

        public List<Book> GetBooksByGenreAndYearRange(string genre, int yearFrom, int yearTo)
        {
            return _context.Books
                .Include(b => b.Genre)
                .Where(b => b.Genre.Name == genre && b.ManufactYear >= yearFrom && b.ManufactYear <= yearTo)
                .ToList();
        }

        public int GetBooksCountByAuthor(string authorName)
        {
            return _context.Books
                .Include(b => b.Author)
                .Count(b => b.Author.Name == authorName);
        }

        public int GetBooksCountByGenre(string genreName)
        {
            return _context.Books
                .Include(b => b.Genre)
                .Count(b => b.Genre.Name == genreName);
        }

        public bool HasBookByAuthorAndTitle(string authorName, string title)
        {
            return _context.Books
                .Include(b => b.Author)
                .Any(b => b.Author.Name == authorName && b.Name == title);
        }

        public bool IsBookBorrowedByUser(int userId, int bookId)
        {
            return _context.UserBooks.Any(ub => ub.UserId == userId && ub.BookId == bookId && ub.ReturnedAt == null);
        }

        public int GetBorrowedBooksCountByUser(int userId)
        {
            return _context.UserBooks.Count(ub => ub.UserId == userId && ub.ReturnedAt == null);
        }

        public Book? GetLatestBook()
        {
            return _context.Books.OrderByDescending(b => b.ManufactYear).FirstOrDefault();
        }

        public List<Book> GetAllBooksAlphabetically()
        {
            return _context.Books.OrderBy(b => b.Name).ToList();
        }

        public List<Book> GetAllBooksByYearDescending()
        {
            return _context.Books.OrderByDescending(b => b.ManufactYear).ToList();
        }
    }
}
