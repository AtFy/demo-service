namespace Infrastructure.Dto.DtoMappers.Interfaces;

public interface IDtoMapper
{
    // TODO: Generic realization probably.
    public Task<Domain.Models.Chat> ConvertToModel(string request);
}