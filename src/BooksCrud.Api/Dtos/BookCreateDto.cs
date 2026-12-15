namespace BooksCrud.Api.Dtos;

public class BookCreateDto
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public decimal Price { get; set; }
}
