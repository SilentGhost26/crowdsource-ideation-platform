namespace API.Application.Exceptions;

public class TopicNotActiveException : Exception
{
    public TopicNotActiveException(string topicId) : base($"Topic with id {topicId} is not active.")
    {
    }
}