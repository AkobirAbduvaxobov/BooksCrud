using BooksCrud.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BooksCrud.Api.Persistence.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _appDbContext;

    public BookRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<long> AddAsync(Book book)
    {
        await _appDbContext.Books.AddAsync(book);
        await _appDbContext.SaveChangesAsync();
        return book.BookId;
    }

    public async Task DeleteAsync(Book book)
    {
        _appDbContext.Remove(book);
        await _appDbContext.SaveChangesAsync();
    }

    public async Task<List<Book>> GetAllAsync()
    {
        var books = await _appDbContext.Books.ToListAsync();
        return books;
    }

    public async Task<Book?> GetByIdAsync(long bookId)
    {
        var book = await _appDbContext.Books.FirstOrDefaultAsync(b => b.BookId == bookId);
        return book;
    }

    public async Task UpdateAsync(Book book)
    {
        _appDbContext.Books.Update(book);
        await _appDbContext.SaveChangesAsync();
    }
}
