# ParcelTrack (starter)

CWEB2302 Web Development II, Common Coursework (Individual).

## Run it
1. Open `ParcelTrack.csproj` in Visual Studio.
2. Package Manager Console: `Update-Database`.
3. F5 (the **http** profile, http://localhost:5420), then open `/parcels`. Five parcels show.

## Demo accounts (made when the app starts)
| Email | Password | Role |
|---|---|---|
| admin@parceltrack.test | Pass123! | Admin |
| staff@parceltrack.test | Pass123! | Staff |

## What the starter already does
- Parcels and Branches tables (a foreign key), seeded, one migration
- Pages: `/parcels`, `/parcels/{id}`, add, edit, delete, `/branches/{id}`
- Identity with Admin and Staff roles: Staff add and edit, only the Admin deletes
- A JSON API at `/api/parcels` (GET, POST, PUT, DELETE) with a DTO. **Not locked yet.**

## My work

- Part A (tokens): I added a login at POST /api/auth/login that gives back a token. Adding or changing a parcel needs a token from an Admin or Staff account, and deleting needs an Admin token. Reading parcels (the two GETs) is still open to everyone.
- Part B (middleware): My own middleware gives every request an id and puts it on the reply as an X-Request-Id header. It also prints one line in the console for each request.
- Part C (action filter): The [RequireClient] filter is on POST, PUT and DELETE. If a request has no X-Client header, it gets a 400 and nothing is changed.
- Part D (delivery fee): DeliveryFeeCalculator works out the fee in one place, and both controllers get it through their constructors. The fee shows on /parcels/{id} and as deliveryFee in the API. I used Singleton, because the calculator stores no data and doesn't use the database, so everyone can safely share one copy.
- Part E (validation): The [TrackingCode] rule checks that a code is PT- followed by 6 digits. It is on both Parcel (the forms) and ParcelInput (the API).
- Part F (.http file): ParcelTrack.http has the 10 requests in order, each with its expected code. I paste the tokens into @staff_token and @admin_token.
- Part G (runs on the marker's PC): The project builds on net8.0 and I added no new migration.

What doesn't work: Nothing that I know of.