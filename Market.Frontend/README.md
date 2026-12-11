# GameVault — Frontend

Pokretanje je u [`../README.md`](../README.md).

Folder je `Market.Frontend` (starter naziv). UI je GameVault, default jezik engleski.

## Komande

```bash
npm ci
npm start                 # http://localhost:4200
npm run start:testing
npm run build
```

## Gdje je šta

| Folder | Šta |
|---|---|
| `api-services/` | pozivi na API |
| `core/` | auth, guardovi, interceptori, bazne klase |
| `modules/admin/` | dashboard, products, orders, settings, … |
| `modules/client/` | home, orders, profil |
| `modules/public/` | landing, search, cart, checkout |
| `modules/auth/` | login / register / logout |
| `modules/shared/` | zajedničke komponente |

Prevodi: `public/i18n/en.json` (i `bs.json`).

Kad dodamo payments / refund / acquisition ekrane, dopuni ovdje.
