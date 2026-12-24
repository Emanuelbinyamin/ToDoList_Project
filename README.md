<div align="center">

<!-- Animated Gradient Wave Header -->
<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&height=220&color=0:0f172a,45:1d4ed8,100:06b6d4&text=ToDoList%20Project&fontColor=ffffff&fontSize=54&fontAlignY=37&desc=.NET%207%20%E2%80%A2%20ASP.NET%20Core%20Web%20API%20%E2%80%A2%20Blazor%20Server%20%E2%80%A2%20Full--Stack%20CRUD&descAlignY=59&descSize=17&animation=fadeIn" alt="ToDoList Project Banner" />

<!-- Animated Typing Subtitle -->
<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=600&size=20&duration=2700&pause=900&color=38BDF8&center=true&vCenter=true&width=760&lines=3-Project+.NET+7+Full-Stack+Task+Manager;RESTful+ASP.NET+Core+Web+API+%2B+Swagger+UI;Interactive+Blazor+Server+UI+%2B+Live+Reorder+Mode;Clean+Separation%3A+Model+%E2%80%A2+API+%E2%80%A2+Frontend" alt="Typing animation" />

<br />

<!-- Primary Tech Stack Badges -->
<img src="https://img.shields.io/badge/.NET-7.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 7.0" />
<img src="https://img.shields.io/badge/C%23-Full--Stack-239120?style=for-the-badge" alt="C#" />
<img src="https://img.shields.io/badge/ASP.NET_Core-Web_API-0284C7?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core Web API" />
<img src="https://img.shields.io/badge/Blazor-Server-5C2D91?style=for-the-badge&logo=blazor&logoColor=white" alt="Blazor Server" />
<img src="https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=111827" alt="Swagger OpenAPI" />
<img src="https://img.shields.io/badge/CSS3-Custom_Styling-1572B6?style=for-the-badge" alt="CSS3" />

<br />

<!-- Compact Project Meta Pills -->
<img src="https://img.shields.io/badge/Solution-3_Projects-6366F1?style=flat-square" alt="3 Projects" />
<img src="https://img.shields.io/badge/API_Routes-8_Endpoints-10B981?style=flat-square" alt="8 Endpoints" />
<img src="https://img.shields.io/badge/Storage-In--Memory_List-F59E0B?style=flat-square" alt="In-Memory Storage" />
<img src="https://img.shields.io/badge/IDE-Visual_Studio_2022-8B5CF6?style=flat-square" alt="Visual Studio 2022" />
<a href="https://github.com/Emanuelbinyamin"><img src="https://img.shields.io/badge/Author-Emanuelbinyamin-0F172A?style=flat-square&logo=github&logoColor=white" alt="GitHub Author" /></a>

<br /><br />

<!-- Quick Navigation Bar -->
<a href="#overview"><img src="https://img.shields.io/badge/✨_Overview-0F172A?style=flat-square" alt="Overview" /></a>
<a href="#architecture"><img src="https://img.shields.io/badge/🏗️_Architecture-1D4ED8?style=flat-square" alt="Architecture" /></a>
<a href="#file-system"><img src="https://img.shields.io/badge/🗂️_File_System-7C3AED?style=flat-square" alt="File System" /></a>
<a href="#api-reference"><img src="https://img.shields.io/badge/📡_API_Reference-059669?style=flat-square" alt="API Reference" /></a>
<a href="#ui-design"><img src="https://img.shields.io/badge/🎨_UI_&_Features-DB2777?style=flat-square" alt="UI and Features" /></a>
<a href="#data-model"><img src="https://img.shields.io/badge/📦_Data_Model-D97706?style=flat-square" alt="Data Model" /></a>
<a href="#quick-start"><img src="https://img.shields.io/badge/🚀_Quick_Start-0284C7?style=flat-square" alt="Quick Start" /></a>
<a href="#notes"><img src="https://img.shields.io/badge/🛠️_Known_Notes-DC2626?style=flat-square" alt="Known Notes" /></a>

</div>

---

<a id="overview"></a>
## ✨ Overview

**ToDoList Project** is a **full-stack task management application built on .NET 7** that separates its data model, backend REST API, and interactive web UI into three clean projects inside one Visual Studio solution. Tasks can be created, edited inline, toggled between **Current** and **Completed** views with automatic timestamps, deleted, and **manually reordered** up or down in a dedicated Edit Mode.

