using Confluent.Kafka;
using Domain.Models;

namespace Infrastructure.Dto.DtoMappers.Interfaces;

public interface IDtoMapper
{
    // TODO: Generic realization probably.
    public Task<Chat> ConvertToModel(ConsumeResult<Ignore, string> dto);

    public Task<Chat> ConvertToModel(RedisChatRecordDto dto);

    public Task<Chat> ConvertToModel(MariaDB.Entities.Chat dto);

    public Task<RedisChatRecordDto> ConvertToDto(Chat model);
}