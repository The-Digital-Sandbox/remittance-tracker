# Decisions log
 
The design decisions behind the remittance tracker, and why each was made. Newest at the bottom.
 
## 1. `decimal` for all money and rates
 
- **Decision:** Fees, amounts, exchange rates and costs all use C#'s `decimal` type.
- **Why:** `double` stores numbers in binary, so values like 0.1 can't be represented exactly and rounding errors creep in (0.1 + 0.2 = 0.30000000000000004). `decimal` is base 10 and exact for money. Literals carry the `m` suffix (`1.27m`) so they are never silently treated as `double`.
## 2. The World Bank's definition of total cost
 
- **Decision:** `total cost = fee + amount sent × (mid-market rate − provider's rate) ÷ mid-market rate`, also reported as a percentage of the amount sent. The fee is charged on top of the amount sent.
- **Why:** It is the standard used by Remittance Prices Worldwide, so this project's figures can be compared directly with theirs. It captures both ways a provider charges: the visible fee and the hidden exchange-rate margin.
## 3. Derived values are calculated, never stored
 
- **Decision:** `AmountReceived`, `FxMarginPercent`, `TotalCost` and `TotalCostPercent` are computed properties on the `Quote` record.
- **Why:** A stored total can drift out of step with the fee and rates it came from. Calculating on read means it is always consistent.
## 4. Round once, at the end, to two decimal places
 
- **Decision:** The unrounded total cost is kept in a private `RawTotalCost` property. Both `TotalCost` and `TotalCostPercent` are calculated from it and rounded only at the point of output.
- **Why:** Calculating a percentage from an already-rounded cost compounds the rounding error. Private members are also left out of the JSON response, so the raw value stays internal.
## 5. Round half away from zero
 
- **Decision:** `Math.Round(value, 2, MidpointRounding.AwayFromZero)`.
- **Why:** .NET's default is banker's rounding, which rounds 2.345 to 2.34 (to the nearest even digit). That suits large accounting totals, but people reading a price expect 2.345 to become 2.35. The choice is written out explicitly so it can't be mistaken for the default.
## 6. Separate corridors for receiving USD and LBP
 
- **Decision:** UK to Lebanon is modelled as two corridors: GBP to USD and GBP to LBP.
- **Why:** Many families in Lebanon receive US dollars rather than Lebanese pounds, and the cost and reliability of each route differ. Combining them would hide the difference that matters most to recipients.
## 7. Minimal APIs
 
- **Decision:** Endpoints are defined with ASP.NET Core minimal APIs (`app.MapGet`) rather than controllers.
- **Why:** The API is small, and minimal APIs keep each route next to the code it calls. Query parameters are bound and validated automatically, so `GET /quotes` without an `amount` returns 400 with no extra code. Controllers can be introduced if the API grows enough to need them.
## 8. Tests in a separate xUnit project
 
- **Decision:** Tests live in `RemittanceTracker.Tests`, which references the API project. Both projects are grouped in one solution file (`RemittanceTracker.slnx`).
- **Why:** This is the standard .NET layout. It keeps test dependencies out of the deployed app, and `dotnet test` at the root runs everything. The first tests pin the core finding: a zero-fee transfer can cost more than a paid one.
## 9. Domain types in their own namespace
 
- **Decision:** `Corridor`, `ProviderOffer` and `Quote` live in `Domain/`, in the `RemittanceTracker.Api.Domain` namespace, as public records.
- **Why:** Keeping the models apart from the HTTP setup in `Program.cs` makes them easy to find, test and reuse. Records are immutable by default, which suits values like a quote that should never change after it is created.
 
 ## 10. .NET 10 (LTS) rather than .NET 11

- **Decision:** The project targets .NET 10, and EF Core packages are pinned to version 10.
- **Why:** .NET 10 is a long-term support release, supported for three years. .NET 11 is a standard-term release, supported for about 18 months. Production systems generally run on LTS versions. EF Core 11 only supports .NET 11, so the packages are pinned to stop `dotnet add package` pulling in an incompatible version.

## 11. SQLite in development, Azure SQL in production

- **Decision:** Local development uses SQLite through EF Core. The hosted version will use Azure SQL.
- **Why:** SQL Server needs at least 2 GB of RAM to run locally, which the development machine can't spare. EF Core separates the code from the database provider, so the entities, migrations and queries stay the same, and only the provider package and connection string change. SQLite has no exact decimal type, so EF Core stores `decimal` values as text to keep them exact. For the same reason, sorting by cost happens in C# after the query, not in SQL.

## 12. A separate request type for creating offers

- **Decision:** `POST /offers` accepts a `CreateOfferRequest`, not the `Offer` entity itself.
- **Why:** Binding straight to the entity would let a client set fields it shouldn't, such as `Id` or `ObservedAtUtc` (known as overposting). The request type only accepts the fields a client is allowed to supply. The server sets the timestamp, trims the provider name and stores currency codes in upper case.

## 13. Validation errors as problem details

- **Decision:** Invalid requests return 400 using `Results.ValidationProblem`, which follows the standard problem details format (RFC 9457) with content type `application/problem+json`. Every invalid field is reported at once.
- **Why:** It's a recognised standard that clients and tools already understand, and ASP.NET Core supports it out of the box. Reporting all errors together saves a client from fixing them one round trip at a time. Validation also guards against missing fields arriving as null, because C#'s null checking only applies at compile time.

## 14. Dates stay UTC when read back from the database

- **Decision:** A `UtcDateTimeConverter` is applied to every `DateTime` property by convention in `AppDbContext.ConfigureConventions`. It converts values to UTC on the way in and marks them as UTC on the way out.
- **Why:** SQLite stores dates as text and loses the `DateTimeKind`. Dates came back as `Unspecified`, so the API returned them without the trailing `Z`, and a client would read them as local time, an hour out during British Summer Time. A test reproduced the bug first: it saves an offer, reads it back through a fresh `DbContext` so EF Core can't return its cached copy, and checks the kind is UTC. Applying the converter by convention means any `DateTime` added later is covered automatically.