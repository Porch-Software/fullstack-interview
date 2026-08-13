using System.Threading.Tasks;
using System.Collections.Generic;
using ClientDashboardAPI.Models;

namespace ClientDashboardAPI.Repositories
{
    public interface IClientRepository
    {
        Task<IEnumerable<Models.Client>> GetAllClientsAsync();
        Task<Models.Client> GetClientByIdAsync(int clientId);
        Task<IEnumerable<Models.PhoneNumbers>> GetPhoneNumbersByClientIdAsync(int clientId);
        Task<int> CreateClientAsync(Models.Client client);
        Task UpdateClientAsync(Models.Client client);
        Task ArchiveClientAsync(int clientId);
    }
}