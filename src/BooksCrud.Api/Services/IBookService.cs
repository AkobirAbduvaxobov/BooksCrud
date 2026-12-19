using BooksCrud.Api.Dtos;
using BooksCrud.Api.Models;

namespace BooksCrud.Api.Services;

public interface IBookService
{
    Task<long> PostAsync(BookCreateDto bookCreateDto);
    Task DeleteAsync(long bookId);
    Task PutAsync(long bookId, BookUpdateDto bookUpdateDto);
    Task<BookGetDto> GetByIdAsync(long bookId);
    Task<List<BookGetDto>> GetAllAsync();
}