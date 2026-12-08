# SQE Log

## 2026-11-20 · Requirements engineering · Requirements Checklist

- Method: Requirements Checklist (deck 02, p. 10), Dimensions of Software Quality (deck 01, p. 2)
- Object: raw requirements from the exercise
- Participants: Samuel Erdö, Servet-can Simsek
- Findings: unclear 10 · not quantitatively described 4 · not prioritized 1 · technical or architectural risk 3 · quality dimensions 1 · cost drivers 0 · no business case 0 · too many 0
- Outcome: 6 team decisions, 13 questions for the PO, see [open-questions.md](open-questions.md)

## 2026-11-29 · Requirements engineering · Clarification with the product owner

- Method: Requirements Checklist (deck 02, p. 10): "Ask for clarification. Suggest and present."
- Object: Q-01 to Q-13 in [open-questions.md](open-questions.md)
- Participants: Samuel Erdö, Servet-can Simsek, product owner
- Findings: confirmed 11 · changed 1 (Q-01) · partly answered 1 (Q-10) · follow-up team decisions 3 (Q-20 to Q-22)
- Outcome: 37 requirements in [requirements.md](requirements.md), 6 of them architecture-relevant; 4 remaining assumptions to be confirmed with the list.

## 2026-12-02 · Requirements engineering · Requirements review

- Method: review against the characteristics of good requirements, ISO 29148 (deck 02, p. 6), and the Requirements Review Checklist (deck 02, p. 10)
- Object: REQ-01 to REQ-37 in [requirements.md](requirements.md)
- Participants: Servet-can Simsek (reviewer), Samuel Erdö (author)
- Findings: 7 · complete 2 (REQ-11, REQ-30) · unambiguous 1 (REQ-09/REQ-25) · traceable and unambiguous 1, to the PO (REQ-17) · set consistency, same term 2 (REQ-11/REQ-34, REQ-22) · singular 1, rejected (REQ-04, 08, 10, 22, 32, 36: one rule each, no split) · no findings for consistent, feasible, implementation free, necessary, verifiable, affordable, bounded
- Outcome: 6 accepted, 1 rejected; REQ-09, 11, 17, 22, 25, 30, 34 reworded; still 37 requirements, 6 architecture-relevant; 6 requirements with assumptions (REQ-09, 17, 25, 27, 28, 29); new PO question Q-23 in [open-questions.md](open-questions.md)

## 2026-12-02 · Requirements engineering · Validation with the product owner

- Method: validation of the documented requirements against user needs (deck 02, p. 2)
- Object: REQ-01 to REQ-37, open question Q-23
- Participants: Samuel Erdö, Servet-can Simsek, product owner
- Findings: all requirements and the 6 remaining assumptions confirmed; Q-23 answered as proposed (per account)
- Outcome: final list of 37 requirements, no open assumptions

## 2026-12-02 · Requirements engineering · Difficulties and learnings

- Difficulties: The raw requirements left 19 points open. The product owner changed our proposal for identifying customers (Q-01), which needed three follow-up decisions. One pull request (#1) was merged before its last commit was pushed, so its title names requirements it does not contain; #2 completed it.
- Learnings: Sending a proposal with every question let the product owner answer most of them with "ok". Writing singular requirements turned 9 functions into 37 requirements, and the review still found the same thing named in different ways.

## 2026-12-08 · Architecture · Initial architecture quality assurance

- Method: functional check, every requirement assigned to a module (deck 02, p. 16)
- Object: REQ-01 to REQ-37 against DES-01 to DES-05 in [architecture.md](architecture.md)
- Participants: Servet-can Simsek, Samuel Erdö
- Findings: all 37 requirements assigned to at least one module, none missing
- Outcome: no change

## 2026-12-08 · Architecture · Active Design Review

- Method: Active Design Review (deck 02, p. 20); questionnaire with 6 tasks, one per critical issue: K1 check order and error code for several violations, K2 account ID assignment, K3 customer assignment by name, K4 no write on rejection, K5 data types and amount errors, K6 CLI and business logic testable separately; the reviewer worked from the documentation only
- Object: [architecture.md](architecture.md) and its diagrams
- Participants: Servet-can Simsek (designer), Samuel Erdö (reviewer)
- Findings: 9 · 7 from the review, 2 more from the designer's preparation (case-insensitive comparison, message texts)
  - Task 1 (K1): 1 of 6 calls answered as designed; the check order was not understood
  - Task 2 (K2): correct; repository calls and `Account` constructor guessed; ID range beyond 99999999 not covered
  - Task 3 (K3): correct; customer report for an empty name guessed
  - Task 4 (K4): correct; `Account` constructor and value comparison guessed
  - Task 5 (K5): correct; amount format details guessed
  - Task 6 (K6): not answerable; argument handling of the CLI missing
- Outcome: [architecture.md](architecture.md) changed: account open checked before the amount, check order marked in the table and in the withdraw diagram; CLI trims arguments and shows the usage for unknown commands, syntax follows in the design; DES-04 calls per operation; `EmptyCustomerName` for the customer report; exact format of amounts and account IDs; `Account` as positional record, `ErrorCode` as enum; ordinal case-insensitive name comparison; DES-03 writes the message texts. New PO question Q-24 in [open-questions.md](open-questions.md)

## 2026-12-08 · Architecture · Difficulties and learnings

- Difficulties: With the command syntax left to the design, the interface between CLI and business logic was underspecified, and one sentence on the check order did not settle which error applies when several rules fail.
- Learnings: The check order and the CLI interface were clear only to the designer until the reviewer had to use them.

## 2026-12-08 · Test planning · Test plan

- Method: test planning activities (deck 03, p. 8–10): test levels, test case design techniques, entry and exit criteria
- Object: REQ-01 to REQ-37, AC-01.1 to AC-09.3, DES-01 to DES-05
- Participants: Samuel Erdö
- Findings: the architecture's testability table fixed what each level tests and which doubles it uses; the product owner agreed to a short plan without product risk analysis
- Outcome: [test-plan.md](test-plan.md): three test levels, one technique per subject, 40 end-to-end tests, exit criterion 100 % line coverage by unit tests

## 2026-12-08 · Test planning · Difficulties and learnings

- Difficulties: Deciding what counts as one end-to-end test for the KPI, and which test level checks that a rejection writes nothing.
- Learnings: Observation and control points defined in the architecture made the test levels almost a direct translation.
