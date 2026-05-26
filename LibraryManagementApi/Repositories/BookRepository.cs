using LibraryManagementApi.Data;
using LibraryManagementApi.DTOs;
using LibraryManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApi.Repositories;

public class BookRepository : IBookRepository
{
    private readonly ApplicationDbContext _dbContext;
    
    public BookRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<IEnumerable<Book>> GetAllBooks()
    {
        var book = await _dbContext.Books.ToListAsync();
        return book;
    }

    public async Task<Book> GetBookById(int id)
    {
        var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book == null)
        {
            throw new Exception("Book not found");
        }
        return book;
    }

    public async Task<Book> CreateBook(CreateBookDto createBookDto)
    {
        // validation
        if (createBookDto.Quantity < 0)
        {
            throw new Exception("Quantity cannot be negative");
        }

        if (createBookDto.Price <= 0)
        {
            throw new Exception("Price must be greater than zero");
        }
        var bookExists = await _dbContext.Books.AnyAsync(b => b.Title == createBookDto.Title);
        if (bookExists)
        {
            throw new Exception($"Book with title {createBookDto.Title} already exists ");
        }

        var book = new Book()
        {
            Id = Random.Shared.Next(100, 999),
            Title = createBookDto.Title,
            Author = createBookDto.Author,
            Category = createBookDto.Category,
            Price = createBookDto.Price,
            Quantity = createBookDto.Quantity,
            CreatedAt = DateTime.UtcNow
        };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.SaveChangesAsync();
        return book;
    }

    public async Task<Book> UpdateBook( Book book)
    {
        var bookExist = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == book.Id);
        if (bookExist == null)
        {
            throw new Exception("Book not found");
        }
        if(book.Quantity < 0)
        {
            throw new Exception("Quantity cannot be negative");
        }

        if (book.Price <= 0)
        {
            throw new Exception("Price must be greater than zero");
        }
        bookExist.Title = book.Title;
        bookExist.Author = book.Author;
        bookExist.Category = book.Category;
        bookExist.Price = book.Price;
        bookExist.Quantity = book.Quantity;
        _dbContext.Books.Update(bookExist);
        await _dbContext.SaveChangesAsync();
        return bookExist;
    }

    public async Task<bool> DeleteBook(int id)
    {
        var book=await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book == null)
        {
            throw new Exception("Book not found");
        }
        _dbContext.Books.Remove(book);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Book>> SearchBooks(string title)
    {
        var book = await _dbContext.Books.Where(b => b.Title.ToLower().Contains(title.ToLower())).ToListAsync();
        return book;
    }

    public async Task<IEnumerable<Book>> GetBookByCategory(string category)
    {
        var books = await _dbContext.Books.Where(b => b.Category.ToLower() == category.ToLower()).ToListAsync();
        return books;
        
    }

    public async Task<IEnumerable<Book>> GetOutOfStockBooks()
    {
        var books  = await _dbContext.Books.Where(b => b.Quantity == 0).ToListAsync();
        return books;
    }
}