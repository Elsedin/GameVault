# GameVault — Backend

Pokretanje i demo nalozi su u [`../README.md`](../README.md).

Folderi se zovu `Market.*` (starter), projekat je GameVault.

![Slojevi](layers.png)

| Projekat | Šta je |
|---|---|
| `Market.API` | kontroleri, JWT, Swagger, CORS |
| `Market.Application` | CQRS (MediatR), validatori |
| `Market.Domain` | entiteti |
| `Market.Infrastructure` | EF Core, migracije, seed, JWT servis |
| `Market.Shared` | ErrorDto i zajedničke stvari |
| `Market.Tests` | unit + integracijski testovi |

## Bitna pravila

- soft delete (`IsDeleted`)
- UTC datumi
- greške preko `ErrorDto`
- admin endpointi: `PolicyNames.Admin`
- tajne van gita

Kad dodamo Stripe ili nove module, dopuni ovaj fajl.
