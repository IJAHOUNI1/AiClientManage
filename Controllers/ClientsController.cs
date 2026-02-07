using AiClientManager.Models;
using AiClientManager.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;

namespace AiClientManager.Controllers
{
    [ApiController]
    [Route("api/clients")]
    public class ClientsController : ControllerBase
    {
        private readonly ClientService _clientService;
        private readonly GeminiAnalysisService _ai;

        public ClientsController(ClientService clientService, GeminiAnalysisService ai)
        {
            _clientService = clientService;
            _ai = ai;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_clientService.Get());

        [HttpGet("search")]
        public IActionResult Search(string? name = null, string? company = null, string? keyword = null, string? priority = null)
        {
            var clients = _clientService.Get();
            if (!string.IsNullOrWhiteSpace(name))
                clients = clients.Where(c => c.Name.Contains(name, System.StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.IsNullOrWhiteSpace(company))
                clients = clients.Where(c => c.Company.Contains(company, System.StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.IsNullOrWhiteSpace(keyword))
                clients = clients.Where(c => c.Keywords.Any(k => k.Contains(keyword, System.StringComparison.OrdinalIgnoreCase))).ToList();
            if (!string.IsNullOrWhiteSpace(priority))
                clients = clients.Where(c => c.Priority.Equals(priority, System.StringComparison.OrdinalIgnoreCase)).ToList();

            return Ok(clients);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Client client)
        {
            var result = await _ai.AnalyzeAsync(client.Notes);
            client.Priority = result.priority;
            client.Summary = result.summary;
            client.Keywords = result.keywords;

            return Ok(_clientService.Create(client));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Client client)
        {
            var result = await _ai.AnalyzeAsync(client.Notes);
            client.Priority = result.priority;
            client.Summary = result.summary;
            client.Keywords = result.keywords;

            var updatedClient = _clientService.Update(id, client);
            if (updatedClient == null) return NotFound();
            return Ok(updatedClient);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var success = _clientService.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
