using System.Data;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.Linq;
using ELibrary.Models;
using ELibrary.Repositories;

namespace ELibrary
{

    class Program()
    {
        static void Main(string[] args)
        {
            //// Создаем контекст для добавления данных
            //using (var db = new AppContext())
            //{
            //    // Пересоздаем базу
            //    db.Database.EnsureDeleted();
            //    db.Database.EnsureCreated();

            //    // Заполняем данными
            //    var user1 = new User { FirstName = "Иван", LasttName = "Иванов", Document = Documents.Passport , NumberDoc ="PC1717245" };
            //    var user2 = new User { FirstName = "Кузьма", LasttName = "Ивлев", Document = Documents.Driverslicense, NumberDoc = "AE123123" };
            //    var user3 = new User { FirstName = "Софья", LasttName = "Петрова", Document = Documents.Passport, NumberDoc = "PM1425789" };
            //    var user4 = new User { FirstName = "Аргабай", LasttName = "Тынрезов", Document = Documents.ResidentCard, NumberDoc = "RK171722456" };


            //    db.Users.AddRange(user1, user2, user3, user4);
            //    db.SaveChanges();

            //    var book1 = new Book { Name = "Война и мир", Author = "Л.Н. Толстой", ManufactYear = 2020, Price = 150.22M };
            //    var book2 = new Book { Name = "Преступление и наказание", Author = "Ф.М. Достоевский", ManufactYear = 2003, Price = 55.00M };
            //    var book3 = new Book { Name = "Мертвые Души", Author = "Н.В. Гоголь", ManufactYear = 1986, Price = 300.21M };
            //    var book4 = new Book { Name = "Горе от ума", Author = "А.С. Грибоедов", ManufactYear = 1999, Price = 407.22M };
            //    var book5 = new Book { Name = "Аэлита", Author = "А.Н. Толстой", ManufactYear = 2015, Price = 147.12M };
            //    var book6 = new Book { Name = "Час быка", Author = "И.А. Ефремов", ManufactYear = 1992, Price = 150.27M };

            //    db.Books.AddRange(book1, book2, book3, book4, book5, book6);
            //    db.SaveChanges();

            //    var userbook1 = new UserBook
            //    {
            //        UserId = 2,
            //        BookId = 6,
            //        BorrowedAt = new DateTime(2025, 9, 26, 16, 25, 0) // год, месяц, день, час, минута, секунда
            //    };

            //    var userbook2 = new UserBook
            //    {
            //        UserId = 1,
            //        BookId = 2,
            //        BorrowedAt = new DateTime(2025, 01, 23, 12, 34, 0),
            //        ReturnedAt = new DateTime(2025, 03, 11, 16, 11, 0)

            //    };
            //    db.UserBooks.AddRange(userbook1, userbook2);
            //    db.SaveChanges();
            //}

            //using (var db = new AppContext())
            //{
            //    var userRepo = new UserRepository(db);
            //    var bookRepo = new BookRepository(db);

            //    // Добавляем нового пользователя
            //    var newUser = new User { FirstName = "Мария", LasttName = "Сидорова", Document = Documents.Passport, NumberDoc = "PP123456" };
            //    userRepo.Add(newUser);

            //    // Добавляем новую книгу
            //    var newBook = new Book { Name = "1984", Author = "Дж. Оруэлл", Price = 200.5M, ManufactYear = 2019 };
            //    bookRepo.Add(newBook);

            //    // Обновляем имя пользователя
            //    userRepo.UpdateFirstName(newUser.Id, "Марина");

            //    // Обновляем год выпуска книги
            //    bookRepo.UpdateManufactYear(newBook.BookId, 2022);

            //    // Получаем всех пользователей
            //    var users = userRepo.GetAll();
            //    Console.WriteLine($"Всего пользователей: {users.Count}");

            //    // Удаляем книгу
            //    bookRepo.Delete(newBook.BookId);
            //}

            using (var db = new AppContext())
            {
                // Добавим авторов
                var author1 = new Author { Name = "Лев Толстой" };
                var author2 = new Author { Name = "Фёдор Достоевский" };
                db.Authors.AddRange(author1, author2);

                // Добавим жанры
                var genre1 = new Genre { Name = "Роман" };
                var genre2 = new Genre { Name = "Фантастика" };
                db.Genres.AddRange(genre1, genre2);
                db.SaveChanges();

                // Добавим книги
                var book1 = new Book { Name = "Война и мир", Price = 150.22M, ManufactYear = 2020, Author = author1, Genre = genre1 };
                var book2 = new Book { Name = "Преступление и наказание", Price = 99.90M, ManufactYear = 2003, Author = author2, Genre = genre1 };
                db.Books.AddRange(book1, book2);

                // Добавим пользователей
                var user1 = new User { FirstName = "Иван", LasttName = "Иванов", Document = Documents.Passport, NumberDoc = "AA123456" };
                var user2 = new User { FirstName = "Софья", LasttName = "Петрова", Document = Documents.Passport, NumberDoc = "BB654321" };
                db.Users.AddRange(user1, user2);
                db.SaveChanges();

                // Кто взял книгу на руки
                var take1 = new UserBook
                {
                    UserId = user1.Id,
                    BookId = book1.BookId,
                    BorrowedAt = DateTime.Now
                };

                var take2 = new UserBook
                {
                    UserId = user2.Id,
                    BookId = book2.BookId,
                    BorrowedAt = new DateTime(2025, 10, 1, 14, 0, 0),
                    ReturnedAt = new DateTime(2025, 10, 10, 10, 0, 0)
                };

                db.UserBooks.AddRange(take1, take2);
                db.SaveChanges();

                Console.WriteLine("База успешно создана и заполнена данными!");

                Console.ReadKey();
            }
            using (var db = new AppContext())
            {
                //  Показываем книги, которые сейчас на руках (ReturnedAt == null)
                var borrowedBooks = db.UserBooks
                    .Where(ub => ub.ReturnedAt == null)
                    .Select(ub => new
                    {
                        User = ub.User.FirstName + " " + ub.User.LasttName,
                        Book = ub.Book.Name,
                        BorrowedAt = ub.BorrowedAt
                    })
                    .ToList();

                Console.WriteLine("\n Книги, которые сейчас на руках:");
                foreach (var item in borrowedBooks)
                {
                    Console.WriteLine($"{item.User} держит книгу \"{item.Book}\" с {item.BorrowedAt:d}");
                }
                Console.ReadKey();
            }

            using (var db = new AppContext())
            {
                var bookRepo = new BookRepository(db);

                Console.WriteLine(" Книги жанра 'Роман' между 2000 и 2025 годами:");
                var books = bookRepo.GetBooksByGenreAndYearRange("Роман", 2000, 2025);
                foreach (var b in books)
                    Console.WriteLine($"- {b.Name} ({b.ManufactYear})");

                Console.WriteLine($"\n Количество книг Толстого: {bookRepo.GetBooksCountByAuthor("Лев Толстой")}");
                Console.WriteLine($" Количество романов: {bookRepo.GetBooksCountByGenre("Роман")}");

                Console.WriteLine($"\nЕсть ли у Толстого книга 'Война и мир'? → {bookRepo.HasBookByAuthorAndTitle("Лев Толстой", "Война и мир")}");

                Console.WriteLine($"\n Последняя книга: {bookRepo.GetLatestBook()?.Name}");

                Console.WriteLine("\n Все книги по алфавиту:");
                foreach (var b in bookRepo.GetAllBooksAlphabetically())
                    Console.WriteLine(b.Name);
            }
            using (var db = new AppContext())
            {
                // Инициализация репозиториев
                var userRepo = new UserRepository(db);
                var bookRepo = new BookRepository(db);

                // Пример: добавим жанр и автора
                var author = new Author { Name = "Лев Толстой" };
                var genre = new Genre { Name = "Роман" };
                db.Authors.Add(author);
                db.Genres.Add(genre);
                db.SaveChanges();

                // Добавим книгу
                var book = new Book { Name = "Война и мир", ManufactYear = 1869, Price = 199.99M, Author = author, Genre = genre };
                bookRepo.Add(book);

                // Проверим методы
                Console.WriteLine("Все книги по алфавиту:");
                foreach (var b in bookRepo.GetAllBooksAlphabetically())
                    Console.WriteLine($"- {b.Name} ({b.ManufactYear})");
                Console.ReadKey();
            }

        }
    }
}
        
    

