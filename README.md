# 🍃 NarutoMVC

Aplicació web desenvolupada amb **ASP.NET Core 8.0 MVC** que permet explorar els personatges de l'univers **Naruto** mitjançant una API pública externa, i guardar-ne els favorits en una base de dades local SQLite.

---

## 📸 Captures de pantalla

> ⬇️ Afegeix aquí les captures de pantalla del projecte

| Pàgina de personatges | Detall de personatge | Favorits |
|:---:|:---:|:---:|
| ![Personatges](docs/screenshots/characters.png) | ![Detall](docs/screenshots/detail.png) | ![Favorits](docs/screenshots/favorites.png) |

---

## 📋 Justificació i motivació del projecte

L'univers **Naruto** és un dels manganimes més influents de la cultura popular contemporània, amb centenars de personatges amb característiques úniques: jutsus, clans, tipus de chakra i rangs ninja. Aquesta riquesa de dades el converteix en un candidat ideal per construir una aplicació de consulta i gestió.

L'objectiu del projecte era aprofundir en el patró **MVC** amb .NET, integrar el consum d'una **API REST externa**, gestionar la **persistència de dades** amb Entity Framework Core, i cuidar especialment la **maquetació, accessibilitat i experiència d'usuari**.

S'ha triat l'API pública **Dattebayo API** (`https://dattebayo-api.onrender.com`) per la seva cobertura completa del lore de Naruto: personatges, clans, pobles i més.

---

## 🏗️ Esquema d'arquitectura

El projecte segueix estrictament el patró **Model-Vista-Controlador (MVC)**, distribuït en capes ben separades:

```
┌─────────────────────────────────────────────────────────┐
│                        USUARI                           │
│               (Navegador web / HTTP)                    │
└───────────────────────┬─────────────────────────────────┘
                        │ Petició HTTP
                        ▼
┌─────────────────────────────────────────────────────────┐
│                    CONTROLADORS                         │
│  ┌──────────────┐ ┌──────────────┐ ┌────────────────┐  │
│  │   Home       │ │  Characters  │ │   Favorites    │  │
│  │  Controller  │ │  Controller  │ │   Controller   │  │
│  └──────────────┘ └──────┬───────┘ └───────┬────────┘  │
└─────────────────────────────────────────────────────────┘
                           │                  │
              ┌────────────┘                  └──────────┐
              ▼                                           ▼
┌─────────────────────────┐               ┌──────────────────────────┐
│        SERVEI           │               │      BASE DE DADES       │
│    NarutoService        │               │      AppDbContext         │
│  (HttpClient + JSON)    │               │  (Entity Framework Core) │
└───────────┬─────────────┘               └──────────────────────────┘
            │                                           │
            ▼                                           ▼
┌─────────────────────────┐               ┌──────────────────────────┐
│    API EXTERNA          │               │   SQLite (naruto.db)     │
│  Dattebayo API          │               │   Taula: Favorites       │
│  /characters            │               └──────────────────────────┘
│  /characters/{id}       │
│  /clans                 │
└─────────────────────────┘

              │ Dades processades
              ▼
┌─────────────────────────────────────────────────────────┐
│                      MODELS                             │
│  NarutoCharacter · CharacterPersonal · CharacterDebut   │
│  CharacterRank · VoiceActors · NarutoApiResponse<T>     │
│  NarutoClan · Favorite · StringOrArrayConverter         │
└─────────────────────────────────────────────────────────┘
              │
              ▼
┌─────────────────────────────────────────────────────────┐
│                       VISTES                            │
│  Characters/Index · Characters/Detail                   │
│  Favorites/Index · Shared/_Layout                       │
└─────────────────────────────────────────────────────────┘
```

### Rutes principals

| Mètode | Ruta | Controlador | Acció | Descripció |
|--------|------|-------------|-------|------------|
| `GET`  | `/` | `CharactersController` | `Index` | Llistat paginat de personatges |
| `GET`  | `/Characters?page=2` | `CharactersController` | `Index` | Paginació |
| `GET`  | `/Characters/Detail/{id}` | `CharactersController` | `Detail` | Detall d'un personatge |
| `GET`  | `/Favorites` | `FavoritesController` | `Index` | Llista de favorits |
| `POST` | `/Favorites/Add` | `FavoritesController` | `Add` | Afegir a favorits |
| `POST` | `/Favorites/Remove/{id}` | `FavoritesController` | `Remove` | Eliminar de favorits |

