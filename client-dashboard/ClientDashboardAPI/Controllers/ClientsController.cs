using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using ClientDashboardAPI.Data;
using ClientDashboardAPI.Dtos;
using ClientDashboardAPI.Models;

namespace ClientDashboardAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly ClientRepository _clients;

        public ClientsController(ClientRepository clients)
        {
            _clients = clients;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ClientDto>> GetClient(int id)
        {
            var client = await _clients.GetByIdAsync(id);
            if (client == null)
            {
                return NotFound();
            }

            return Ok(ToDto(client));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetAllClients()
        {
            var clients = await _clients.GetAllAsync(includeArchived: false);
            return Ok(clients.Select(ToDto));
        }

        [HttpPost]
        public async Task<ActionResult<ClientDto>> CreateClient([FromBody] CreateClientRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await _clients.CreateAsync(request);
            return CreatedAtAction(nameof(GetClient), new { id = created.Id }, ToDto(created));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ClientDto>> UpdateClient(int id, [FromBody] UpdateClientRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _clients.UpdateAsync(id, request);
            if (updated == null)
            {
                return NotFound();
            }

            return Ok(ToDto(updated));
        }

        [HttpPost("{id:int}/archive")]
        public async Task<IActionResult> ArchiveClient(int id)
        {
            var archived = await _clients.ArchiveAsync(id);
            if (!archived)
            {
                return NotFound();
            }

            return NoContent();
        }

        private static ClientDto ToDto(Client client)
        {
            return new ClientDto
            {
                Id = client.Id,
                FirstName = client.FirstName,
                LastName = client.LastName,
                Email = client.Email,
                PhoneNumbers = client.PhoneNumbers?
                    .Select(p => p.Number)
                    .ToList() ?? new List<string>(),
                IsArchived = client.IsArchived,
                ArchivedAt = client.ArchivedAt,
                CreatedAt = client.CreatedAt,
                UpdatedAt = client.UpdatedAt
            };
        }
    }
}
