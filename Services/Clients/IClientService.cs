using newproj.DTO.Client;

namespace newproj.Services.Clients;

public interface IClientService
{
    Task<ICollection<ClientResponseDTO>> FindAll();

    Task<ClientResponseDTO?> FindOne(int id);

    Task<ClientMutateResult> Create(ClientCreateDTO dto);

    Task<ClientMutateResult> Update(ClientUpdateDTO dto, int id);
    
    Task<bool> Delete(int id);
}