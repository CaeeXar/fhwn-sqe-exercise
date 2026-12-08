namespace BankSystem.Model;

public enum ErrorCode
{
    EmptyCustomerName,
    InvalidAccountId,
    AccountNotFound,
    InvalidAmount,
    NegativeAmount,
    AmountNotPositive,
    AccountClosed,
    BalanceNotZero,
    OverdraftLimitExceeded,
    LimitBelowBalance,
    UnknownCustomer,
}
