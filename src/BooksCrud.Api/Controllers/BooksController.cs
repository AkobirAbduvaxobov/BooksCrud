using BooksCrud.Api.Dtos;
using BooksCrud.Api.Models;
using BooksCrud.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BooksCrud.Api.Controllers;

[Route("api/books")]
[ApiController]
public class BooksController : ControllerBase
{
    private IBookService BookService;
    public BooksController()
    {
        BookService = new BookService();
    }


    [HttpPost]
    public Guid Add(BookCreateDto book)
    {
        return BookService.Add(book);
    }

    [HttpGet]
    public List<BookGetDto> GetAll()
    {
        return BookService.GetAll();
    }
}
