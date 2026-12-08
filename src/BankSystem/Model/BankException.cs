namespace BankSystem.Model;

public class BankException(ErrorCode code, string message) : Exception(message)
{
    public ErrorCode Code { get; } = code;
}
