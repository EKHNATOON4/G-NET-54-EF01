namespace EFCore01.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int Isbn { get; set; }
    public double Price { get; set; }
    public int NumberOfPages { get; set; }
    public int PublishedYear { get; set; }
    public bool IsInStock { get; set; }
}