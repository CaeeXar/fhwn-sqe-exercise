namespace BankSystem.Model;

public enum ErrorCode
{
    EmptyCustomerName,
    InvalidAccountId,
    AccountNotFound,
    InvalidAmount,
    NegativeAmount,
    AccountClosed,
    BalanceNotZero,
}
