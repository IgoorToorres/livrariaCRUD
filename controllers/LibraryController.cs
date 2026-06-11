
using livrariaCRUD.Communication.Requests;
using livrariaCRUD.Communication.Responses;
using livrariaCRUD.Models;
using livrariaCRUD.Presenters;
using livrariaCRUD.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace livrariaCRUD.Controllers;

public class LibraryController(BookRepository bookRepository) : BaseController
{

    private readonly BookRepository _bookRepository = bookRepository;

    //GET TODOS OS LIVROS
    [HttpGet]
    [ProducesResponseType(typeof(List<ResponseBookJson>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var books = _bookRepository.GetAll();

        var response = BookPresenter.ToResponse(books);

        return Ok(response);
    }

    //GET BY ID
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseBookJson), StatusCodes.Status200OK)]
    public IActionResult GetById([FromRoute] Guid id)
    {
        var book = _bookRepository.GetById(id);
        var response = BookPresenter.ToResponse(book);
        return Ok(response);
    }

    //POST LIVRO
    [HttpPost]
    [ProducesResponseType(typeof(ResponseBookJson), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] RequestCreateBookjson request)
    {
        try
        {
            var book = new Book(
                request.Title,
                request.Author,
                request.Genre,
                request.Price,
                request.Stock
            );
            
            var createdBook = _bookRepository.Create(book);

            var response = BookPresenter.ToResponse(createdBook);

            return Created(string.Empty, response);
        }
        catch(ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    //DELETE BOOK
    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete([FromRoute] Guid id)
    {
        try
        {
            _bookRepository.Delete(id);
            return NoContent();
        }catch(ArgumentException exception)
        {
            return NotFound(exception.Message);
        }
    }

    //UPDATE BOOK
    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseBookJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update([FromRoute] Guid id, [FromBody] RequestCreateBookjson request)
    {
        try
        {
            var updatedBook = _bookRepository.Update(
                id,
                request.Title,
                request.Author,
                request.Genre,
                request.Price,
                request.Stock
            );
            
            var response = BookPresenter.ToResponse(updatedBook);
            return Ok(response);

        }
        catch(ArgumentException exception)
        {
            if(exception.Message == "Livro nao cadastrado")
            {
                return NotFound(exception.Message);
            }
            return BadRequest(exception.Message);
        }
    }
}