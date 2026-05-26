using LibraryManagementApi.DTOs;
using LibraryManagementApi.Models;
using LibraryManagementApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApi.Controllers;
[ApiController]
[Route("api/[controller]")]
public class BookController: ControllerBase
{
    private readonly IBookRepository _bookRepository;
    public  BookController(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    [HttpGet("GetAllBook")]
    public async Task<IActionResult> GetAllBook()
    {
        var books = await _bookRepository.GetAllBooks();
        return Ok (books);
    }

    [HttpGet("GetBookById/{id}")]
    public async Task<IActionResult> GetBookById(int id)
    {
        var book = await _bookRepository.GetBookById(id);
        return Ok(book);
    }

    [HttpPost("CreateBook")]
    public async Task<IActionResult> CreateBook(CreateBookDto createBookDto)
    {
        var book = await _bookRepository.CreateBook(createBookDto);
        return Ok(book);
    }

    [HttpPut("UpdateBook")]
    public async Task<IActionResult> UpdateBook( Book book)
    {
     var updatedBook = await _bookRepository.UpdateBook(book);
        return Ok(updatedBook);
    }

    [HttpDelete("DeleteBook/{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var deletedBook = await _bookRepository.DeleteBook(id);
        return Ok(deletedBook);
    }

    [HttpGet("SearchBook/{title}")]
    public async Task<IActionResult> SearchBook(string title)
    {
        var book = await _bookRepository.SearchBooks(title);
        return Ok(book);
    }

    [HttpGet("GetBookByCategory/{category}")]
    public async Task<IActionResult> GetBookByCategory(string category)
    {
        var books = await _bookRepository.GetBookByCategory(category);
        return Ok(books);
    }

    [HttpGet("GetOutOfStockBooks")]
    public async Task<IActionResult> GetOutOfStockBooks()
    {
        var books = await _bookRepository.GetOutOfStockBooks();
        return Ok(books);
    }
    
    
    
    
    
    
}