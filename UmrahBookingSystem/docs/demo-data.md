# Demo data (UBS-124)

The development database is rebuilt from an empty database and the demo data is
entered by hand through the admin pages. There are no demo seeds (decision of 3 Dec 2026):
a client's database must never start with data to delete.

## Rebuild
1. Stop the app.
2. SSMS: delete `UmrahBookingSystem_Dev` (close existing connections).
3. Delete `UmrahBookingSystem.Web/wwwroot/uploads` (recreated on the first upload).
4. Start the app: `Migrate()` applies all migrations, then the seeders run.
5. Log in with the admin from User Secrets (`Seed:Admin`) and enter the data below.

## What the app seeds (checked 11 Dec 2026, develop at ff1f134)
| Migrations | Countries | Cities | Locations | Users | Accounts | Roles | UserRoles |
|---|---|---|---|---|---|---|---|
| 10 | 4 | 8 | 1 | 2 (system + admin) | 1 | 2 | 1 |

## Demo data entered by hand
- **Services (6):** Flight Ticket, Visa, Transport in Saudi Arabia, Meals, Guide, Zemzem
- **Hotels (3):** Nawazi Towers (Makkah, 3★), Anjum (Makkah, 5★), Jawharat Al Rasheed (Medina, 3★), each with images
- **Activities (3):** Mount Uhud (Medina), Quba Mosque (Medina), Jabal al-Nour (Makkah), each with one image

| Package | Departure | Return (Saudi time) | Stays | Capacity | Double / Triple / Quad | Infant | Services | Activities |
|---|---|---|---|---|---|---|---|---|
| Umreja e Shkurtit | 10-02-2027 17:45, Tirana | 20-02-2027 02:45 | Medina 4 → Makkah 6 | 35 | 1,650 / 1,450 / 1,350 | 450 | all 6 | all 3 |
| Umreja e Marsit | 25-02-2027 09:00, Prishtina | 11-03-2027 21:00 | Makkah 9 → Medina 5 | 45 | 1,550 / 1,390 / 1,290 | 450 | all 6 | all 3 |
| Umreja e Prillit | 08-04-2027 17:45, Tirana | 16-04-2027 02:45 | Medina 3 → Makkah 5 | 30 | 1,250 / 1,120 / 1,050 | 400 | all except Guide | none |

Each package has a flyer image that shows the same dates, stays and prices.
When a price or date changes, the flyer must be replaced too.

## Verification (11 Dec 2026)
| Services | Hotels | Activities | Packages | PackageHotels | PackageRooms | PackageServices | PackageActivities |
|---|---|---|---|---|---|---|---|
| 6 | 3 | 3 | 3 | 6 | 9 | 17 | 6 |

Check-in and check-out dates on every details page match the stays above.