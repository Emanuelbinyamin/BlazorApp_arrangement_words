<div align="center">

<!-- Animated Gradient Wave Header -->
<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&height=225&color=0:0f172a,50:be185d,100:f59e0b&text=BlazorApp%20Arrangement%20Words&fontColor=ffffff&fontSize=42&fontAlignY=37&desc=.NET%207%20%E2%80%A2%20Blazor%20Server%20%E2%80%A2%20Two%20Player%20Word%20Arrangement%20Game&descAlignY=60&descSize=17&animation=fadeIn" alt="BlazorApp Arrangement Words Banner" />

<!-- Animated Typing Subtitle -->
<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=600&size=19&duration=2800&pause=900&color=FBBF24&center=true&vCenter=true&width=760&lines=.NET+7.0+Blazor+Server+Word+Arrangement+Game;Two-Player+Setup+%E2%86%92+Scramble+%E2%86%92+Reorder+%26+Verify;Singleton+WordsService+%2B+Interactive+Move+Controls;Zero+Database+%E2%80%A2+Zero+External+APIs+%E2%80%A2+Pure+C%23+%26+Razor" alt="Typing animation" />

<br />

<!-- Primary Tech Stack Badges -->
<img src="https://img.shields.io/badge/.NET-7.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 7.0" />
<img src="https://img.shields.io/badge/C%23-Game_Logic-239120?style=for-the-badge" alt="C#" />
<img src="https://img.shields.io/badge/Blazor-Server-BE185D?style=for-the-badge&logo=blazor&logoColor=white" alt="Blazor Server" />
<img src="https://img.shields.io/badge/Razor-Components-7C3AED?style=for-the-badge" alt="Razor Components" />
<img src="https://img.shields.io/badge/CSS3-Custom_Styling-1572B6?style=for-the-badge" alt="CSS3" />

<br />

<!-- Compact Project Meta Pills -->
<img src="https://img.shields.io/badge/Solution-1_Project-6366F1?style=flat-square" alt="1 Project" />
<img src="https://img.shields.io/badge/Game_Mode-2--Player-EC4899?style=flat-square" alt="2-Player Mode" />
<img src="https://img.shields.io/badge/Database-None_(In--Memory)-10B981?style=flat-square" alt="No Database" />
<img src="https://img.shields.io/badge/Static_Assets-4_Images_(~804_KB)-F59E0B?style=flat-square" alt="4 Static Images" />
<img src="https://img.shields.io/badge/IDE-Visual_Studio_2022-8B5CF6?style=flat-square" alt="Visual Studio 2022" />
<a href="https://github.com/Emanuelbinyamin"><img src="https://img.shields.io/badge/Author-Emanuelbinyamin-0F172A?style=flat-square&logo=github&logoColor=white" alt="GitHub Author" /></a>

<br /><br />

<!-- Quick Navigation Bar -->
<a href="#overview"><img src="https://img.shields.io/badge/✨_Overview-0F172A?style=flat-square" alt="Overview" /></a>
<a href="#architecture"><img src="https://img.shields.io/badge/🏗️_Architecture-BE185D?style=flat-square" alt="Architecture" /></a>
<a href="#gameplay"><img src="https://img.shields.io/badge/🎮_Gameplay_&_Logic-D97706?style=flat-square" alt="Gameplay and Logic" /></a>
<a href="#file-system"><img src="https://img.shields.io/badge/🗂️_File_System-7C3AED?style=flat-square" alt="File System" /></a>
<a href="#assets"><img src="https://img.shields.io/badge/🎨_Routes_&_Assets-0284C7?style=flat-square" alt="Routes and Assets" /></a>
<a href="#quick-start"><img src="https://img.shields.io/badge/🚀_Quick_Start-059669?style=flat-square" alt="Quick Start" /></a>
<a href="#notes"><img src="https://img.shields.io/badge/🛠️_Known_Notes-DC2626?style=flat-square" alt="Known Notes" /></a>

