using BooksCrud.Api.Dtos;
using BooksCrud.Api.Models;
using BooksCrud.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BooksCrud.Api.Controllers;

[Route("api/books")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpPost]
    public async Task<long> Add(BookCreateDto book)
    {
        return await _bookService.PostAsync(book);
    }

    [HttpGet]
    public async Task<List<BookGetDto>> GetAll()
    {
        return await _bookService.GetAllAsync();
    }

    [HttpGet("{bookId:long}")]
    public async Task<BookGetDto> GetById(long bookId)
    {
        return await _bookService.GetByIdAsync(bookId);
    }

    [HttpDelete]
    public async Task Delete(long bookId)
    {
        await _bookService.DeleteAsync(bookId);
    }

    [HttpPut]
    public async Task Update(long bookId, BookUpdateDto bookUpdateDto)
    {
        await _bookService.PutAsync(bookId, bookUpdateDto);
    }


}
