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
