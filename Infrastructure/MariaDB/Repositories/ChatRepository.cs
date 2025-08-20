using Application.Interfaces.Infrastructure.MariaDB;
using Infrastructure.MariaDB.Entities;
using Infrastructure.MariaDB.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.MariaDB.Repositories;

public class ChatRepository : IChatRepository
{
    public ChatRepository(NewBumpContext db)
    {
        _db = db;
    }

    private readonly NewBumpContext _db;

    /// <inheritdoc />
    public async Task<Chat?> TryGetChatRecord(long id) =>
        await _db.Chats.SingleOrDefaultAsync(el => el.Id == id.ToString());
}