---

## 💻 Explicació detallada del codi

### 📁 Models (`/Models`)

#### `NarutoCharacter.cs`
Model principal que representa un personatge de Naruto deserialitzat des de l'API. Conté objectes anidats:

- **`CharacterPersonal`** — Dades personals: sexe, aniversari, tipus de sang, clan, afiliació, ocupació, equip, kekkei genkai i classificació ninja.
- **`CharacterDebut`** — Informació del debut: anime, manga, pel·lícula i on apareix.
- **`CharacterRank`** — Rang ninja per arc narratiu i número de registre.
- **`VoiceActors`** — Actors de veu japonesos i anglesos.

Inclou **helpers de propietat** per simplificar l'accés des de les vistes:
```csharp
public string FirstImage => Images.Count > 0 ? Images[0] : string.Empty;
public string Clan       => Personal?.Clan ?? string.Empty;
public string MainAffiliation => Personal?.Affiliation?.Count > 0
    ? Personal.Affiliation[0] : string.Empty;
```

#### `NarutoApiResponse<T>.cs`
Model genèric per deserialitzar la resposta paginada de l'API. Gestiona els tres tipus de col·leccions que retorna l'API (`characters`, `clans`, `villages`) via la propietat helper:
```csharp
public List<T> Items => Characters ?? Clans ?? Villages ?? new List<T>();
public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)Total / PageSize) : 1;
```

#### `Favorite.cs`
Model de persistència a la base de dades local. Guarda les dades mínimes d'un personatge per mostrar-lo sense necessitar la API:

```csharp
public int    Id             { get; set; }
public int    CharacterId    { get; set; }   // ID a l'API externa
public string CharacterName  { get; set; }
public string CharacterImage { get; set; }
public string CharacterRace  { get; set; }   // En aquest projecte: clan
public DateTime AddedAt      { get; set; } = DateTime.Now;
```

#### `StringOrArrayConverter.cs` i `StringOrArrayToStringConverter.cs`
**Converters personalitzats de `System.Text.Json`** creats per resoldre una inconsistència crítica de l'API: molts camps poden arribar com a `string` o com a `array` segons el personatge. Per exemple, `affiliation` pot ser `"Konoha"` o `["Konoha", "Team 7"]`.

- `StringOrArrayConverter` → normalitza sempre a `List<string>`
- `StringOrArrayToStringConverter` → normalitza sempre a `string?` (unint amb `", "` si és array)

S'apliquen amb l'atribut `[JsonConverter]` directament als camps del model:
```csharp
[JsonPropertyName("classification")]
[JsonConverter(typeof(StringOrArrayConverter))]
public List<string>? Classification { get; set; }
```

---

### 📁 Servei (`/Services`)

#### `NarutoService.cs`
Encapsula tota la comunicació amb l'API externa. S'injecta via **`HttpClient` tipat**, registrat a `Program.cs`:

```csharp
builder.Services.AddHttpClient<NarutoService>();
```

Mètodes principals:

| Mètode | Endpoint cridat | Retorn |
|--------|----------------|--------|
| `GetCharactersAsync(page, limit)` | `/characters?page=N&limit=20` | `NarutoApiResponse<NarutoCharacter>` |
| `GetCharacterByIdAsync(id)` | `/characters/{id}` | `NarutoCharacter?` |
| `SearchCharactersByNameAsync(name)` | `/characters?name=X` | `List<NarutoCharacter>` |
| `GetClansAsync(page, limit)` | `/clans?page=N&limit=20` | `NarutoApiResponse<NarutoClan>` |

El `HttpClient` té un **timeout de 30 segons** perquè l'API funciona en un servidor Render de nivell gratuït que pot trigar a despertar-se:
```csharp
_http.Timeout = TimeSpan.FromSeconds(30);
```

> ⚠️ **Nota important sobre serialització:** El projecte utilitza **`System.Text.Json`** (natiu de .NET 8) per a la deserialització, ampliat amb els converters personalitzats explicats a la secció de Models. Prèviament es va contemplar **Newtonsoft.Json**, però la flexibilitat de `System.Text.Json` amb converters personals va resultar més adequada per gestionar l'API inconsistent.

