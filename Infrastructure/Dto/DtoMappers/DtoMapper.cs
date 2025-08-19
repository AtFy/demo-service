using Confluent.Kafka;
using Infrastructure.Dto.DtoMappers.Interfaces;
using Infrastructure.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Dto.DtoMappers;

public class DtoMapper : IDtoMapper
{
    public async Task<Domain.Models.Chat> ConvertToModel(string request)
    {
        var isParsedChatId = Int64.TryParse(request, out var chatId);
        if (!isParsedChatId)
        {
            // TODO: Add exception type.
            throw new InfrastructureDtoMappingException(typeof(string), typeof(Domain.Models.Chat));
        }

        return new Domain.Models.Chat { Id = chatId };
    }
}