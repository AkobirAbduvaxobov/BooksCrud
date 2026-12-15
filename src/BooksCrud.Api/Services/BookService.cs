using BooksCrud.Api.Dtos;
using BooksCrud.Api.Models;
using System.Text.Json;
using System.Xml.Linq;

namespace BooksCrud.Api.Services;

public class BookService : IBookService
{
    private string FilePath;
    private List<Book> Books;

    public BookService()
    {
        CreateFolderAndFile();
        Books = GetFromFile();
    }

    public Guid Add(BookCreateDto bookCreateDto)
    {
        var book = new Book()
        {
            BookId = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Price = bookCreateDto.Price,
            Year = bookCreateDto.Year,
            Title = bookCreateDto.Title,
            Author = bookCreateDto.Author
        };

        Books.Add(book);
        Save();
        return book.BookId;
    }

    public List<BookGetDto> GetAll()
    {
        var dtos = Books.Select(b => new BookGetDto()
        {
            BookId = b.BookId,
            Author = b.Author,
            Price = b.Price,
            Title = b.Title,
            CreatedAt = b.CreatedAt.AddHours(5),
            UpdatedAt = b.UpdatedAt.AddHours(5),
            Year = b.Year
        }).ToList();

        return dtos;
    }


    private void CreateFolderAndFile()
    {
        var dP = Path.Combine(Directory.GetCurrentDirectory(), "Data");
        if(!Directory.Exists(dP))
        {
            Directory.CreateDirectory(dP);
        }

        FilePath = Path.Combine(dP, "Books.json");
        if(!File.Exists(FilePath))
        {
            var stream = File.Create(FilePath);
            stream.Close();
        }
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(Books);
        File.WriteAllText(FilePath, json);
    }

    private List<Book> GetFromFile()
    {
        var json = File.ReadAllText(FilePath);

        if(string.IsNullOrWhiteSpace(json))
        {
            return new List<Book>();
        }

        var books = JsonSerializer.Deserialize<List<Book>>(json);
        return books;
    }

    public void Update(Guid bookId, BookUpdateDto bookUpdateDto)
    {
        throw new NotImplementedException();
    }

    public BookGetDto GetById(Guid bookId)
    {
        throw new NotImplementedException();
    }

    public void Delete(Guid bookId)
    {
        throw new NotImplementedException();
    }
}
