using Domain.Models;

namespace Domain.Factories;

public static class ChatFactory
{
    public static Chat CreateNew(long id)
    {
        return new Chat { Id = id };
    }

    public static Chat CreateNew(long id, bool isBumped)
    {
        var chat = new Chat { Id = id };
        if (isBumped)
        {
            chat.AsBumped();
        }

        return chat;
    }
}