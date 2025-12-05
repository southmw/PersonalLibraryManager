using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.DataAccess;

public class BookRepository : IBookRepository
{
    private readonly LibraryContext _context;

    public BookRepository(LibraryContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAllBooksAsync()
    {
        return await _context.Books
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _context.Books
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<Book>> SearchBooksAsync(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return await GetAllBooksAsync();

        var lowerSearch = searchText.ToLower();
        return await _context.Books
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Where(b => b.Title.ToLower().Contains(lowerSearch) ||
                       (b.Author != null && b.Author.ToLower().Contains(lowerSearch)) ||
                       (b.ISBN != null && b.ISBN.ToLower().Contains(lowerSearch)))
            .ToListAsync();
    }

    public async Task<List<Book>> GetBooksByCategoryAsync(int categoryId)
    {
        return await _context.Books
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Where(b => b.CategoryId == categoryId)
            .ToListAsync();
    }

    public async Task<List<Book>> GetBooksByPublisherAsync(int publisherId)
    {
        return await _context.Books
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Where(b => b.PublisherId == publisherId)
            .ToListAsync();
    }

    public async Task<List<Book>> GetBooksByReadingStatusAsync(ReadingStatus status)
    {
        return await _context.Books
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Where(b => b.ReadingStatus == status)
            .ToListAsync();
    }

    public async Task<List<Book>> GetBooksByRatingAsync(int rating)
    {
        return await _context.Books
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Where(b => b.Rating == rating)
            .ToListAsync();
    }

    public async Task AddBookAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateBookAsync(Book book)
    {
        // 기존에 추적 중인 엔티티를 찾아서 값을 복사 (엔티티 추적 충돌 방지)
        var existingBook = await _context.Books.FindAsync(book.Id);
        if (existingBook != null)
        {
            // 값 복사
            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.ISBN = book.ISBN;
            existingBook.PublicationDate = book.PublicationDate;
            existingBook.Rating = book.Rating;
            existingBook.Memo = book.Memo;
            existingBook.CoverImagePath = book.CoverImagePath;
            existingBook.ReadingStatus = book.ReadingStatus;
            existingBook.CategoryId = book.CategoryId;
            existingBook.PublisherId = book.PublisherId;
            existingBook.Description = book.Description;
            existingBook.Price = book.Price;
            existingBook.SalePrice = book.SalePrice;
            existingBook.BookUrl = book.BookUrl;
            existingBook.Translator = book.Translator;
            existingBook.Status = book.Status;

            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateBooksAsync(IEnumerable<Book> books)
    {
        _context.Books.UpdateRange(books);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBookAsync(int bookId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book != null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
    }
}