---

### 📁 Controladors (`/Controllers`)

#### `CharactersController.cs`

```csharp
public async Task<IActionResult> Index(int page = 1)
{
    var response = await _service.GetCharactersAsync(page, 20);
    ViewBag.CurrentPage = response.CurrentPage;
    ViewBag.TotalPages  = response.TotalPages;
    return View(response.Items);
}

public async Task<IActionResult> Detail(int id)
{
    var character = await _service.GetCharacterByIdAsync(id);
    if (character == null) return NotFound();
    return View(character);
}
```

- **`Index`** — Rep el número de pàgina com a paràmetre de query string (`?page=N`). Passa les dades de paginació a la vista via `ViewBag` i el llistat de personatges com a model.
- **`Detail`** — Rep l'`id` per ruta (`/Characters/Detail/1`). Retorna `404 Not Found` si el personatge no existeix a l'API.

#### `FavoritesController.cs`

- **`Index`** — Consulta tots els favorits de la BD ordenats per `AddedAt` descendent.
- **`Add`** — Rep les dades del personatge per `POST`. Comprova si ja existeix (`AnyAsync`) per evitar duplicats. Redirigeix al detall.
- **`Remove`** — Cerca el favorit per ID intern de BD i l'elimina. Redirigeix al llistat.

```csharp
[HttpPost]
public async Task<IActionResult> Add(int characterId, string characterName,
                                     string characterImage, string characterRace)
{
    bool exists = await _db.Favorites.AnyAsync(f => f.CharacterId == characterId);
    if (!exists)
    {
        _db.Favorites.Add(new Favorite { ... });
        await _db.SaveChangesAsync();
    }
    return RedirectToAction("Detail", "Characters", new { id = characterId });
}
```

---

### 📁 Base de dades (`/Data`)

#### `AppDbContext.cs`
Context d'Entity Framework Core que exposa `DbSet<Favorite>`. La base de dades SQLite es crea automàticament a l'arrencada si no existeix:

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}
```

El fitxer `naruto.db` es genera a la mateixa carpeta del projecte i no requereix cap configuració externa.

---

### 📁 Vistes (`/Views`)

Totes les vistes fan servir el **layout compartit** `_Layout.cshtml` que inclou:
- Navbar sticky amb blur i efecte de línia taronja en hover
- Footer fix amb el lema *"Dattebayo!"*
- Bootstrap 5 per al sistema de columnes
- Font `Cinzel` (titulars) i `Rajdhani` (cos) via Google Fonts

#### `Characters/Index.cshtml`
- Model: `IEnumerable<NarutoCharacter>`
- Mostra fins a 20 personatges per pàgina en una graella responsive (2 cols mòbil / 4 cols tablet / 6 cols desktop)
- Filtre de cerca en temps real per JavaScript (sense peticions al servidor)
- Paginació amb botons de navegació anterior/següent i botons de pàgina

#### `Characters/Detail.cshtml`
- Model: `NarutoCharacter`
- Galeria de imatges: imatge principal gran + miniatures clicables per canviar-la (JS pur)
- Seccions organitzades: Informació personal, Debut, Chakra & Habilitats, Jutsus (badges), Actors de veu
- Formulari `POST` per afegir a favorits amb token anti-falsificació (`@Html.AntiForgeryToken()`)

#### `Favorites/Index.cshtml`
- Model: `IEnumerable<Favorite>`
- Estat buit amb call-to-action si no hi ha favorits
- Cada favorit mostra la imatge, nom, clan i data d'afegit
- Botons "Ver" (enllaç al detall) i "✕" (formulari `POST` d'eliminació)

---

### 📁 Configuració (`Program.cs` i `appsettings.json`)

```csharp
// Registre de serveis
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<NarutoService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=naruto.db"));

// Ruta per defecte → Characters/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Characters}/{action=Index}/{id?}");
```

---

## 🎨 Disseny, accessibilitat i UX

El disseny segueix una **estètica ninja oscura** inspirada en Naruto:

- **Colors:** Taronja `#E8580A` com a accent principal, daurat `#C9942A` per a afiliacions i kekkei genkai, vermell `#c04040` per a personatges "Deceased"
- **Tipografia:** `Cinzel` (títols, evoca kanji i pergamins) + `Rajdhani` (cos de text, llegible i geomètrica)
- **Animacions:** Transicions suaus en hover de cards (translateY + border glow), canvi d'imatge en detall sense recàrrega
- **Responsive:** Graella adaptativa de 2 a 6 columnes, navbar col·lapsable en mòbil

