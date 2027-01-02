# Business rules: menu and sales

The rules agreed on 2027-01-01 for food services, the daily menu and sales. Terms are defined in the
[glossary](../GLOSSARY.md). Update this document in the same pull request that changes a rule.

| Area            | Status                       |
|-----------------|------------------------------|
| Dishes          | Built                        |
| Food services   | Built                        |
| Daily menu      | Rules built, screens pending |
| Sales           | Pending                      |

Every rule is enforced in the owning module, not only on the screen.

## Dishes

- A dish has a unique name. Upper and lower case count as the same name.
- A dish can be sold loose in **one** unit, by ration or by pound, with one price for that unit.
- A dish without unit and price is sold only inside food services. Having only one of the two is invalid.
- Dishes are deactivated, never deleted.

## Food services

- A food service has a unique name and one fixed price. The chosen dishes never change that price.
- It has at least one component. Component names are unique within the service.
- Each component has a display order, a minimum and a maximum number of selections, and at least one eligible dish.
- The minimum is zero or more, the maximum is one or more, and the minimum never exceeds the maximum.
- A component with a minimum of zero is optional.
- A dish can be eligible in several components and several services.
- A deactivated dish stays in the components that already had it, but can't be assigned to new ones.
- Food services are deactivated, never deleted.
- Possible dish combinations are never stored as variants of the service.

## Prices

- Prices are in Dominican pesos (RD$), before ITBIS.
- A price is greater than zero, has up to two decimals, and can't exceed RD$999,999.99.

## Daily menu

- There is one menu per calendar date, in Dominican time. The day ends at midnight.
- A menu starts empty or as a copy of an earlier one. Copied dishes start as available, and dishes deactivated since
  then are not copied. The copy is independent of the original.
- Menus can be prepared for future dates. Past menus can be consulted but not created or changed.
- Dishes can be added, removed, and switched on or off during the day. Only active dishes can be added.
- A dish deactivated in the catalog can't be sold, even if it is still on the menu and switched on.
- Being eligible for a component does not make a dish available. What can be sold is the intersection of both.
- A food service can't be sold while a required component lacks enough available dishes to reach its minimum.
  Because a dish can be repeated, one available dish is enough to reach any minimum.

## Registering a sale

- A sale is always dated today. There are no back-dated sales.
- A sale has one or more lines: food services with their chosen dishes, or loose dishes.
- Rations are whole numbers. Pounds accept up to two decimals, such as 1.35 lb.
- Loose dishes must also be on today's menu and switched on.
- The number of dishes chosen in each component must respect its minimum and maximum.
- The same dish can be repeated in a component. Each portion counts as one selection.
- Every chosen dish must be eligible for its component, and every component must belong to the service sold.
- Lines with the same service, composition and price are grouped, whatever order the dishes were picked in.
  Different compositions are always separate lines.
- Dishes and services are checked again when the sale is completed.
- If a price changed while the sale was open, the current price applies and the cashier confirms the new total first.
- A sale and its lines, compositions and payments are saved completely or not at all.
- A sale that isn't completed is not saved.

## Totals and payment

- ITBIS (18%) is added on top, calculated once on the subtotal of the sale.
- Line totals and ITBIS are rounded to cents, halves up.
- The legal 10% tip is not charged, and eating in or taking away is not recorded.
- A sale is paid in full with cash, card, transfer, or a mix of them. Payments must add up to the total.
- There is at most one cash payment per sale. It records the amount received and the change.

## Correcting a completed sale

- A sale can be edited or voided only on the day it was made, always with a reason.
- Editing keeps the previous version with who changed it, when and why.
- Unchanged lines keep their dishes and price and are not checked again.
- Added lines, newly chosen dishes and increased quantities must be available now. Lowering a quantity is always allowed.
- New lines use the current price. A line whose dishes change keeps its price.
- If the total changes, the payments are entered again to match it.
- A voided sale stays visible, doesn't count in totals, and can't be edited or restored.

## History

- A sale keeps its own copy of names, prices, quantities, compositions and the ITBIS rate.
- Later changes to dishes, services, menus, prices or rates never alter a past sale.

## Access

- Every page requires a signed-in user. Until roles exist (issues #2 and #7), any user can do everything here.

## Out of scope for now

Recipes and ingredients, stock and portion tracking, costs, surcharges per dish, reports, tables, customers, cash
register, invoices (NCF) and saved drafts.
