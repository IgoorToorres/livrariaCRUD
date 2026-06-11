using livrariaCRUD.Models.Enums;

namespace livrariaCRUD.Models;

public class Book
{
    public Guid Id {get; private set;} 
    public string Title {get; private set;} = string.Empty;
    public string Author {get; private set;} = string.Empty;
    public Genre Genre {get; private set;} 
    public decimal Price {get; private set;}
    public int Stock {get; private set;} 


    public Book(
        string title,
        string author,
        Genre genre,
        decimal price,
        int stock,
        Guid? id = null
    )
    {
        Id = id ?? Guid.NewGuid();
        SetData(title, author, genre, price, stock);
    }

    public void Update(
        string title,
        string author,
        Genre genre,
        decimal price,
        int stock
    )
    {
        SetData(title, author, genre, price, stock);
    }

    public void SetData(
        string title,
        string author,
        Genre genre,
        decimal price,
        int stock
    )
    {
        //validacoes do title 
        title = title.Trim();

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Titlu Obrigatorio!");

        if(title.Length < 2 || title.Length > 120)
            throw new ArgumentException("Deve ter entre 2 e 120 caracteres.");

        //validacoes do author
        author = author.Trim();

        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("autor Obrigatorio!");
        
        if(author.Length < 2 || author.Length > 120)
            throw new ArgumentException("Deve ter entre 2 e 120 caracteres.");

        //validaceos genre
        if(!Enum.IsDefined(typeof(Genre), genre))
            throw new ArgumentException("Genero invalido");

        //validacao price
        if(price < 0)
          throw new ArgumentException("Valor deve ser maior ou igual a 0");  
        
        //validacao stock
        if(stock < 0)
            throw new ArgumentException("deve ter quantidade maior ou igual a 0");
        
        
        Title = title;
        Author = author;
        Genre = genre;
        Price = price;
        Stock = stock;
    }
}