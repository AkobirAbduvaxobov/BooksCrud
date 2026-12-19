using BooksCrud.Api.Models;

namespace BooksCrud.Api.Persistence.Repositories;

public interface IBookRepository
{
    public Task<long> AddAsync(Book book);
    public Task<Book?> GetByIdAsync(long bookId);
    public Task<List<Book>> GetAllAsync();
    public Task DeleteAsync(Book book);
    public Task UpdateAsync(Book book);
}