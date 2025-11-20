namespace PV.Domain.Exceptions;

public class InsufficientBalanceException : DomainException
{
    public InsufficientBalanceException() 
        : base("Saldo insuficiente para realizar a operação") { }
    
    public InsufficientBalanceException(string message) : base(message) { }
}