</div>

---

<a id="overview"></a>
## ✨ Overview

**`BlazorApp_arrangement_words`** is a **single-project .NET 7 Blazor Server word-arrangement game** built for **two players**. Player 1 sets up an ordered sequence of words (up to 6 words, lengths 3–8), and Player 2 receives the shuffled list and races against move and attempt limits to restore the original order using interactive selection and Up/Down reorder controls.

<table>
  <tr>
    <td width="33%" valign="top" align="center">
      <h3>🎮 Two-Player Loop</h3>
      <img src="https://img.shields.io/badge/Setup_%E2%86%92_Scramble_%E2%86%92_Solve-BE185D?style=flat-square" alt="Two-Player Loop" />
      <p align="left">
        Player 1 defines the target order of words; the app shuffles them so Player 2 can rearrange the list and validate the result.
      </p>
    </td>
    <td width="33%" valign="top" align="center">
      <h3>🧠 WordsService State</h3>
      <img src="https://img.shields.io/badge/Data%2FWordsService.cs-Singleton-F59E0B?style=flat-square" alt="WordsService" />
      <p align="left">
        Centralizes the word arrays (<code>MAX_WORDS2 = 6</code>), active player tracking, shuffling, swapping, and order-validation logic via Dependency Injection.
      </p>
    </td>
    <td width="33%" valign="top" align="center">
      <h3>⚡ Interactive Blazor UI</h3>
      <img src="https://img.shields.io/badge/Pages%2FIndex.razor-SignalR_UI-0284C7?style=flat-square" alt="Blazor UI" />
      <p align="left">
        Real-time server-rendered Razor page with add/remove controls, move up/down buttons, visual state feedback, try/move counters, and custom CSS animations.
      </p>
    </td>
  </tr>
</table>

> [!NOTE]
> Everything runs **self-contained in memory** with **no database, no backend API server, and no external API dependencies** — clone, build, and run with a single `dotnet run`.

---

<a id="architecture"></a>
## 🏗️ Architecture & Interactive Flows

### 1. Component & Dependency Architecture

```mermaid
flowchart TB
    subgraph Browser ["🌐 Client Browser"]
        USER["👤 Player 1 / Player 2<br/>Web Browser"]
    end

    subgraph Server ["⚡ Blazor Server App  •  net7.0"]
        HOST["📄 Pages/_Host.cshtml<br/>Root HTML + blazor.server.js"]
        PROG["⚙️ Program.cs<br/>AddRazorPages() • AddServerSideBlazor()<br/>AddSingleton&lt;WordsService&gt;()"]
        IDX["🎮 Pages/Index.razor<br/>Primary Game Page (/)<br/>limitmoves • countTrys • RotateQueen / WidthGrow"]
        MAIN["📝 Pages/MAIN.razor<br/>Earlier Draft Page (/ma)"]
        SVC["🧠 Data/WordsService.cs<br/>Singleton DI Service<br/>Words • MAX_WORDS2 = 6 • Shuffle &amp; Validate"]
    end

    subgraph Static ["📦 wwwroot Static Assets"]
        CSS["🎨 wwwroot/css/<br/>Guessing_game.css • site.css<br/>(StyleSheet.css unused)"]
        IMG["🖼️ wwwroot/images/<br/>myimage (2).jpg (active)<br/>(background1–3.jpg unused)"]
    end

    USER <-->|"SignalR / DOM Events"| HOST
    HOST --> IDX
    HOST -.->|"/ma route"| MAIN
    PROG -->|"DI Registration"| SVC
    IDX <-->|"@inject WordsService"| SVC
    MAIN <-->|"@inject WordsService"| SVC
    CSS -.->|"Styles"| IDX
    IMG -.->|"Displayed"| IDX
    IMG -.->|"Displayed"| MAIN

    classDef userStyle fill:#0c4a6e,stroke:#38bdf8,stroke-width:2px,color:#f8fafc
    classDef hostStyle fill:#1e293b,stroke:#94a3b8,stroke-width:2px,color:#f8fafc
    classDef idxStyle fill:#831843,stroke:#f472b6,stroke-width:2px,color:#f8fafc
    classDef draftStyle fill:#3b0764,stroke:#c084fc,stroke-width:2px,stroke-dasharray: 5 5,color:#f8fafc
    classDef svcStyle fill:#78350f,stroke:#fbbf24,stroke-width:2px,color:#f8fafc
    classDef assetStyle fill:#064e3b,stroke:#34d399,stroke-width:2px,color:#f8fafc

    class USER userStyle
    class HOST,PROG hostStyle
    class IDX idxStyle
    class MAIN draftStyle
    class SVC svcStyle
    class CSS,IMG assetStyle
```

