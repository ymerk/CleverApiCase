# CleverApiCase

Der er nu et simpelt api med 4 endpoints:

Kernen
- 4 endpoints (minimal API): Create · Verify · Block · Unblock
- Value object ChargeTagId 
- Domæne ChargeTag + ChargeTagStatus bag bag domain
- Repository bag interface IChargeTagRepository. To implementeringer: InMemory til tests og SQLite som er persistent
- Lagdeling Domain, Infrastructure, Api

Kvalitet & kontrakt
- Tests i de tre lag 
- Ensartede fejlsvar med ProblemDetails
- OpenAPI + Scalar UI

Interaktiv API-UI: https://localhost:7000/scalar/v1
OpenAPI-dokument: https://localhost:7000/openapi/v1.json

Create 	| `POST /charge-tags` 				| 201 · 200 dublet 	· 400 
Verify 	| `GET /charge-tags/verify?id=` 	| 200 "{canCharge}" · 400 
Block  	| `POST /charge-tags/{id}/block` 	| 200 				· 404 · 400 |
Unblock	| `POST /charge-tags/{id}/unblock` 	| 200 				· 404 · 400 |

Jeg tænker at der må være assymmetri mellem læse / skrive. Verify kunne ligge i en "altid tændt" web app, mens create og block måske kan lægges i en funktion app.

Verify returnere altid 200 - tænker det er fornuftigt ikke at røbe om en brik. Ondsindede kald kunne ellers få info om brikker.

Id'er valideres et sted i en Parse'er og gemmes i "ChargeTagId"

Block og Unblock ligger på to action-endpoints da jeg vurderede at de var kritiske og ikke bare kunne placeres i PATCH.
Derudover tænkte jeg at den bør logge alle blocks (til eventuel support).

Repository ligger bag et interface 'IChargeTagRepository'. Så kan der laves test med InMemoryChargeTagRepository og fordi det ikke er hostet i Azure bruger jeg et simpelt SQLite database som ligger bag interfacet. 

Til skalering tænker jeg "stateless" + "scale out". Instanser kan ikke have databasen selv da Block er ret vigtig at alle kender til. Alle deler ét datalager.

Caching vil godt kunne lade sig gøre, men med omkostninger. Cacher man på den ene eller anden måde så risikerer man jo at en blokkeret brik vil forblive u-blokkeret. Der er flere løsninger her. 
