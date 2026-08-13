namespace ClientDashboardAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using ClientDashboardAPI.Repositories;
    using System.Threading.Tasks;
    using System.Collections.Generic;
    using ClientDashboardAPI.Models;

    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientRepository _clientRepository;

        public ClientsController(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Client>>> GetAllClients()
        {
            var clients = await _clientRepository.GetAllClientsAsync();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Client>> GetClientById(int id)
        {
            var client = await _clientRepository.GetClientByIdAsync(id);
            if (client == null)
            {
                return NotFound();
            }
            return Ok(client);
        }

        [HttpGet("{id}/phone-numbers")]
        public async Task<ActionResult<IEnumerable<PhoneNumbers>>> GetPhoneNumbersByClientId(int id)
        {
            var phoneNumbers = await _clientRepository.GetPhoneNumbersByClientIdAsync(id);
            return Ok(phoneNumbers);
        }
    }
}