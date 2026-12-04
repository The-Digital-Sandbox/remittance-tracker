# Remittance Tracker
 
![CI](https://github.com/The-Digital-Sandbox/remittance-tracker/actions/workflows/ci.yml/badge.svg)
 
An open-source tracker that shows what it really costs to send money home, starting with the UK to Lebanon.
 
## Why
 
Most money transfer services show a fee. Far fewer make it obvious how much they also keep through the exchange rate. A transfer advertised as "no fee" can be the most expensive option once the rate is taken into account.
 
The best public data on this, the World Bank's [Remittance Prices Worldwide](https://remittanceprices.worldbank.org), covers 367 corridors, including the UK to Lebanon. It was last updated in August 2025. For families who depend on these transfers, prices that are more than a year old aren't much help.
 
This project aims to be the fresh, open version: regularly updated prices, published as open data, with the method explained in full, including what it can't measure.
 
Lebanon is the first corridor because how money is received there matters as much as the price. Many families receive US dollars rather than Lebanese pounds, so the tracker treats GBP to USD and GBP to LBP as separate corridors, and records whether money arrives in a bank account, as cash or in a mobile wallet.
 
## First snapshot: 30 November 2026
 
A first round of quotes for sending £200 and £500 to Lebanon in US dollars, taken from the providers' own public calculators. These figures are preliminary: they haven't been loaded into the tracker yet, and the method is still being tightened (see [Known limitations](#known-limitations)). Two findings hold regardless:
 
- **Cash pickup costs more than twice as much as a mobile wallet.** One provider charged the same exchange rate for both, but £4.99 for cash pickup and £0 for a mobile wallet.
- **Some fees are only charged on arrival.** One provider states on its own site that recipients in Lebanon pay a 2% cash handling fee, taken from the money when it's collected. That fee doesn't appear in the total shown to the sender.
## How the cost is calculated
 
The method follows the World Bank's definition, so results can be compared with theirs:
 
```
total cost = fee + amount sent × (mid-market rate − provider's rate) ÷ mid-market rate
```
 
The mid-market rate is the real exchange rate, before any markup. The difference between that and the rate a provider offers is the exchange-rate margin, a cost many providers don't show as a fee. Costs are rounded to two decimal places once, at the end.
 
Every quote applies only to the amount it was given for, because fees often change with the amount. Asking for the cost of sending £500 never reuses a £200 quote.
 
## Where the data comes from
 
**Exchange rates are collected automatically.** A background service fetches the European Central Bank's reference rate through [Frankfurter](https://frankfurter.dev) every six hours and stores each day's rate with its date and source. Every response states which rate it was measured against.
 
**Provider prices are collected by hand.** None of the providers offer a public API for consumer prices. Their own calculators are the source, and each quote is recorded with the delivery method, the amount quoted, a link to where it came from and the time it was seen. Their websites aren't scraped: most providers' terms forbid automated access, and a scraper would break whenever a site changes. This is close to how the World Bank's own data is gathered.
 
Planned next: quotes submitted by people who send money to Lebanon themselves, with a screenshot as evidence, and approaching providers directly for official price feeds.
 
## Known limitations
 
- **The benchmark is a daily rate.** The ECB publishes one reference rate per working day, at about 14:15 Central European Time. A quote taken hours later is compared with a rate the market has since moved away from, and that movement is counted as part of the provider's margin. The fix, measuring each quote against the rate at the moment it was captured, is next on the list.
- **Some costs aren't modelled yet:** fees deducted from the amount sent rather than added on top, fees charged to the recipient at payout, and promotional rates for first-time customers.
- **Bank transfers by SWIFT** can pick up charges from banks along the way that no provider can quote in advance.
- **The Lebanese pound corridor** needs another rate source, because the ECB doesn't publish an LBP rate.
- **Decision log 23** Benchmark rates are ECB daily reference rates, not live mid-market rates. Offers captured late in the day or on weekends are compared against a rate that may be a day or more old. 

## Running it
 
Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).
 
```bash
cd RemittanceTracker.Api
dotnet run
```
 
The app creates its SQLite database on first run and fetches the latest exchange rate straight away.
 
| Endpoint | Does |
|---|---|
| `GET /corridors` | Lists the corridors covered |
| `GET /quotes?amount=200` | Every quote recorded for that amount, cheapest first, with the rate it was measured against |
| `POST /offers` | Records a provider's quote |
| `GET /offers/{id}` | Returns one recorded quote |
 
Recording a quote:
 
```bash
curl -X POST http://localhost:5025/offers \
  -H "Content-Type: application/json" \
  -d '{"provider":"Example","sendCurrency":"GBP","receiveCurrency":"USD","fee":1.99,"rate":1.2602,"deliveryMethod":"CashPickup","quotedAmount":200,"sourceUrl":"https://example.com"}'
```
 
`deliveryMethod` is one of `BankAccount`, `CashPickup` or `MobileWallet`. Invalid requests return `400` with every problem listed.
 
Run the tests from the repository root:
 
```bash
dotnet test
```
 
## Status
 
- [x] True-cost calculation, with unit tests
- [x] Database with EF Core migrations (SQLite locally, Azure SQL planned for hosting)
- [x] ECB mid-market rate collected automatically in the background
- [x] Quotes recorded with delivery method, amount quoted, source and time
- [x] Integration tests, with CI on every push
- [x] First manual price snapshot (30 November 2026)
- [ ] Measure each quote against the mid-market rate at the moment it was captured
- [ ] Model hidden costs: fees taken from the amount sent, payout fees, promotional rates
- [ ] Load the first snapshot into the tracker
- [ ] World Bank baseline data for the UK to Lebanon
- [ ] Hosted on Azure, with a public page on [waelelhajjar.dev](https://waelelhajjar.dev)
- [ ] Crowdsourced quote submissions
- [ ] Lebanese pound corridor

The reasoning behind every design decision is in [docs/DECISIONS.md](docs/DECISIONS.md).
 
## Disclosure
 
I was a founding engineer at, and hold equity in, [Spondula](https://spondula.com), a payments company. Spondula is not included in any comparison here.
 
## Built with
 
C#, .NET 10, ASP.NET Core minimal APIs, Entity Framework Core, SQLite, xUnit, GitHub Actions.
 
## Licence
 
[MIT](LICENSE).
 
---
 
Built by [Wael El Hajjar](https://github.com/The-Digital-Sandbox).
 