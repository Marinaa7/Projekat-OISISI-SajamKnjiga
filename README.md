# Sajam knjiga

Informacioni sistem uprave sajma knjiga – projektni zadatak iz predmeta Osnove informacionih sistema i softverskog inženjerstva (2025/2026).

## Tim

- Marina Sekulic – Student 1
- Maja Marinković – Student 2

## Pokretanje

1. Otvoriti `BookFair.slnx` u Visual Studio 2026 (.NET 10).
2. Postaviti `WpfClient` kao startup projekat (desni klik na projekat → Set as Startup Project) i pokrenuti aplikaciju.
3. Konzolna aplikacija iz prve kontrolne tačke (`ConsoleClient`) radi nad istim podacima. U njoj se za sada unose izdavači, kupovine i liste želja, dok to ne bude podržano u grafičkoj aplikaciji.
4. Podaci se čuvaju u folderu `Data` u korijenu rješenja i zajednički su za obje aplikacije. Ako folder ili fajlovi ne postoje, aplikacija ih sama kreira.

## Struktura rješenja

```
BookFair/
├── Core/                  zajednički dio za obje aplikacije
│   ├── Models/            klase entiteta
│   ├── Serialization/     ISerializable, Serializer
│   ├── Storage/           čitanje i upis tekstualnih fajlova
│   ├── DAO/               dodavanje, izmjena, brisanje i pretraga entiteta
│   ├── Controllers/       kontroleri (MVC) koje koristi grafička aplikacija
│   ├── Observer/          IObserver i Subject za osvježavanje prikaza
│   └── Utils/             pomoćne metode za parsiranje
├── ConsoleClient/         konzolna aplikacija (prva kontrolna tačka)
│   ├── Views/             meniji za entitete, unos i ispis
│   └── Program.cs         učitavanje podataka i pokretanje glavnog menija
├── WpfClient/             grafička aplikacija (WPF)
│   ├── DTO/               podaci za tabele i forme, provjera unosa
│   ├── Views/             tabovi sa tabelama, dijalozi za dodavanje, izmjenu i brisanje
│   ├── MainWindow.xaml    glavni prozor: meni, toolbar, tabovi i statusna traka
│   └── App.xaml           pokretanje aplikacije i zajednički stilovi
└── Data/                  fajlovi sa podacima (.txt, polja odvojena znakom |)
```

## Podjela posla

### Prva kontrolna tačka (model podataka, serijalizacija, funkcionalnosti 8.1–8.4)

**Marina Sekulic** (#posetilac, #kupovina, #izdavac)

- početna arhitektura rješenja (projekti Core i ConsoleClient)
- serijalizacija: `ISerializable`, `Serializer`, `Storage` (po uzoru na vježbe 3) i `CsvParser`
- modeli: `Posetilac`, `Kupovina`, `Izdavac`, `MembershipStatus`
- DAO klase: `PosetilacDAO`, `KupovinaDAO`, `IzdavacDAO`, `ListaZeljaDAO`
- konzola: `ConsoleInput` (provjera unosa), `ConsoleOutput` (ispis), `PosetilacView` (sa listom želja), `KupovinaView`, `IzdavacView`, `MainView`, `Program.cs`

**Maja Marinković** (#autor, #knjiga, #adresa)

- modeli: `Autor`, `Knjiga`, `Adresa`
- klase za veze: `KnjigaAutor` (knjiga – autor) i `ListaZelja` (posjetilac – knjiga)
- DAO klase: `AutorDAO`, `KnjigaDAO`, `AdresaDAO`, `KnjigaAutorDAO`
- konzola: `AutorView`, `KnjigaView`, `AdresaView` i dodavanje menija Autori, Knjige i Adrese u glavni meni

### Druga kontrolna tačka (grafički interfejs, funkcionalnosti 8.5–8.12)

**Marina Sekulic** (#menu_bar, #status_bar, #prikaz_posetilaca, #dodavanje_posetioca, #izmena_posetioca, #brisanje_posetioca, #dodavanje_knjige, #izmena_knjige)

- meni sa ikonicama i prečicama (File, Edit, Help), prozor Izdavači (`IzdavaciWindow`, `IzdavacController`, `IzdavacDTO`) i prozor About
- statusna traka sa datumom, vremenom, nazivom aplikacije i nazivom otvorenog taba
- posjetioci: `PosetilacController`, obavještavanje iz `PosetilacDAO`, tab `PosetiociView` sa tabelom i `PosetilacDTO` sa provjerom polja
- dodavanje i izmjena posjetioca u dijalogu `PosetilacWindow` (izmjena sa tabovima Informacije, Kupljene i Želje) i brisanje posjetioca zajedno sa njegovim kupovinama i listom želja
- dodavanje i izmjena knjige: pravila u `KnjigaController` (jedinstven ISBN, izbor izdavača), `KnjigaDTO` sa provjerom polja i dijalog `KnjigaWindow`

**Maja Marinković** (#glavni_prozor, #toolbar, #prikaz_autora, #dodavanje_autora, #izmena_autora, #brisanje_autora, #prikaz_knjiga, #brisanje_knjige)

- projekat `WpfClient`, Observer (`IObserver`, `Subject`, po uzoru na vježbe 6) i obavještavanje iz `AutorDAO` i `KnjigaDAO`
- glavni prozor (¾ ekrana, centriran, tabovi Posjetioci, Autori i Knjige) i toolbar sa ikonicama, tooltipovima i prečicama
- tabovi `AutoriView` i `KnjigeView` sa tabelama, `AutorController` i `KnjigaController`
- dodavanje i izmjena autora: `AutorDTO`, zajednička provjera polja `FieldValidator` i dijalog `AutorWindow`
- brisanje autora (nije dozvoljeno ako je šef izdavača ili ima knjige) i brisanje knjige (nije dozvoljeno ako ima kupovina, a uklanja se sa listi želja), uz dijalog za potvrdu `ConfirmWindow`