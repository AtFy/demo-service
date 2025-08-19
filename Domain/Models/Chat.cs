namespace Domain.Models;

public class Chat
{
    public enum State
    {
        InProgress,
        Finished,
        PendingFinish
    }
    
    public long Id { get; init; }
    
    public DateTime? NextActionTime { get; private set; } = null;

    public Guid? NextActionId { get; private set; } = null;

    public State? CurrentState { get; private set; } = null;

    public int? RunningTemplateId { get; private set; } = null;

    public int? TemplateId { get; private set; } = null;

    public bool IsBumped() => CurrentState == State.InProgress;

    public bool IsFullState() => !IsBumped() || (TemplateId is not null 
                                                 && RunningTemplateId is not null 
                                                 && CurrentState is not null 
                                                 && NextActionId is not null 
                                                 && NextActionTime is not null);

    public Task CancelBump()
    {
        NextActionTime = null;
        NextActionId = null;
        
        RunningTemplateId = null;
        TemplateId = null;
        
        CurrentState = State.Finished;
        
        return Task.CompletedTask;
    }

    public Task StartBump(DateTime nextActionTime, 
        Guid nextActionId,
        int runningTemplateId,
        int templateId)
    {
        CurrentState = State.InProgress;

        NextActionId = nextActionId;
        NextActionTime = nextActionTime;
        
        RunningTemplateId = runningTemplateId;
        TemplateId = templateId;

        return Task.CompletedTask;
    }

    public Task SyncState()
    {
        throw new NotImplementedException();
    }

    public Chat AsBumped()
    {
        CurrentState = State.InProgress;

        return this;
    }
}