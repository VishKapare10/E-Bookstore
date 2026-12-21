namespace Bookstore.Api.Common;

public class ResourceNotFoundException : Exception
{
    public ResourceNotFoundException(string message) : base(message) { }
}

public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }
}

public class OrderCancellationException : Exception
{
    public OrderCancellationException(string message) : base(message) { }
}
