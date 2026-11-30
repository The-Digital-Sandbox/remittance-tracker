# Remittance Tracker

![CI](https://github.com/The-Digital-Sandbox/remittance-tracker/actions/workflows/ci.yml/badge.svg)

An open-source tracker that shows what it really costs to send money home, starting with the UK to Lebanon.

## Why

Most money transfer services show a fee. Far fewer make it obvious how much they also keep through the exchange rate. A transfer advertised as "no fee" can be the most expensive option once the rate is taken into account.

The best public data on this, the World Bank's [Remittance Prices Worldwide](https://remittanceprices.worldbank.org), covers 367 corridors, including the UK to Lebanon. It was last updated in August 2025. For families who depend on these transfers, prices that are more than a year old aren't much help.

This project aims to be the fresh, open version: regularly updated prices, published as open data, with the method explained in full.

Lebanon is the first corridor because how money is received there matters as much as the price. Many families receive US dollars rather than Lebanese pounds, so the tracker treats GBP to USD and GBP to LBP as separate corridors.

## What it shows

For £200 sent to Lebanon, using sample data:

| Provider | Fee | Lost on the exchange rate | True cost | % of amount sent |
|---|---|---|---|---|
| A | £1.99 | £3.15 | **£5.14** | 2.57% |
| C | £4.99 | £1.57 | **£6.56** | 3.28% |
| B | £0.00 | £9.45 | **£9.45** | 4.72% |

Provider B charges no fee and is still the most expensive, by almost double.

## How the cost is calculated

The method follows the World Bank's definition, so results can be compared with theirs:

```
total cost = fee + amount sent × (mid-market rate − provider's rate) ÷ mid-market rate
```

The mid-market rate is the real exchange rate, before any markup. The difference between that and the rate a provider offers is the exchange-rate margin. Costs are rounded to two decimal places once, at the end. The full reasoning is in [docs/DECISIONS.md](docs/DECISIONS.md).

## Running it

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
cd RemittanceTracker.Api
dotnet run
```

| Endpoint | Returns |
|---|---|
| `GET /corridors` | The corridors covered |
| `GET /quotes?amount=200` | Every provider's true cost for that amount, cheapest first |

Run the tests from the repository root:

```bash
dotnet test
```

## Status

Early development. Provider prices are currently sample data.

- [x] True-cost calculation with tests
- [ ] Database (SQL Server, Entity Framework Core)
- [ ] World Bank baseline data for the UK to Lebanon
- [ ] Scheduled collection of live exchange rates
- [ ] CI with GitHub Actions
- [ ] Hosted on Azure with a public page

## Disclosure

I'm a co-founder of, and hold equity in, [Spondula](https://spondula.com), a payments company. Spondula is not included in any comparison here.

## Built with

C#, .NET 10, ASP.NET Core minimal APIs, xUnit.

---

Built by [Wael El Hajjar](https://github.com/The-Digital-Sandbox).