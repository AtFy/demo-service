using Confluent.Kafka;
using Domain.Factories;
using Infrastructure.Dto.DtoMappers.Interfaces;
using Infrastructure.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Dto.DtoMappers;

public class DtoMapper : IDtoMapper
{
    public async Task<Domain.Models.Chat> ConvertToModel(ConsumeResult<Ignore, string> dto)
    {
        var isParsedChatId = Int64.TryParse(dto.Message.Value, out var chatId);
        if (!isParsedChatId)
        {
            // TODO: Add exception type.
            throw new InfrastructureDtoMappingException(typeof(string), typeof(Domain.Models.Chat));
        }

        return ChatFactory.CreateNew(chatId);
    }

    /// <inheritdoc />
    public async Task<Domain.Models.Chat> ConvertToModel(RedisChatRecordDto dto) =>
        ChatFactory.CreateNew(dto.Id, dto.IsBumped);

    /// <inheritdoc />
    public async Task<RedisChatRecordDto> ConvertToDto(Domain.Models.Chat model) => 
        new(model.Id, model.IsBumped());
}