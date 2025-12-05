using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.DataAccess;

public interface IBookRepository
{
    Task<List<Book>> GetAllBooksAsync();
    Task<Book?> GetBookByIdAsync(int id);
    Task<List<Book>> SearchBooksAsync(string searchText);
    Task<List<Book>> GetBooksByCategoryAsync(int categoryId);
    Task<List<Book>> GetBooksByPublisherAsync(int publisherId);
    Task<List<Book>> GetBooksByReadingStatusAsync(ReadingStatus status);
    Task<List<Book>> GetBooksByRatingAsync(int rating);
    Task AddBookAsync(Book book);
    Task UpdateBookAsync(Book book);
    Task UpdateBooksAsync(IEnumerable<Book> books);
    Task DeleteBookAsync(int bookId);
}