### 2. Two-Player Gameplay Sequence

```mermaid
sequenceDiagram
    autonumber
    actor P1 as 👤 Player 1 (Setup)
    actor P2 as 👤 Player 2 (Guesser)
    participant UI as 🎮 Index.razor
    participant S as 🧠 WordsService

    rect rgba(190, 24, 93, 0.14)
        Note over P1,S: 🟣 Phase 1 — Word Configuration
        P1->>UI: Choose word lengths (3–8) &amp; add / remove words
        UI->>S: Store target word sequence (MAX_WORDS2 = 6)
        P1->>UI: Switch to Player 2
        UI->>S: Shuffle words into scrambled order
    end

    rect rgba(245, 158, 11, 0.14)
        Note over P2,S: 🟡 Phase 2 — Rearranging Words
        P2->>UI: Select word &amp; click Move Up / Move Down
        UI->>S: Swap elements in current word array
        UI->>UI: Increment countmoves
    end

    rect rgba(16, 185, 129, 0.14)
        Note over P2,S: 🟢 Phase 3 — Check &amp; Loss Evaluation
        P2->>UI: Check order (or hover triggers limits_trys_lost())
        UI->>S: Validate arranged order against original
        alt Order matches target
            UI-->>P2: Win state + UI animation
        else Wrong order / limit reached
            UI->>UI: Compare countTrys &amp; countmoves vs limitmoves
            UI-->>P2: Retry or Loss state
        end
    end
```

### 3. Game State Transitions

```mermaid
stateDiagram-v2
    [*] --> Setup : App Loaded (/)

    state "🛠️ Word Setup (Player 1)" as Setup
    state "🔀 Solving (Player 2)" as Solving
    state "🏆 Win" as Win
    state "💀 Loss" as Loss
    state "📝 Legacy Draft (/ma)" as Draft

    Setup --> Solving : Words shuffled &amp; ready
    Solving --> Solving : Select / Move Up / Move Down
    Solving --> Win : Exact order match
    Solving --> Loss : countTrys or countmoves hits limit
    Win --> Setup : Restart / Reset
    Loss --> Setup : Restart / Reset
    Draft --> [*] : Older version of Index.razor

    classDef setup fill:#1e1b4b,stroke:#818cf8,color:#f8fafc
    classDef play fill:#78350f,stroke:#fbbf24,color:#f8fafc
    classDef win fill:#064e3b,stroke:#34d399,color:#f8fafc
    classDef lose fill:#450a0a,stroke:#f87171,color:#f8fafc
    classDef draft fill:#334155,stroke:#94a3b8,color:#f8fafc

    class Setup setup
    class Solving play
    class Win win
    class Loss lose
    class Draft draft
```

---

<a id="gameplay"></a>
## 🎮 Core Mechanics & Logic

