# GameVault

Seminarski / projektni rad iz **RS1 2026/27** (FIT).

GameVault je web app za katalog i kupovinu digitalnih videoigara. Radimo u paru:

- **Elsedin Keško** (IB210131) — prodaja (korpa, plaćanje, refundovi, …)
- **Adel Čomor** (IB210169) — nabavka, licence i lifecycle proizvoda

Svako radi cijeli svoj flow (FE + BE + baza + testovi). Zajedničko su auth, Users, Products, baza, Dashboard i Settings.

> Napomena: folderi se i dalje zovu `Market.Backend` / `Market.Frontend` jer smo krenuli od startera. Aplikacija je GameVault, UI je na engleskom.

---

## Stack

- Backend: .NET 10, Clean Architecture, CQRS, EF Core, SQL Server  
  → folder [`Market.Backend/`](Market.Backend/)
- Frontend: Angular 21, Material, ngx-translate  
  → folder [`Market.Frontend/`](Market.Frontend/)
- Baza: `Market2026`, `localhost,1433`, user `sa` / lozinka `test`
- ERD i backup: [`dokumenti/`](dokumenti/), [`db-backups/`](db-backups/)

---

## Kako pokrenuti

**Backend** (iz `Market.Backend`):

```bash
dotnet dev-certs https --trust
dotnet run --project Market.API --launch-profile https
```

API: `https://localhost:7100` · Swagger: `https://localhost:7100/swagger`

**Frontend** (iz `Market.Frontend`):

```bash
npm ci
npm start
```

App: `http://localhost:4200`

Ako HTTPS zeza, backend na `http` i u `environment.development.ts` stavi `apiUrl: 'http://localhost:5100'`.

Repo drži u kraćoj putanji i jednom uključi: `git config --global core.longpaths true`.

---

## Demo nalozi

| Email | Lozinka | Ko |
|---|---|---|
| `admin@market.local` | `Admin123!` | admin (`/admin`) |
| `nina.bijedic@email.com` | `Customer123!` | kupac (`/client`) |

Ima i drugih seed kupaca s istom lozinkom `Customer123!`.  
Uloge su samo Admin i Customer (nema Manager/Employee).

---

## Šta trenutno imamo

Ovo je stanje foundationa (prije većih bodovanih featurea):

- login / register / logout / profil
- dark GameVault layout (landing, header, admin, client)
- katalog (Published igre, žanrovi, cijena u BAM)
- admin products (publisher, studio, status, žanrovi, cover na editu)
- dashboard s placeholder karticama
- Settings (Adelove sekcije + Sales)
- BAM + EUR u seedu, kursna lista iz startera
- obrisani ProductCategories i Promotions

Kad nešto novo uđe u main, dopuni ovu listu.

---

## Ko šta radi

**Elsedin — prodaja**  
Korpa, checkout, valuta prije plaćanja, Stripe, PaymentTransactions, refundovi, notifikacije kupovine. Prodaje samo Published igre.

**Adel — nabavka / lifecycle**  
Zahtjevi za nabavku, odobravanje, nabavka, DigitalLicenses, publish/status, ProductStatusHistories. On piše status na Products.

Granica: Adel ne dira korpu/naplatu/refund. Elsedin ne dira nabavku/lifecycle.

---

## Okruženja (kratko)

- Development: `npm start` + profil `https` → baza `Market2026`, seed uključen  
- Testing: `npm run start:testing` + `https-testing` → `Market2026_Testing`  
- Tajne (Stripe, produkcijski JWT, …) ne commitamo — user-secrets / env

Stripe test ključevi (samo lokalno, ne idu u git):

```bash
cd Market.Backend/Market.API
dotnet user-secrets set "Stripe:SecretKey" "sk_test_..."
dotnet user-secrets set "Stripe:PublishableKey" "pk_test_..."
dotnet user-secrets set "Stripe:WebhookSecret" "whsec_..."
```

Bez ključeva aplikacija radi, ali pokretanje plaćanja vraća grešku. Test kartica: `4242 4242 4242 4242`, bilo koji budući datum i CVC. Kartica `4000 0000 0000 0002` pada, narudžba ostaje neplaćena i može se pokušati ponovo. Nakon narudžbe kupac plaća na detaljima narudžbe. Webhook ide na `POST /Payments/webhook`. `dotnet test` ne zove Stripe.

Više detalja po slojevima:  
[`Market.Backend/README.md`](Market.Backend/README.md) · [`Market.Frontend/README.md`](Market.Frontend/README.md)

---

## Migracije / testovi

```bash
cd Market.Backend
dotnet tool restore
dotnet ef migrations add Naziv -p Market.Infrastructure -s Market.API -o Migrations
dotnet test
```

---

## Šta dalje

Bodovani zadaci idu issue → grana → PR (`Closes #N`).

**Elsedin:** korpa/checkout, valuta, Stripe, CRUD transakcija, sortiranje, refund, PDF-ovi, notifikacije  

**Adel:** acquisition flow i ostalo iz prijave  

Slobodno dopuni checklist ispod kad planiraš sprint:

- [ ] …
- [ ] …