<table>
  <tr>
    <td width="33%" valign="top" align="center">
      <h3>🧠 Shared Model</h3>
      <img src="https://img.shields.io/badge/ToDoLIst.Model-Class_Library-7C3AED?style=flat-square" alt="Model Layer" />
      <p align="left">
        Defines the single source of truth (<code>ToDoItem</code>) shared across both backend and frontend so JSON serialization and types stay 100% aligned.
      </p>
    </td>
    <td width="33%" valign="top" align="center">
      <h3>⚡ REST Web API</h3>
      <img src="https://img.shields.io/badge/To__Do__List.API-net7.0-059669?style=flat-square" alt="API Layer" />
      <p align="left">
        Exposes <b>8 REST endpoints</b> under <code>/api/Todo</code> with interactive <b>Swagger UI</b>, backed by a seeded in-memory <code>List&lt;ToDoItem&gt;</code>.
      </p>
    </td>
    <td width="33%" valign="top" align="center">
      <h3>🖥️ Blazor Server UI</h3>
      <img src="https://img.shields.io/badge/ToDoLIst.Blazor-Interactive_UI-0284C7?style=flat-square" alt="Frontend Layer" />
      <p align="left">
        Single-page dashboard consuming the API via <code>ToDoService</code> (<code>HttpClient</code>) with tabbed filtering, custom CSS checkboxes, animations, and Edit/Reorder mode.
      </p>
    </td>
  </tr>
</table>

> [!NOTE]
> The backend stores tasks in a **static in-memory list** (`List<ToDoItem>`) seeded automatically on startup with 5 sample items (IDs `0`–`4`). No external database setup is required — every restart starts fresh.

---

<a id="architecture"></a>
## 🏗️ Architecture & Interactive Flows

### 1. Color-Coded System Architecture

```mermaid
flowchart TB
    subgraph Client ["🌐 Browser"]
        USER["👤 End User<br/>Web Browser"]
    end

    subgraph Frontend ["🖥️ ToDoLIst.Blazor  •  https://localhost:7103  (http: 5104)"]
        UI["📄 Pages/Index.razor<br/>Current / Completed Tabs<br/>Inline Edit • Reorder Mode • Counters"]
        CSS["🎨 wwwroot/css/<br/>Structure.css • StyleSheet.css • site.css"]
        SVC["🔌 Services/ToDoService.cs<br/>Singleton HttpClient Wrapper<br/>Hardcoded base: localhost:7105/api/ToDo"]
    end

    subgraph Backend ["⚡ To_Do_List.API  •  https://localhost:7105  (http: 5012)"]
        SWAG["📘 Swagger / OpenAPI<br/>/swagger (Development)"]
        CTRL["🧭 Controllers/TodoController.cs<br/>[Route('api/[controller]')]" ]
        MEM[("🗄️ In-Memory Store<br/>static List&lt;ToDoItem&gt;<br/>Seeded IDs 0..4")]
    end

    subgraph Shared ["📦 ToDoLIst.Model  •  Shared Class Library"]
        MODEL["🧩 ToDoItem.cs<br/>Id • Description • Start • End • IsComplete<br/>updatesTIME_itemIsComplete_IF(bool)"]
    end

    USER <-->|"SignalR / DOM"| UI
    CSS -.->|"Styles"| UI
    UI <-->|"DI @inject"| SVC
    SVC <-->|"HTTPS JSON (REST)"| CTRL
    SWAG -.->|"Tests"| CTRL
    CTRL <-->|"CRUD + Swap"| MEM
    MODEL -.->|"ProjectRef"| Frontend
    MODEL -.->|"ProjectRef"| Backend

    classDef userStyle fill:#0c4a6e,stroke:#38bdf8,stroke-width:2px,color:#f8fafc
    classDef uiStyle fill:#2e1065,stroke:#a78bfa,stroke-width:2px,color:#f8fafc
    classDef svcStyle fill:#172554,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    classDef apiStyle fill:#064e3b,stroke:#34d399,stroke-width:2px,color:#f8fafc
    classDef dbStyle fill:#451a03,stroke:#fbbf24,stroke-width:2px,color:#f8fafc
    classDef modelStyle fill:#500724,stroke:#f472b6,stroke-width:2px,color:#f8fafc

    class USER userStyle
    class UI,CSS uiStyle
    class SVC svcStyle
    class CTRL,SWAG apiStyle
    class MEM dbStyle
    class MODEL modelStyle
```

