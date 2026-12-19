using BooksCrud.Api.Dtos;
using BooksCrud.Api.Models;
using BooksCrud.Api.Persistence.Repositories;

namespace BooksCrud.Api.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task DeleteAsync(long bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);

        if (book == null)
        {
            throw new Exception($"Book with id : {bookId} not found to delete");
        }

        await _bookRepository.DeleteAsync(book);
    }

    public async Task<List<BookGetDto>> GetAllAsync()
    {
        var books = await _bookRepository.GetAllAsync();

        var dtos = books.Select(b => new BookGetDto()
        {
            BookId = b.BookId,
            Author = b.Author,
            Price = b.Price,
            Year = b.Year,
            CreatedAt = b.CreatedAt.AddHours(5),
            UpdatedAt = b.UpdatedAt.AddHours(5),
            Title = b.Title
        }).ToList();

        return dtos;
    }

    public async Task<BookGetDto> GetByIdAsync(long bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);

        if (book == null)
        {
            throw new Exception($"Book with id : {bookId} not found");
        }

        var dto = new BookGetDto()
        {
            BookId = book.BookId,
            Author = book.Author,
            Price = book.Price,
            Year = book.Year,
            CreatedAt = book.CreatedAt.AddHours(5),
            UpdatedAt = book.UpdatedAt.AddHours(5),
            Title = book.Title
        };

        return dto;
    }

    public async Task<long> PostAsync(BookCreateDto bookCreateDto)
    {
        var book = new Book()
        {
            Title = bookCreateDto.Title,
            Price = bookCreateDto.Price,
            Year = bookCreateDto.Year,
            Author = bookCreateDto.Author,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        var id = await _bookRepository.AddAsync(book);
        return id;
    }

    public async Task PutAsync(long bookId, BookUpdateDto bookUpdateDto)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);

        if (book == null)
        {
            throw new Exception($"Book with id : {bookId} not found to update");
        }

        book.Author = bookUpdateDto.Author;
        book.Year = bookUpdateDto.Year;
        book.Price = bookUpdateDto.Price;
        book.Title = bookUpdateDto.Title;
        book.UpdatedAt = DateTime.UtcNow;

        await _bookRepository.UpdateAsync(book);
    }
}
