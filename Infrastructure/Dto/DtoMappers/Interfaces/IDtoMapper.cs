using Confluent.Kafka;
using Infrastructure.MariaDB.Entities;

namespace Infrastructure.Dto.DtoMappers.Interfaces;

public interface IDtoMapper
{
    // TODO: Generic realization probably.
    public Task<Domain.Models.Chat> ConvertToModel(ConsumeResult<Ignore, string> dto);

    public Task<Domain.Models.Chat> ConvertToModel(RedisChatRecordDto dto);
    
    public Task<Domain.Models.Chat> ConvertToModel(Chat dto);

    public Task<RedisChatRecordDto> ConvertToDto(Domain.Models.Chat model);
}