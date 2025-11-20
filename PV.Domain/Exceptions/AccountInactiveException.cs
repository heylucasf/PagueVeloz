namespace PV.Domain.Exceptions;

public class AccountInactiveException : DomainException
{
    public AccountInactiveException() 
        : base("A conta não está ativa") { }
    
    public AccountInactiveException(string message) : base(message) { }
}