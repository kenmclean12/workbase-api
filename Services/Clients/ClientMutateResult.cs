namespace newproj.Services.Clients;

public enum ClientMutateResult
{
    NotFound,
    NameConflict,
    EmailConflict,
    PhoneConflict,
    Success
}