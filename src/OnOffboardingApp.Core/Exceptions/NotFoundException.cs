namespace OnOffboardingApi.Core.Exceptions;

// when we try to get something that is not there
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string message, Exception inner) : base(message, inner)
    {
    }
}
