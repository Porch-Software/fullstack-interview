using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClientDashboardAPI.DTOs;
using ClientDashboardAPI.Models;
using ClientDashboardAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ClientDashboardAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientRepository _clientRepository;

        public ClientController(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClients()
        {
            var clients = await _clientRepository.GetAllClientsAsync();
            var dtos = clients.Select(MapToDto).ToList();
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClient(int id)
        {
            var client = await _clientRepository.GetClientByIdAsync(id);
            if (client == null)
            {
                return NotFound();
            }
            return Ok(MapToDto(client));
        }

        [HttpPost]
        public async Task<IActionResult> CreateClient([FromBody] ClientDto dto)
        {
            if (dto == null) return BadRequest();

            var client = MapFromDto(dto);
            var newId = await _clientRepository.CreateClientAsync(client);

            return CreatedAtAction(nameof(GetClient), new { id = newId }, new { id = newId });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(int id, [FromBody] ClientDto dto)
        {
            if (dto == null) return BadRequest();

            var client = MapFromDto(dto);
            client.Id = id;

            var updated = await _clientRepository.UpdateClientAsync(client);
            if (!updated) return NotFound();

            return NoContent();
        }

        [HttpPatch("{id}/archive")]
        public async Task<IActionResult> ArchiveClient(int id)
        {
            var archived = await _clientRepository.ArchiveClientAsync(id);
            if (!archived) return NotFound();

            return NoContent();
        }

        private ClientDto MapToDto(Client client)
        {
            return new ClientDto
            {
                Id = client.Id,
                FirstName = client.FirstName,
                LastName = client.LastName,
                Email = client.Email,
                IsArchived = client.IsArchived,
                PhoneNumbers = client.PhoneNumbers.Select(p => new PhoneNumberDto
                {
                    Id = p.Id,
                    Number = p.Number
                }).ToList()
            };
        }

        private Client MapFromDto(ClientDto dto)
        {
            return new Client
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumbers = dto.PhoneNumbers.Select(p => new PhoneNumber
                {
                    Id = p.Id,
                    Number = p.Number
                }).ToList()
            };
        }
    }
}
