using livrariaCRUD.Models;
using livrariaCRUD.Models.Enums;
using Microsoft.VisualBasic;

namespace livrariaCRUD.Repositories;

public class BookRepository
{
    public static readonly List<Book> Books = [];

    public Book GetById(Guid id)
    {
        var book = Books.Find(item => item.Id.Equals(id)) ?? throw new ArgumentException("Livro nao cadastrado");
        return book;
    }

    public List<Book> GetAll()
    {
        return Books;
    }

    public Book Create(Book book)
    {
        //valida se ja tem livro com mesmo nome e memso autor cadastrados
        var alreadyExists = Books.Any(item => item.Title.Equals(book.Title, StringComparison.OrdinalIgnoreCase) && item.Author.Equals(book.Author, StringComparison.OrdinalIgnoreCase));

        if(alreadyExists)
            throw new ArgumentException("Ja existe um livro com esse titulo e author");
        
        Books.Add(book);

        return book;
    }

    public void Delete(Guid id)
    {
        var book = GetById(id);
        Books.Remove(book);
    }

    public Book Update(
        Guid id,
        string title,
        string author,
        Genre genre,
        decimal price,
        int stock
    )
    {
        var book = GetById(id);
        var alreadyExists = Books.Any(item =>
            item.Id != id &&
            item.Title.Equals(title, StringComparison.OrdinalIgnoreCase) &&
            item.Author.Equals(author, StringComparison.OrdinalIgnoreCase)
        );

        if(alreadyExists)
            throw new ArgumentException("ja existe um livro com esse titulo e author");

        book.Update(title, author, genre, price, stock);

        return book;
    }
}
