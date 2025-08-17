using System;
using System.Collections.Generic;

namespace Infrastructure;

public partial class Chat
{
    public string Id { get; set; } = null!;

    public DateTime NextActionTime { get; set; }

    public Guid NextActionId { get; set; }

    public int State { get; set; }

    public virtual ICollection<RunningTemplate> RunningTemplates { get; set; } = new List<RunningTemplate>();

    public virtual State StateNavigation { get; set; } = null!;
}
