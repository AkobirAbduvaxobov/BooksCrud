using BooksCrud.Api.Dtos;
using BooksCrud.Api.Models;

namespace BooksCrud.Api.Services;

public interface IBookService
{
    Guid Add(BookCreateDto bookCreateDto);
    List<BookGetDto> GetAll();
    void Update(Guid bookId, BookUpdateDto bookUpdateDto);
    BookGetDto GetById(Guid bookId);
    void Delete(Guid bookId);
}