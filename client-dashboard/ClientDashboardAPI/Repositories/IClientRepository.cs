using System.Collections.Generic;
using System.Threading.Tasks;
using ClientDashboardAPI.Models;

namespace ClientDashboardAPI.Repositories
{
    public interface IClientRepository
    {
        Task<IEnumerable<Client>> GetAllClientsAsync();
        Task<Client> GetClientByIdAsync(int id);
        Task<int> CreateClientAsync(Client client);
        Task<bool> UpdateClientAsync(Client client);
        Task<bool> ArchiveClientAsync(int id);
    }
}