| Mechanic | Implementation Detail | Location |
| :--- | :--- | :--- |
| **Word Capacity** | Manages up to **6 words** via `MAX_WORDS2 = 6` in the word array. | `Data/WordsService.cs` |
| **Word Length Selection** | Supports selecting word lengths ranging from **3 to 8** characters, plus adding and removing words. | `Pages/Index.razor` & `WordsService.cs` |
| **Two-Player Switching** | Tracks active player state, shuffles the target order into a scrambled list, and validates Player 2's arrangement against the original order. | `Data/WordsService.cs` |
| **Reorder Controls** | Interactive item selection paired with **Move Up / Move Down** actions to swap adjacent words. | `Pages/Index.razor` |
| **Move & Try Limits** | Tracks `countmoves` against `limitmoves` and `countTrys` via `limits_trys_lost()` (invoked on `onmouseover`). | `Pages/Index.razor` |
| **UI Animations** | Custom animation routines (`RotateQueen` and `WidthGrow`) alongside visual feedback using `myimage (2).jpg`. | `Pages/Index.razor` |

> [!CAUTION]
> **Watch the `limitmoves` integer-cast bug in `Pages/Index.razor`:**
> ```csharp
> // Current code — casts 1.5 to 1 BEFORE multiplying!
> limitmoves = (int)1.5 * WordsService.Words.Length;
>
> // Intended calculation (1.5× the word count)
> limitmoves = (int)(1.5 * WordsService.Words.Length);
> ```
> Because `(int)` has higher precedence than `*`, players currently receive **`1 × Words.Length`** moves instead of **`1.5 × Words.Length`**.

---

<a id="file-system"></a>
## 🗂️ Repository File System

The solution file sits cleanly at the repository root — **22 tracked files** (including `README.md`), with `.vs/`, `bin/`, `obj/`, and `*.user` excluded via `.gitignore` (53 IDE/build files filtered out).

```text
BlazorApp_arrangement_words/                       # Repository root (22 tracked files incl. README)
├── .gitignore                                     # Excludes .vs/, bin/, obj/, *.user, *.suo, *.mdf, *.ldf
├── README.md                                      # This documentation
├── BlazorApp_arrangement_words.sln                # ⭐ Visual Studio Solution
├── BlazorApp_arrangement_words.csproj             # Project file (net7.0)
├── Program.cs                                     # App startup + Singleton WordsService DI registration
├── App.razor                                      # Blazor router & NotFound shell
├── MainLayout.razor                               # Base page layout component
├── _Imports.razor                                 # Shared Razor @using directives
├── appsettings.json                               # Base logging & AllowedHosts configuration
├── appsettings.Development.json                   # Development logging overrides
│
├── Properties/
│   └── launchSettings.json                        # Local Kestrel / IIS Express launch profiles & ports
│
├── Data/
│   └── WordsService.cs                            # 🧠 Game state, MAX_WORDS2 = 6, shuffling & validation
│
├── Pages/
│   ├── _Host.cshtml                               # Root HTML host page & _framework/blazor.server.js
│   ├── Index.razor                                # 🎮 Active game UI (route: /)
│   └── MAIN.razor                                 # 📝 Older / draft version of Index.razor (route: /ma)
│
└── wwwroot/
    ├── css/
    │   ├── Guessing_game.css                      # Active game stylesheet (note uppercase 'G')
    │   ├── site.css                               # Default Blazor Server styling & error UI
    │   └── StyleSheet.css                         # Unused stylesheet file
    └── images/
        ├── myimage (2).jpg                        # 🖼️ Active image (64.7 KB) shown in Index & MAIN
        ├── background1.jpg                        # Unused background image
        ├── background2.jpg                        # Unused background image
        └── background3.jpg                        # Unused background image (~739 KB combined w/ 1 & 2)
```

<details>
<summary><b>📋 Click to expand: Key File Responsibility Matrix</b></summary>

