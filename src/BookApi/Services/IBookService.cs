using Books.Api.Models;

namespace Books.Api.Services;

public interface IBookService
{
    public Guid Add(Book book);
    public void Update(Guid id, Book book);
    public void Delete(Guid bookId);
    public List<Book> GetAll();
    Book? GetById(Guid id);
}
