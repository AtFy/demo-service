using Infrastructure.MariaDB.Entities;

namespace Infrastructure;

public class RunningTemplate
{
    public int Id { get; set; }

    public string ChatId { get; set; } = null!;

    public int TemplateId { get; set; }

    public string Body { get; set; } = null!;

    public virtual Chat Chat { get; set; } = null!;

    public virtual Template Template { get; set; } = null!;
}