using Books.Api.Models;
using Books.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Books.Api.Controllers;

[Route("api")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly IBookService bookService;

    public BooksController()
    {
        bookService = new BookService();
    }

    [HttpGet]
    public List<Book> GetAll()
    {
        return bookService.GetAll();
    }

    [HttpGet("books/get-by-id")]
    public Book? GetById(Guid id)
    {
        return bookService.GetById(id);
    }

    [HttpPost("books/create")]
    public Guid Create(Book book)
    {
        return bookService.Add(book);
    }

    [HttpPut("books/update")]
    public void Update(Guid id, Book book)
    {
        bookService.Update(id, book);
    }

    [HttpDelete("books/delete")]
    public void Delete(Guid id)
    {
        bookService.Delete(id);
    }
}