### 2. Full Request Lifecycle (`Create` • `Complete` • `Reorder` • `Delete`)

```mermaid
sequenceDiagram
    autonumber
    actor U as 👤 User
    participant B as 📄 Index.razor
    participant S as 🔌 ToDoService
    participant A as 🧭 TodoController
    participant L as 🗄️ static List

    rect rgba(59, 130, 246, 0.14)
        Note over U,L: 🟢 Initial Load
        B->>S: Read()
        S->>A: GET /api/Todo
        A->>L: Read items (seeded 0..4)
        A-->>S: 200 OK JSON array
        S-->>B: List&lt;ToDoItem&gt;
        B->>B: count_asAdjust()
    end

    rect rgba(245, 158, 11, 0.14)
        Note over U,L: 🟡 Add Task
        U->>B: Type text + click Add
        B->>S: Create(description)
        S->>A: POST /api/Todo  ("text")
        A->>L: items.Add(new ToDoItem(items.Count, text))
        B->>S: Read() refresh list & counters
    end

    rect rgba(16, 185, 129, 0.14)
        Note over U,L: 🔵 Toggle Completion
        U->>B: Click checkbox
        B->>S: SetCompleted(id, isComplete)
        S->>A: PUT /api/Todo/SetCompleted/{id}
        A->>L: updatesTIME_itemIsComplete_IF(bool)
    end

    rect rgba(168, 85, 247, 0.14)
        Note over U,L: 🟣 Edit / Reorder Mode
        U->>B: Click Edit → select row → Up / Down
        B->>S: MoveUp(id) / MoveDown(id)
        S->>A: PUT /api/Todo/MoveUp|MoveDown/{id}
        A->>L: Swap items[i] with neighbor
        B->>S: Read() refresh order
    end

    rect rgba(239, 68, 68, 0.14)
        Note over U,L: 🔴 Delete Task
        U->>B: Click 🗑️
        B->>S: Delete(id)
        S->>A: DELETE /api/Todo/{id}
        A->>L: Remove item & re-index remaining IDs
        B->>S: Read() refresh list & counters
    end
```

### 3. UI Mode & Navigation State Machine

```mermaid
stateDiagram-v2
    [*] --> Loading : OnInitializedAsync()
    Loading --> CurrentTab : items loaded

    state CurrentTab : 📋 Current Tasks (Pending)
    state CompletedTab : ✅ Completed Tasks
    state UpdateMode : ✏️ Update Selected Task
    state ReorderMode : 🔗 Edit / Reorder Mode

    CurrentTab --> CompletedTab : Click "Completed"
    CompletedTab --> CurrentTab : Click "Current"
    CurrentTab --> UpdateMode : Click pencil ✏️
    UpdateMode --> CurrentTab : Click Update
    CurrentTab --> ReorderMode : Click Edit 🔗
    CompletedTab --> ReorderMode : Click Edit 🔗
    ReorderMode --> CurrentTab : Click Finish ✔️

    classDef load fill:#1e293b,stroke:#94a3b8,color:#f8fafc
    classDef curr fill:#172554,stroke:#60a5fa,color:#f8fafc
    classDef done fill:#064e3b,stroke:#34d399,color:#f8fafc
    classDef edit fill:#3b0764,stroke:#c084fc,color:#f8fafc
    classDef upd  fill:#451a03,stroke:#fbbf24,color:#f8fafc

    class Loading load
    class CurrentTab curr
    class CompletedTab done
    class ReorderMode edit
    class UpdateMode upd
```

---

<a id="file-system"></a>
## 🗂️ Repository File System

> [!TIP]
> Notice the **exact folder casing** (`ToDoLIst` with capital **`I`**, and `To_Do_List.API` with underscores). The Visual Studio solution file lives inside `To_Do_List.API/` rather than the repository root.

