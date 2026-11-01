namespace PharmaStock.Application.Common.Exceptions;

/// <summary>
/// The request is well-formed but conflicts with the current state of the data,
/// for example receiving a supply that was already received.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