| Layer | File | Core Responsibility |
| :--- | :--- | :--- |
| ![Config](https://img.shields.io/badge/Config-475569?style=flat-square) | `Program.cs` | Configures Razor Pages, Blazor Server, and registers `WordsService` as a `Singleton` (contains a Hebrew comment with broken encoding). |
| ![Logic](https://img.shields.io/badge/Service-F59E0B?style=flat-square) | `Data/WordsService.cs` | Holds the word array (`MAX_WORDS2 = 6`), player state, shuffling logic, and order-verification checks. |
| ![UI](https://img.shields.io/badge/Page-BE185D?style=flat-square) | `Pages/Index.razor` | Primary playable page (`/`): word length selection, add/remove, move up/down, `limitmoves`, `limits_trys_lost()`, `RotateQueen`, and `WidthGrow`. |
| ![Draft](https://img.shields.io/badge/Draft-64748B?style=flat-square) | `Pages/MAIN.razor` | Legacy/draft copy of `Index.razor` served at `/ma`. |
| ![Style](https://img.shields.io/badge/CSS-0284C7?style=flat-square) | `wwwroot/css/Guessing_game.css` | Primary stylesheet for the game UI (referenced in lowercase as `css/guessing_game.css`). |
| ![Style](https://img.shields.io/badge/CSS-64748B?style=flat-square) | `wwwroot/css/StyleSheet.css` | Present in `wwwroot/css/` but not linked by any Razor page. |
| ![Asset](https://img.shields.io/badge/Image-10B981?style=flat-square) | `wwwroot/images/myimage (2).jpg` | Only image actively rendered (64.7 KB) — displayed on both `Index.razor` and `MAIN.razor`. |

</details>

---

<a id="assets"></a>
## 🎨 Routes, Assets & Styling Breakdown

### Page Routes

| Route | Component | Status | Notes |
| :---: | :--- | :---: | :--- |
| `/` | `Pages/Index.razor` | ✅ Active | Primary game interface with full controls and move/try tracking. |
| `/ma` | `Pages/MAIN.razor` | ⚠️ Draft | Older/draft version of `Index.razor` retained in the repo. |

### Static Assets (`wwwroot/images/` & `wwwroot/css/`)

| File | Size | Status | Usage |
| :--- | :---: | :---: | :--- |
| `wwwroot/images/myimage (2).jpg` | `64.7 KB` | ✅ Linked | Rendered on both `Index.razor` and `MAIN.razor`. |
| `wwwroot/images/background1.jpg` | — | 🗑️ Unused | Not referenced in Razor or CSS (~739 KB total across all 3). |
| `wwwroot/images/background2.jpg` | — | 🗑️ Unused | Not referenced in Razor or CSS. |
| `wwwroot/images/background3.jpg` | — | 🗑️ Unused | Not referenced in Razor or CSS. |
| `wwwroot/css/Guessing_game.css` | — | ✅ Linked | Referenced as `css/guessing_game.css` (case mismatch on Linux). |
| `wwwroot/css/site.css` | — | ✅ Linked | Standard Blazor Server base stylesheet. |
| `wwwroot/css/StyleSheet.css` | — | 🗑️ Unused | Not linked anywhere in the project. |

---

<a id="quick-start"></a>
## 🚀 Quick Start

### Prerequisites
- **.NET 7.0 SDK** (`net7.0` target framework)
- **Visual Studio 2022** *(optional — recommended on Windows)* or **.NET CLI**
- Trusted local HTTPS dev certificate: `dotnet dev-certs https --trust` *(first run only)*

> [!IMPORTANT]
> This is a **single-project app** with no database or external API dependency. The exact localhost HTTPS/HTTP ports are defined in `Properties/launchSettings.json` and printed directly in your terminal when launching.

### Option A — Visual Studio 2022
1. Open **`BlazorApp_arrangement_words.sln`**.
2. Select the **`https`** (or `IIS Express`) launch profile.
3. Press <kbd>F5</kbd> (or <kbd>Ctrl</kbd>+<kbd>F5</kbd>) to build and launch in your browser.

### Option B — Command Line

```bash
# 1️⃣ Clone the repository
git clone [https://github.com/Emanuelbinyamin/BlazorApp_arrangement_words.git](https://github.com/Emanuelbinyamin/BlazorApp_arrangement_words.git)
cd BlazorApp_arrangement_words

# 2️⃣ Run the Blazor Server app (check terminal output for the localhost URL)
dotnet run --launch-profile https
```

---

<a id="notes"></a>
## 🛠️ Known Limitations & Cleanup Checklist

> [!WARNING]
> This is an **educational / portfolio project** preserved in its original implementation. Keep these known items in mind if running on Linux or extending the codebase.

| Area | Severity | Details |
| :--- | :---: | :--- |
| **`limitmoves` Cast Precedence** | 🔴 Logic Bug | `limitmoves = (int)1.5 * WordsService.Words.Length;` casts `1.5` to `1` before multiplying, yielding `Words.Length` instead of `(int)(1.5 * WordsService.Words.Length)`. |
| **Loss Condition Mismatch** | 🔴 Logic Bug | The page heading checks `countTrys > 2`, while `limits_trys_lost()` (triggered via `onmouseover`) flags a loss on `countTrys >= 2 \|\| countmoves >= limitmoves`. |
| **Blocking Recursive Animations** | 🟠 Stability | `RotateQueen` and `WidthGrow` use `Thread.Sleep` paired with infinite recursion, which can tie up threads and hurt responsiveness. |
| **Shared `Singleton` Game State** | 🟠 Design | `Program.cs` registers `WordsService` as a `Singleton` (with a Hebrew comment in broken encoding). In multi-user deployments, every connected player shares the exact same game state — `Scoped` is preferred per session/circuit. |
| **CSS Case Sensitivity** | 🟠 Linux | References `css/guessing_game.css` (lowercase) while the actual file is `wwwroot/css/Guessing_game.css`. Works on Windows, fails with 404 on Linux/macOS hosts. |
| **Unused Draft & Assets** | 🟡 Cleanup | `Pages/MAIN.razor` (`/ma`) is an older draft of `Index.razor`; `wwwroot/css/StyleSheet.css` is unlinked; `background1.jpg`, `background2.jpg`, and `background3.jpg` (~739 KB total) are unused. |
| **Public Media Check** | 🟡 Review | Confirm `wwwroot/images/myimage (2).jpg` (64.7 KB) is appropriate for public repository display. |

---

## 🗺️ Possible Future Upgrades

- [ ] Fix **`limitmoves`** parentheses to `(int)(1.5 * WordsService.Words.Length)`
- [ ] Unify the **win/loss threshold** into a single property and stop relying on `onmouseover` for state checks
- [ ] Switch `WordsService` from **`Singleton`** to **`Scoped`** so each browser session has its own game
- [ ] Replace `Thread.Sleep` + infinite recursion in `RotateQueen` / `WidthGrow` with **CSS `@keyframes` animations**
- [ ] Fix **`Guessing_game.css`** casing, fix the comment encoding in `Program.cs`, and remove `MAIN.razor`, `StyleSheet.css`, and unused background images

---

<div align="center">

### 👨‍💻 Built by **Emanuel Binyamin**

<a href="https://github.com/Emanuelbinyamin"><img src="https://img.shields.io/badge/GitHub-Emanuelbinyamin-181717?style=for-the-badge&logo=github&logoColor=white" alt="GitHub" /></a>
<a href="https://github.com/Emanuelbinyamin/BlazorApp_arrangement_words"><img src="https://img.shields.io/badge/Source-BlazorApp__arrangement__words-BE185D?style=for-the-badge&logo=github&logoColor=white" alt="Repository" /></a>

<br /><br />

<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&height=115&section=footer&color=0:f59e0b,50:be185d,100:0f172a&animation=fadeIn" alt="Footer Banner" />

</div>
