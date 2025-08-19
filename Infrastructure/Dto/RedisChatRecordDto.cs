namespace Infrastructure.Dto;

public class RedisChatRecordDto
{
    public RedisChatRecordDto(long id,
        string isBumped)
    {
        Id = id;
        IsBumped = isBumped is not ("" or "0");
    }

    public RedisChatRecordDto(long id,
        bool isBumped)
    {
        Id = id;
        IsBumped = isBumped;
    }
    
    public long Id { get; init; }

    public bool IsBumped { get; init; }
}