using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.DataAccess;

public interface IPublisherRepository
{
    Task<List<Publisher>> GetAllPublishersAsync();
    Task<Publisher?> GetPublisherByIdAsync(int id);
    Task AddPublisherAsync(Publisher publisher);
    Task UpdatePublisherAsync(Publisher publisher);
    Task DeletePublisherAsync(int publisherId);
}
