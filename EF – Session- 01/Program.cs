using Microsoft.EntityFrameworkCore;

namespace EF___Session__01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#region Requirement 1: Console Application using Entity Framework Core
            //Console.WriteLine("ReadMore Books - EF Core Console Application");
            //Console.WriteLine();
            //#endregion


    //        #region Requirement 6: Demonstrate that the database is created correctly
    //        using var context = new BookstoreContext();

    //        // 6.1 Check the connection to the database
    //        Console.WriteLine($"Database: {context.Database.GetDbConnection().Database}");
    //        Console.WriteLine($"Can connect: {context.Database.CanConnect()}");
    //        Console.WriteLine();

    //        // 6.2 Insert sample data (only once)
    //        if (!context.Books.Any())
    //        {
    //            var category = new Category
    //            {
    //                Name = "Fiction",
    //                Description = "Novels and stories",
    //                IsActive = true
    //            };

    //            var author = new Author
    //            {
    //                FirstName = "Naguib",
    //                LastName = "Mahfouz",
    //                Email = "n.mahfouz@email.com",
    //                DateOfBirth = new DateTime(1911, 12, 11)
    //            };

    //            var book = new Book
    //            {
    //                Title = "Cairo Trilogy",
    //                ISBN = "9780385264662",
    //                Price = 250m,
    //                NumberOfPages = 1313,
    //                PublicationYear = 1957,
    //                IsInStock = true,
    //                Author = author,
    //                Category = category
    //            };

    //            context.Books.Add(book);
    //            context.SaveChanges();
    //        }

    //        // 6.3 Show row counts from the database
    //        Console.WriteLine("=== Row counts ===");
    //        Console.WriteLine($"Books: {context.Books.Count()}");
    //        Console.WriteLine($"Authors: {context.Authors.Count()}");
    //        Console.WriteLine($"Categories: {context.Categories.Count()}");
    //        Console.WriteLine();

    //        // 6.4 Show the tables and columns created by convention
    //        Console.WriteLine("=== Tables and columns ===");
    //        foreach (var entity in context.Model.GetEntityTypes())
    //        {
    //            Console.WriteLine($"Table: {entity.GetTableName()}");
    //            foreach (var property in entity.GetProperties())
    //            {
    //                string nullability = property.IsNullable ? "NULL" : "NOT NULL";
    //                string key = property.IsPrimaryKey() ? "  [PK]" : "";
    //                Console.WriteLine($"   {property.Name} ({property.GetColumnType()}) {nullability}{key}");
    //            }
    //            Console.WriteLine();
    //        }
    //        #endregion
    //    }
    //}

    //#region Requirement 2: Use EF Core CONVENTIONS ONLY
    //// No Data Annotations and no Fluent API anywhere in this project.
    //// Keys, nullability, column types and relationships are decided by EF Core conventions.
    //#endregion




    //#region Requirement 4: Entities identified from the case study
    //public class Book
    //{
    //    public int BookId { get; set; }
    //    public string Title { get; set; } = null!;
    //    public string ISBN { get; set; } = null!;
    //    public decimal Price { get; set; }
    //    public int NumberOfPages { get; set; }
    //    public int PublicationYear { get; set; }
    //    public bool IsInStock { get; set; }

    //    public int AuthorId { get; set; }
    //    public Author Author { get; set; } = null!;

    //    public int CategoryId { get; set; }
    //    public Category Category { get; set; } = null!;
    //}

    //public class Author
    //{
    //    public int AuthorId { get; set; }
    //    public string FirstName { get; set; } = null!;
    //    public string LastName { get; set; } = null!;
    //    public string Email { get; set; } = null!;
    //    public string? Biography { get; set; }
    //    public DateTime DateOfBirth { get; set; }

    //    public ICollection<Book> Books { get; set; } = new List<Book>();
    //}

    //public class Category
    //{
    //    public int CategoryId { get; set; }
    //    public string Name { get; set; } = null!;
    //    public string Description { get; set; } = null!;
    //    public bool IsActive { get; set; }

    //    public ICollection<Book> Books { get; set; } = new List<Book>();
    //}
    //#endregion


    //#region Requirement 5: Appropriate DbContext
    //public class BookstoreContext : DbContext
    //{
    //    public DbSet<Book> Books { get; set; } = null!;
    //    public DbSet<Author> Authors { get; set; } = null!;
    //    public DbSet<Category> Categories { get; set; } = null!;
    //    #endregion

//            #region Requirement 3: Use SQL Server as the database provider
//            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//        {
//            optionsBuilder.UseSqlServer(
//                "Server=.;Database=ReadMoreBooksDb;Trusted_Connection=True;TrustServerCertificate=True;");
//        }
        
//    }
//    #endregion
//}
