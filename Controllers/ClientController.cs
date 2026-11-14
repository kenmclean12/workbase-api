using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using newproj.DTO.Client;
using newproj.Services.Clients;

namespace newproj.Controllers;

[ApiController]
[Authorize]
[Route("client")]
public class ClientController(IClientService clientService) : ControllerBase
{
    private readonly IClientService _clientService = clientService;

    [HttpGet]
    public async Task<IActionResult> FindAll()
    {
        return Ok(await _clientService.FindAll());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> FindOne(int id)
    {
        ClientResponseDTO? client = await _clientService.FindOne(id);
        if (client is null) return NotFound($"No client was found with the provided id: {id}");
        return Ok(client);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOrManager")]
    public async Task<IActionResult> Create(ClientCreateDTO dto)
    {
        ClientMutateResult result = await _clientService.Create(dto);
        return result switch
        {
            ClientMutateResult.NameConflict => Conflict("A client already exists with the name provided"),
            ClientMutateResult.EmailConflict => Conflict("A client already exists with the provided email"),
            ClientMutateResult.PhoneConflict => Conflict("A client already exists with the phone number provided"),
            ClientMutateResult.Success => NoContent(),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpPatch("{id:int}")]
    [Authorize(Policy = "AdminOrManager")]
    public async Task<IActionResult> Update(ClientUpdateDTO dto, int id)
    {
        ClientMutateResult client = await _clientService.Update(dto, id);
        return client switch { 
            ClientMutateResult.NotFound => NotFound($"No client was found with the provided id: {id}"),
            ClientMutateResult.NameConflict => Conflict("A client already exists with the name provided"),
            ClientMutateResult.EmailConflict => Conflict("A client already exists with the provided email"),
            ClientMutateResult.PhoneConflict => Conflict("A client already exists with the phone number provided"),
            ClientMutateResult.Success => NoContent(),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOrManager")]
    public async Task<IActionResult> Delete(int id)
    {
        if (int.TryParse(HttpContext.User.FindFirstValue("client_id"), out int clientId) && id == clientId)
        {
            return Forbid();
        }

        bool deleted = await _clientService.Delete(id);
        if (!deleted) return NotFound($"No client was found with the provided id: {id}");

        return NoContent();
    }
}