```text
ToDoList_Project/                                  # Repository root (26 tracked files incl. README)
├── .gitignore                                     # Excludes .vs/, bin/, obj/, *.user, *.suo, *.mdf, *.ldf
├── README.md                                      # This documentation
│
├── 📦 ToDoLIst.Model/                             # Shared class library (net7.0)
│   ├── ToDoLIst.Model.csproj                      # Library project configuration
│   ├── ToDoItem.cs                                # Task entity + completion timestamp logic
│   └── Class1.cs                                  # Unused empty template file
│
├── ⚡ To_Do_List.API/                              # ASP.NET Core Web API (net7.0)
│   ├── Web_API_ToDoList_Emanuel.sln               # ⭐ Visual Studio Solution (links all 3 projects)
│   ├── To_Do_List.API.csproj                      # OpenApi 7.0.15 & Swashbuckle 6.5.0
│   ├── Program.cs                                 # Controllers, Swagger UI (Dev), HTTPS, Routing
│   ├── appsettings.json                           # Base logging & AllowedHosts
│   ├── appsettings.Development.json               # Development log overrides
│   ├── Properties/
│   │   └── launchSettings.json                    # Ports: https://localhost:7105 | http://localhost:5012
│   └── Controllers/
│       └── TodoController.cs                      # All 8 REST endpoints + static seeded List<ToDoItem>
│
└── 🖥️ ToDoLIst.Blazor/                            # Blazor Server Frontend (net7.0)
    ├── ToDoLIst.Blazor.csproj                     # Web project referencing ToDoLIst.Model
    ├── Program.cs                                 # Registers Blazor Server, HttpClient & Singleton ToDoService
    ├── _Imports.razor                             # Shared Razor @using directives
    ├── App.razor                                  # Client router + NotFound view
    ├── MainLayout.razor                           # Minimal <main>@Body</main> shell
    ├── appsettings.json                           # Base logging & AllowedHosts
    ├── appsettings.Development.json               # DetailedErrors: true
    ├── Properties/
    │   └── launchSettings.json                    # Ports: https://localhost:7103 | http://localhost:5104
    ├── Pages/
    │   ├── _Host.cshtml                           # Root HTML host + _framework/blazor.server.js
    │   └── Index.razor                            # Full single-page UI, state, CRUD & typewriter animation
    ├── Services/
    │   └── ToDoService.cs                         # HttpClient service → https://localhost:7105/api/ToDo
    └── wwwroot/css/
        ├── Structure.css                          # Fixed navbar/footer, floating Edit & counter panels
        ├── StyleSheet.css                         # Task cards, custom checkbox, hover rotations, inputs
        └── site.css                               # Default Blazor error UI banner
```

<details>
<summary><b>📋 Click to expand: Key File Responsibility Matrix</b></summary>

