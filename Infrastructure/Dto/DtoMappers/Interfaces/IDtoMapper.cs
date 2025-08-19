using Confluent.Kafka;

namespace Infrastructure.Dto.DtoMappers.Interfaces;

public interface IDtoMapper
{
    // TODO: Generic realization probably.
    public Task<Domain.Models.Chat> ConvertToModel(ConsumeResult<Ignore, string> dto);

    public Task<Domain.Models.Chat> ConvertToModel(RedisChatRecordDto dto);

    public Task<RedisChatRecordDto> ConvertToDto(Domain.Models.Chat model);
}