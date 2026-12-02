namespace API.Application.Exceptions;

public class TopicNotFoundException : Exception
{
    public TopicNotFoundException(string topicId) : base($"Topic with id {topicId} not found.")
    {
    }
}