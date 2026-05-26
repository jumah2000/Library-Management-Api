using LibraryManagementApi.DTOs;
using LibraryManagementApi.Models;

namespace LibraryManagementApi.Repositories;

public interface IBookRepository
{
    Task <IEnumerable<Book>> GetAllBooks();
    
    Task<Book> GetBookById(int id);
    
    Task<Book> CreateBook(CreateBookDto createBookDto);
    
    Task<Book> UpdateBook( Book book);
    
    Task<bool> DeleteBook(int id);
    
    Task <IEnumerable<Book>> SearchBooks(string title);
    
    Task<IEnumerable<Book>> GetBookByCategory(string category);
    
    Task<IEnumerable<Book>> GetOutOfStockBooks();
    
    
}