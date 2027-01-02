# Polisabroso

The vocabulary of a cafeteria that sells composed meals and loose food from a menu that changes every day.

## Language

### Menu

**Dish** (plato):
A food preparation, such as white rice or stewed chicken.
_Avoid_: Product, item, food

**Food service** (servicio):
A meal sold at a fixed price and composed by the customer at the moment of sale, such as the meal of the day.
_Avoid_: Service on its own, combo, variant

**Component** (componente):
A part of a food service that is filled by choosing dishes, such as meat, rice or salad.
_Avoid_: Category, group, slot

**Eligible dish**:
A dish that may be chosen for a component. Eligibility is configuration and says nothing about today.
_Avoid_: Allowed dish, option

**Available dish**:
An active dish that is on the daily menu of a date and switched on.
_Avoid_: Active dish, eligible dish

**Active / inactive**:
Whether a dish or food service is still in use by the business at all, regardless of the date.
_Avoid_: Available, deleted

**Daily menu** (menú del día):
The dishes prepared for sale on one calendar date.
_Avoid_: Menu on its own, catalog

**Ration** (ración):
One serving of a dish, sold in whole numbers.
_Avoid_: Portion, unit

### Sales

**Sale** (venta):
A completed and paid transaction.
_Avoid_: Order, bill, invoice

**Composition** (composición):
The dishes chosen for each component of one sold food service.
_Avoid_: Variant, combination

**Loose dish** (plato suelto):
A dish sold by ration or by pound, outside any food service.
_Avoid_: À la carte, extra

**Voided sale** (venta anulada):
A completed sale cancelled with a reason. It remains on record but doesn't count.
_Avoid_: Deleted sale, refunded sale
