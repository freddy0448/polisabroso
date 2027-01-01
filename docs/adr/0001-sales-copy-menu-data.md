# Sales copy menu data instead of referencing it

Menu configuration changes constantly, while a past sale must never change. Each sale therefore stores its own copy of
names, prices, composition and tax rate, and keeps the IDs of the original dishes, services and components without
foreign keys into the Menu tables. This duplicates data on purpose: with foreign keys, removing a component from a
service would be blocked by old sales, and Sales would be tied to tables that the Menu module owns.

## Consequences

- Reports can group by the stored IDs, but must expect some to no longer exist in Menu.
- The database can't detect a wrong ID, so Sales validates every line against the current offer before saving.
