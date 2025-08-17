using System;
using System.Collections.Generic;

namespace Infrastructure;

public partial class Template
{
    public int Id { get; set; }

    public string Body { get; set; } = null!;

    public virtual ICollection<RunningTemplate> RunningTemplates { get; set; } = new List<RunningTemplate>();
}