| Layer | File | Core Responsibility |
| :--- | :--- | :--- |
| ![Model](https://img.shields.io/badge/Model-7C3AED?style=flat-square) | `ToDoLIst.Model/ToDoItem.cs` | Task properties (`Id`, `Description`, `Start`, `End`, `IsComplete`) & timestamp helper `updatesTIME_itemIsComplete_IF(bool)`. |
| ![API](https://img.shields.io/badge/API-059669?style=flat-square) | `To_Do_List.API/Controllers/TodoController.cs` | Static `List<ToDoItem>` initialization (`AddItems()`) and 8 REST endpoints under `api/Todo`. |
| ![API](https://img.shields.io/badge/API-059669?style=flat-square) | `To_Do_List.API/Program.cs` | Configures Swagger/OpenAPI middleware, HTTPS redirection, and controller routing. |
| ![Service](https://img.shields.io/badge/Service-2563EB?style=flat-square) | `ToDoLIst.Blazor/Services/ToDoService.cs` | Typed JSON serialization/deserialization via `System.Text.Json` (camelCase) for 7 of the 8 API routes. |
| ![UI](https://img.shields.io/badge/UI-DB2777?style=flat-square) | `ToDoLIst.Blazor/Pages/Index.razor` | Tabs, task list, inline edit/update flow, delete, Edit/Reorder mode, live task counters, looping `"Editing 💖... "` message. |
| ![Style](https://img.shields.io/badge/CSS-0284C7?style=flat-square) | `ToDoLIst.Blazor/wwwroot/css/Structure.css` | Fixed top navigation bar, fixed bottom footer, floating bottom-right Edit button, floating bottom-left count box. |
| ![Style](https://img.shields.io/badge/CSS-0284C7?style=flat-square) | `ToDoLIst.Blazor/wwwroot/css/StyleSheet.css` | Centered 60%-width list cards, custom green checkmark checkbox, `#63d0bf` active highlight, `270°` pencil hover rotation. |

</details>

---

<a id="api-reference"></a>
## 📡 REST API Reference

Base URL: **`https://localhost:7105/api/Todo`** (Swagger UI: **`https://localhost:7105/swagger`**)  
*(ASP.NET Core routing is case-insensitive — `ToDoService.cs` calls `/api/ToDo`.)*

| Method | Route | Request Body | Behavior | Used by `ToDoService` |
| :---: | :--- | :--- | :--- | :---: |
| ![GET](https://img.shields.io/badge/GET-10B981?style=flat-square) | `/api/Todo` | — | Returns all `ToDoItem` entries as JSON array. | ✅ `Read()` |
| ![GET](https://img.shields.io/badge/GET-10B981?style=flat-square) | `/api/Todo/{id}` | — | Returns matching `ToDoItem` or `null`. | ➖ API only |
| ![POST](https://img.shields.io/badge/POST-F59E0B?style=flat-square) | `/api/Todo` | `"Buy milk"` *(JSON string)* | Creates item with `Id = items.Count`, `Start = DateTime.Now`. | ✅ `Create(description)` |
| ![PUT](https://img.shields.io/badge/PUT-3B82F6?style=flat-square) | `/api/Todo/{id}` | `"Updated task"` *(JSON string)* | Updates `Description` of the matching task. | ✅ `Update(id, description)` |
| ![PUT](https://img.shields.io/badge/PUT-3B82F6?style=flat-square) | `/api/Todo/SetCompleted/{id}` | `true` / `false` *(JSON bool)* | Calls `updatesTIME_itemIsComplete_IF(isComplete)`. | ✅ `SetCompleted(id, isComplete)` |
| ![PUT](https://img.shields.io/badge/PUT-3B82F6?style=flat-square) | `/api/Todo/MoveUp/{id}` | *(empty)* | Swaps `items[i]` with `items[i - 1]` when `i == id && i > 0`. | ✅ `MoveUp(id)` |
| ![PUT](https://img.shields.io/badge/PUT-3B82F6?style=flat-square) | `/api/Todo/MoveDown/{id}` | *(empty)* | Swaps `items[i]` with `items[i + 1]` when `i == id`. | ✅ `MoveDown(id)` |
| ![DELETE](https://img.shields.io/badge/DELETE-EF4444?style=flat-square) | `/api/Todo/{id}` | — | Removes task and re-indexes subsequent items' `Id` values. | ✅ `Delete(id)` |

<details>
<summary><b>🧪 Click to expand: Sample <code>curl</code> Commands & JSON Payload</b></summary>

```bash
# 🟢 Fetch all tasks
curl -k https://localhost:7105/api/Todo

# 🟡 Create a task (body MUST be a JSON-quoted string)
curl -k -X POST https://localhost:7105/api/Todo \
  -H "Content-Type: application/json" \
  -d '"Review algorithms notes"'

# 🔵 Mark task #0 as completed
curl -k -X PUT https://localhost:7105/api/Todo/SetCompleted/0 \
  -H "Content-Type: application/json" \
  -d 'true'

# 🔴 Delete task #2
curl -k -X DELETE https://localhost:7105/api/Todo/2
```

**Sample `ToDoItem` JSON Response:**
```json
{
  "id": 0,
  "description": "smile  :)  ",
  "start": "2026-12-25T00:00:00",
  "end": "0001-01-01T00:00:00",
  "isComplete": false
}
```

</details>

---

<a id="ui-design"></a>
## 🎨 UI Features & Visual Theme

| Feature | How It Works |
| :--- | :--- |
| 🗂️ **Current / Completed Tabs** | Fixed top navbar filters tasks client-side by `IsComplete`. The `Completed` tab is disabled while reordering. |
| ➕ **Inline Add & Update Bar** | Input bar sits below pending tasks. Clicking `✏️` loads the task description, highlights the card, and enables **Update**. |
| ✅ **Custom Checkbox & Dates** | CSS-drawn green checkmark (`\2713`), strikethrough description, dynamic **`Added: dd / MM`** vs. **`Finished: dd / MM`** label. |
| 🔄 **Edit / Reorder Mode** | Floating bottom-right **Edit 🔗** toggle switches cards into selection mode with **`up ⬆️` / `down ⬇️`** buttons and a looping typewriter status (`"Editing 💖... "`). |
| 🔢 **Live Task Counter** | Floating bottom-left pill dynamically tracks the count of tasks in the active tab (`Current` or `Completed`). |
| ✨ **Micro-Interactions** | Pencil icon rotates `270°` on hover, floating link icon rotates `180°` on hover, and a loading screen appears while fetching data. |

**App CSS Color Palette (from `Structure.css` & `StyleSheet.css`):**

<p align="left">
  <img src="https://img.shields.io/badge/Navbar-%23333333-333333?style=flat-square" alt="Navbar" />
  <img src="https://img.shields.io/badge/Active_Tab-%23F2F2F2-F2F2F2?style=flat-square&logoColor=black" alt="Active Tab" />
  <img src="https://img.shields.io/badge/Primary_Action-%234CAF50-4CAF50?style=flat-square" alt="Primary Action" />
  <img src="https://img.shields.io/badge/Edit_Border-%2363D0BF-63D0BF?style=flat-square" alt="Edit Border" />
  <img src="https://img.shields.io/badge/Floating_CTA-%233480C0-3480C0?style=flat-square" alt="Floating CTA" />
  <img src="https://img.shields.io/badge/Pending_Badge-RED-EF4444?style=flat-square" alt="Pending" />
  <img src="https://img.shields.io/badge/Footer-%23000000-000000?style=flat-square" alt="Footer" />
</p>

---

<a id="data-model"></a>
## 📦 Data Model (`ToDoItem`)

Defined once in `ToDoLIst.Model/ToDoItem.cs` and referenced by both `To_Do_List.API` and `ToDoLIst.Blazor`:

| Property | Type | Purpose |
| :--- | :---: | :--- |
| `Id` | `int` | Task identifier (assigned from `items.Count` on creation, re-indexed on deletion). |
| `Description` | `string` | Task text displayed on the card and edited inline. |
| `Start` | `DateTime` | Timestamp set to `DateTime.Now` when constructed. |
| `End` | `DateTime` | `DateTime.MinValue` while pending; set to `DateTime.Now` when completed. |
| `IsComplete` | `bool` | Completion flag controlling tab filtering, styling, and date label. |

```csharp
public void updatesTIME_itemIsComplete_IF(bool isComplete)
{
    this.IsComplete = isComplete;
    this.End = isComplete ? DateTime.Now : DateTime.MinValue;
}
```
*(In the actual source file, this uses an explicit `if / else` block with identical logic.)*

---

<a id="quick-start"></a>
## 🚀 Quick Start

### Prerequisites
- **.NET 7.0 SDK** (`net7.0` target across all 3 projects)
- **Visual Studio 2022** *(optional — recommended on Windows)* or **.NET CLI**
- Trusted local HTTPS dev certificate: `dotnet dev-certs https --trust` *(first run only)*

> [!IMPORTANT]
> **`ToDoService.cs` targets `https://localhost:7105/api/ToDo` directly.** Always launch **`To_Do_List.API`** using the **`https`** profile (first or simultaneously with Blazor), otherwise the Blazor page will fail to fetch tasks on load.

### Option A — Visual Studio 2022
1. Open **`To_Do_List.API/Web_API_ToDoList_Emanuel.sln`**.
2. Right-click the solution → **Configure Startup Projects...** → select **Multiple startup projects**.
3. Set both **`To_Do_List.API`** and **`ToDoLIst.Blazor`** to **Start**.
4. Press <kbd>F5</kbd> (or <kbd>Ctrl</kbd>+<kbd>F5</kbd>) using the **`https`** profile.

### Option B — Command Line (2 Terminals)

```bash
# 1️⃣ Clone the repository
git clone [https://github.com/Emanuelbinyamin/ToDoList_Project.git](https://github.com/Emanuelbinyamin/ToDoList_Project.git)
cd ToDoList_Project

# 2️⃣ Terminal 1 — Start the REST API (keep running)
dotnet run --project To_Do_List.API --launch-profile https

# 3️⃣ Terminal 2 — Start the Blazor Server UI
dotnet run --project ToDoLIst.Blazor --launch-profile https
```

### Local Service Endpoints

| Service | HTTPS URL | HTTP URL | IIS Express | Extra |
| :--- | :--- | :--- | :--- | :--- |
| ⚡ **Web API** | `https://localhost:7105` | `http://localhost:5012` | `http://localhost:11468` (SSL `44323`) | Swagger: `/swagger` |
| 🖥️ **Blazor UI** | `https://localhost:7103` | `http://localhost:5104` | `http://localhost:5484` (SSL `44346`) | Main app: `/` |

---

<a id="notes"></a>
## 🛠️ Known Limitations & Cleanup Checklist

> [!WARNING]
> This is an **educational / portfolio project** preserved from its original implementation. Review the items below if running on Linux or extending it for production use.

| Area | Status | Details |
| :--- | :---: | :--- |
| **Persistence** | 🟡 Design | `TodoController` uses an in-memory `static List<ToDoItem>` — all changes reset when the API restarts. |
| **API Base URL** | 🟡 Config | `https://localhost:7105/api/ToDo` is hardcoded in `ToDoService.cs` rather than loaded from `appsettings.json`. |
| **CSS Case Sensitivity** | 🟠 Linux | `Index.razor` references `css/stylesheet.css` and `css/structure.css`, while actual filenames are `StyleSheet.css` and `Structure.css` (works on Windows; 404s on Linux). |
| **Reorder Sync Bug** | 🔴 Logic | `MoveUp`/`MoveDown` compare `i == id` and swap objects without updating `Id`; `Index.razor` then adjusts `id_toMove` by `±1`, causing index/ID drift after the first move. |
| **Checkbox Double Toggle** | 🔴 UI Bug | `<input type="checkbox" @bind="item.IsComplete" @onclick="() => CompleteClick(item)" />` mutates `IsComplete` twice (via `@bind` and manual `!item.IsComplete`). |
| **Seed Data & Cleanup** | 🟡 Polish | `AddItems()` seeds 5 items including ID `3: ".die."` — replace before showcasing. Minor leftovers: unused `ToDoLIst.Model/Class1.cs`, stray `|` after `<title>To-Do-list</title>`, Razor comments `*@ @*` inside `Structure.css`, typo `"uncomlite"`, and parameter name `descriptipon` in `ToDoItem`. |
| **Service Lifetime** | 🟡 DI | `ToDoService` is registered via `AddSingleton` alongside `AddHttpClient()`. Moving to `AddHttpClient<ToDoService>()` is preferred in production Blazor Server apps. |

---

## 🗺️ Possible Future Upgrades

- [ ] Replace the static `List<ToDoItem>` with **Entity Framework Core + SQLite / SQL Server**
- [ ] Move the API base URL into **`appsettings.json`** and switch to **`AddHttpClient<ToDoService>()`**
- [ ] Fix **CSS filename casing**, **checkbox binding**, and **`MoveUp`/`MoveDown` ID synchronization**
- [ ] Add **due dates, priority badges, categories**, and **search/filter bar**
- [ ] Clean up seed data, remove unused `Class1.cs`, and move `.sln` to repository root

---

<div align="center">

### 👨‍💻 Built by **Emanuel Binyamin**

<a href="https://github.com/Emanuelbinyamin"><img src="https://img.shields.io/badge/GitHub-Emanuelbinyamin-181717?style=for-the-badge&logo=github&logoColor=white" alt="GitHub" /></a>
<a href="https://github.com/Emanuelbinyamin/ToDoList_Project"><img src="https://img.shields.io/badge/Source-ToDoList__Project-0284C7?style=for-the-badge&logo=github&logoColor=white" alt="Repository" /></a>

<br /><br />

<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&height=115&section=footer&color=0:06b6d4,50:1d4ed8,100:0f172a&animation=fadeIn" alt="Footer Banner" />

</div>
