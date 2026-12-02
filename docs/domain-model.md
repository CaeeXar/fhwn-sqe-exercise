# Domain Model

The domain diagram of the bank problem space:

![Domain model](https://www.plantuml.com/plantuml/proxy?cache=no&src=https://raw.githubusercontent.com/CaeeXar/fhwn-sqe-exercise/main/docs/diagrams/domain-model.puml)

Source: [diagrams/domain-model.puml](diagrams/domain-model.puml)

## Terms

| Term             | Meaning                                                                                                                   | Requirements                           |
| ---------------- | ------------------------------------------------------------------------------------------------------------------------- | -------------------------------------- |
| bank             | The bank whose customers and accounts the system manages.                                                                 | REQ-24                                 |
| bank employee    | The person who operates the system, without login.                                                                        | Non-requirements (Q-13)                |
| customer         | A person, identified by customer name, who owns one or more accounts.                                                     | REQ-08, REQ-09, REQ-23                 |
| customer name    | The name an account is opened for; trimmed, compared ignoring case and displayed as first entered.                        | REQ-01, REQ-02, REQ-07, REQ-08, REQ-10 |
| special customer | A customer who has been granted an overdraft limit (exercise, Q-03).                                                      | REQ-17                                 |
| account          | An account of one customer that holds a balance.                                                                          | REQ-01, REQ-02, REQ-11                 |
| account ID       | The 8-digit ID the system assigns to an account, starting at 00000001; 00000000 is not valid.                             | REQ-04, REQ-05                         |
| balance          | The amount on an account; set to the initial balance (0.00 if none) on opening, negative only within the overdraft limit. | REQ-01, REQ-02, REQ-12, REQ-14, REQ-16 |
| overdraft limit  | The amount by which the balance of an account may fall below 0.00; 0.00 if none is granted.                               | REQ-11, REQ-16 to REQ-19               |
| status           | Whether an account is open or closed.                                                                                     | REQ-11                                 |
| closed account   | An account closed with balance 0.00; it can still be queried but not changed and is left out of reports.                  | REQ-20 to REQ-22, REQ-26               |
| amount           | A sum of money without currency, with "." as decimal separator and at most two decimal places.                            | REQ-30 to REQ-32                       |
| report           | A list of the open accounts with account ID, customer name and balance, sorted by account ID, with their total balance.   | REQ-26 to REQ-29                       |
| customer report  | The report of all accounts of one customer.                                                                               | REQ-23, REQ-25                         |
| bank report      | The report of all accounts of the bank.                                                                                   | REQ-24                                 |
| total balance    | The sum of all balances listed in a report, negative balances reducing it.                                                | REQ-23, REQ-24, REQ-29                 |