### Accessibilitat (WAVE)
- Atributs `alt` en totes les imatges
- Atributs `aria-label` en elements interactius (barra de cerca, navbar toggler)
- Jerarquia de capçaleres correcta (`h1` → `h5`)
- Contrast de colors validat: taronja sobre fosc i text clar sobre fosc superen el contrast mínim WCAG AA
- Navegació per teclat funcional (tots els botons i enllaços són accessibles)
- `role="main"` en el contenidor principal del layout

---

## 🚀 Tecnologies i dependències

| Tecnologia | Versió | Ús |
|---|---|---|
| ASP.NET Core MVC | 8.0 | Framework principal |
| Entity Framework Core | 8.0 | ORM per a la BD |
| Microsoft.EntityFrameworkCore.Sqlite | 8.0 | Proveïdor SQLite |
| System.Text.Json | Natiu .NET 8 | Deserialització JSON |
| Newtonsoft.Json | 13.0.3 | Referenciada al projecte |
| Bootstrap | 5.x | Maquetació responsive |
| Cinzel + Rajdhani | — | Tipografia (Google Fonts) |
| Dattebayo API | — | API pública de Naruto |

---

## ⚙️ Instal·lació en local

```bash
# 1. Clona el repositori
git clone https://github.com/usuario/NarutoMVC.git
cd NarutoMVC/NarutoMVC

# 2. Restaura les dependències
dotnet restore

# 3. Executa l'aplicació
dotnet run
```

> La base de dades SQLite (`naruto.db`) es crea automàticament a la primera execució. No cal cap configuració addicional.

Obre el navegador a `https://localhost:5001` (o el port que indiqui la consola).

> ⏳ **Nota:** La primera petició pot trigar fins a 30 segons perquè l'API externa funciona en un servidor gratuït de Render que entra en mode repòs quan no s'utilitza.

---

## 💡 Propostes de millora i noves funcionalitats

| Proposta | Prioritat | Descripció |
|---|---|---|
| **Autenticació d'usuaris** | Alta | Cada usuari tindria la seva llista de favorits pròpia |
| **Cercador avançat** | Alta | Filtrar per clan, naturalesa de chakra, estat (viu/mort), apareix en... |
| **Pàgina de Clans** | Mitjana | Explorar els clans de Naruto i els seus membres |
| **Pàgina de Pobles** | Mitjana | Explorar els pobles ninja (Konoha, Suna, etc.) |
| **Comparador de personatges** | Mitjana | Seleccionar dos personatges i comparar les seves estadístiques |
| **Notes a favorits** | Baixa | Afegir comentaris o valoració personal a cada personatge favorit |
| **Multi-idioma (i18n)** | Baixa | Suport per a català, castellà i anglès |
| **Mode clar / fosc** | Baixa | Alternança de tema clar i fosc |
| **PWA / Offline** | Baixa | Service Worker per a ús offline amb dades en caché |

---

## 📁 Estructura del projecte

```
NarutoMVC/
├── Controllers/
│   ├── CharactersController.cs
│   ├── FavoritesController.cs
│   └── HomeController.cs
├── Data/
│   └── AppDbContext.cs
├── Models/
│   ├── Character.cs
│   ├── Favorite.cs
│   ├── NarutoApiResponse.cs
│   ├── NarutoCharacter.cs
│   ├── StringOrArrayConverter.cs
│   └── StringOrArrayToStringConverter.cs
├── Services/
│   └── NarutoService.cs
├── Views/
│   ├── Characters/
│   │   ├── Index.cshtml
│   │   └── Detail.cshtml
│   ├── Favorites/
│   │   └── Index.cshtml
│   ├── Home/
│   │   └── Index.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       └── Error.cshtml
├── wwwroot/
│   ├── css/site.css
│   └── js/site.js
├── appsettings.json
├── Program.cs
├── NarutoMVC.csproj
└── README.md
```

---

*Desenvolupat amb ASP.NET Core 8.0 · Dattebayo! 🍃*
