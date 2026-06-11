using livrariaCRUD.Communication.Responses;
using livrariaCRUD.Models;

namespace livrariaCRUD.Presenters;

public static class BookPresenter
{
    public static ResponseBookJson ToResponse(Book book)
    {
        return new ResponseBookJson
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre.ToString(),
            Price = book.Price,
            Stock = book.Stock,
        };
    }

    public static List<ResponseBookJson> ToResponse(List<Book> books)
    {
        return books.Select(ToResponse).ToList();
    }
}