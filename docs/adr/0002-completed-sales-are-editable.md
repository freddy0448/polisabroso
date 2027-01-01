# Completed sales can be edited the same day, keeping every version

Cashiers need to correct mistakes without voiding and registering a sale again, so a completed sale can be edited until
the end of its day. Each edit requires a reason and stores the previous version as a JSON document with who made it and
when. After that day the sale is locked, so past daily totals never move.

## Considered options

- **Void and register again**, the usual accounting practice, was rejected by the business as too slow at the counter.
- **Edit without history** was rejected because nobody could tell what was changed or by whom.

## Consequences

Electronic invoicing will need to revisit this: an issued fiscal receipt can't be edited, only corrected by a credit note.
