using Books.Api.Models;
using System.Text.Json;

namespace Books.Api.Services;

public class BookService : IBookService
{



    private readonly string filePath;
    private readonly List<Book> books;

    public BookService()
    {
        filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Books.json");
        CheckFile();
        books = GetFromFile();
    }

    public Guid Add(Book book)
    {
        book.BookId = Guid.NewGuid();
        book.CreatedAt = DateTime.Now;
        book.UpdatedAt = DateTime.Now;

        books.Add(book);
        Save();

        return book.BookId;
    }

    public void Update(Guid id, Book book)
    {
        var bookFromDb = GetById(id);
        if (bookFromDb is null)
        {
            return;
        }

        bookFromDb.Title = book.Title;
        bookFromDb.Author = book.Author;
        bookFromDb.Year = book.Year;
        bookFromDb.Price = book.Price;
        bookFromDb.UpdatedAt = DateTime.Now;

        Save();
    }

    public void Delete(Guid id)
    {
        var bookFromDb = GetById(id);
        if (bookFromDb is null)
        {
            return;
        }

        books.Remove(bookFromDb);
        Save();
    }

    public List<Book> GetAll()
    {
        return books;
    }

    public Book? GetById(Guid id)
    {
        foreach (var book in books)
        {
            if (book.BookId == id)
            {
                return book;
            }
        }

        return null;
    }

    private void CheckFile()
    {
        var directory = Path.GetDirectoryName(filePath)!;
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "[]");
        }
    }

    private List<Book> GetFromFile()
    {
        var json = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Book>();
        }

        var books = JsonSerializer.Deserialize<List<Book>>(json);
        return books ?? new List<Book>();
    }

    private void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(books, options);
        File.WriteAllText(filePath, json);
    }
}
