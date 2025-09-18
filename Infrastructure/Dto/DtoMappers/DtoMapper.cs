using Confluent.Kafka;
using Domain.Factories;
using Domain.Models;
using Infrastructure.Dto.DtoMappers.Interfaces;
using Infrastructure.Exceptions;

namespace Infrastructure.Dto.DtoMappers;

public class DtoMapper : IDtoMapper
{
    public async Task<Chat> ConvertToModel(ConsumeResult<Ignore, string> dto)
    {
        var isParsedChatId = long.TryParse(dto.Message.Value, out var chatId);
        if (!isParsedChatId)
        {
            throw new InfrastructureDtoMappingException(typeof(string), typeof(Chat));
        }

        return ChatFactory.CreateNew(chatId);
    }

    /// <inheritdoc />
    public async Task<Chat> ConvertToModel(RedisChatRecordDto dto)
    {
        return ChatFactory.CreateNew(dto.Id, dto.IsBumped);
    }

    /// <inheritdoc />
    public async Task<Chat> ConvertToModel(MariaDB.Entities.Chat dto)
    {
        var isParsedChatId = long.TryParse(dto.Id, out var parsedChatId);
        if (!isParsedChatId)
        {
            throw new InfrastructureDtoMappingException(typeof(string), typeof(long));
        }

        // TODO: Change this shit.
        return ChatFactory.CreateNew(parsedChatId, dto.State != 2);
    }

    /// <inheritdoc />
    public async Task<RedisChatRecordDto> ConvertToDto(Chat model)
    {
        return new RedisChatRecordDto(model.Id, model.IsBumped());
    }
}