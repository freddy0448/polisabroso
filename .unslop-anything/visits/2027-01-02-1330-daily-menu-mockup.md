Dr. Unslopovich's diagnosis
Verdict: The kitchen's one job is a single switch, and on a phone it sat below half a screen of calendar.
Stack: ASP.NET Core Blazor Server, web app (profile: web app with source); static mockups, no code yet
Reviewed: daily menu mockups accepted on 2027-01-02; marking a dish as sold out on a phone, preparing tomorrow's menu
Score: 17/24 Outpatient -> 21/24 Discharged (proposed, estimates from static mockups)
- Task path 2 -> 3
- Truth 4 -> 4
- Native fit ~3 -> ~3
- States 2 -> ~3
- Access ~3 -> ~4
- Specificity 3 -> 4
Performance: Not profiled.

Case: light. Palette, typeface, layout and navigation kept. All changes accepted by the owner and built.

Noticeable
- MenuTelefono: the first dish started about 437 px down -> about 331, with one row to change day instead of the week strip
- MenuTelefono: switching a dish off gave no sign that a service stopped being sellable; the ticket is below the list -> a warning above the list that links to it
- MenuDelDia: the strip ran Monday to Sunday, so on a Sunday tomorrow was out of view -> today in the middle
- No design for a menu just created empty -> short message with the dish picker already open
- Removing a dish on a computer had no undo in the mockup -> same notice as on the phone

Minor
- MenuDelDia: a green tick on every sellable service competed with the one warning -> only the blocked service has color
- MenuDelDia: a lone 24 px "7" beside "Platos sueltos" -> a sentence
- MenuDelDia: on a long menu the ticket scrolled out of view -> it stays in view on wide screens

Worth keeping
- The ticket that says which component is missing, and sold-out dishes that stay in their place

Not checked
- Running app, keyboard, screen reader, 320 px, real phone, performance, fresh-context reviewer
- The date field follows the browser's language, so an English browser shows month first; the full date in words is always next to it

Rewritten
- "Platos sueltos / 7" -> "N platos se pueden vender sueltos"
- "Agregar platos" -> "Agregar" on phones only; the accessible name stays "Agregar platos"
- New: "El menú está vacío", "Elige los platos que se van a vender este día", "No se puede vender X", "Ver"

After building (checked in the running app)
- First switch at 346 px on a 390 px phone; no sideways scroll or contrast failures from 320 to 1920 px
- The notice with "Deshacer" follows the scroll, so it is in view after removing a dish at the end of a long list
- The switch is a button, not a checkbox: quick taps on a slow connection left a checkbox different from what was saved
- SearchField holds the typed text itself, for the same reason as PasswordField
