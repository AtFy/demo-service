using System.Net.Http.Headers;
using Domain.Models;

namespace Domain.Factories;

public static class ChatFactory
{
    public static Chat CreateNew(long id) => new() { Id = id };
    public static Chat CreateNew(long id, bool isBumped)
    {
        var chat = new Chat() { Id = id };
        if (isBumped)
        {
            chat.AsBumped();
        }

        return chat;
    }
}