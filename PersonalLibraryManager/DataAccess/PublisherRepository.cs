using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.DataAccess;

public class PublisherRepository : IPublisherRepository
{
    private readonly LibraryContext _context;

    public PublisherRepository(LibraryContext context)
    {
        _context = context;
    }

    public async Task<List<Publisher>> GetAllPublishersAsync()
    {
        return await _context.Publishers.ToListAsync();
    }

    public async Task<Publisher?> GetPublisherByIdAsync(int id)
    {
        return await _context.Publishers.FindAsync(id);
    }

    public async Task AddPublisherAsync(Publisher publisher)
    {
        _context.Publishers.Add(publisher);
        await _context.SaveChangesAsync();
    }

    public async Task UpdatePublisherAsync(Publisher publisher)
    {
        _context.Publishers.Update(publisher);
        await _context.SaveChangesAsync();
    }

    public async Task DeletePublisherAsync(int publisherId)
    {
        var publisher = await _context.Publishers.FindAsync(publisherId);
        if (publisher != null)
        {
            _context.Publishers.Remove(publisher);
            await _context.SaveChangesAsync();
        }
    }
}
