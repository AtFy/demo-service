using System;
using System.Collections.Generic;
using Infrastructure.MariaDB.Entities;

namespace Infrastructure;

public partial class State
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Chat> Chats { get; set; } = new List<Chat>();
}
