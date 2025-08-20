using Confluent.Kafka;
using Domain.Factories;
using Domain.Models;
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
            throw new InfrastructureDtoMappingException(typeof(string), typeof(Domain.Models.Chat));
        }

        return ChatFactory.CreateNew(chatId);
    }

    /// <inheritdoc />
    public async Task<Domain.Models.Chat> ConvertToModel(RedisChatRecordDto dto) =>
        ChatFactory.CreateNew(dto.Id, dto.IsBumped);

    /// <inheritdoc />
    public async Task<Chat> ConvertToModel(MariaDB.Entities.Chat dto)
    {
        var isParsedChatId = Int64.TryParse(dto.Id, out var parsedChatId);
        if (!isParsedChatId)
        {
            throw new InfrastructureDtoMappingException(typeof(string), typeof(long));
        }
        
        // TODO: Change this shit.
         return ChatFactory.CreateNew(parsedChatId, dto.State != 2);
    }

    /// <inheritdoc />
    public async Task<RedisChatRecordDto> ConvertToDto(Domain.Models.Chat model) => 
        new(model.Id, model.IsBumped());
}