# BigBangTheoryGame

Rock, Paper, Scissors, Lizard, Spock — as seen on The Big Bang Theory.

A full-stack implementation with an ASP.NET Core REST API and a Next.js portal. The five choices are arranged as a pentagon in the UI, matching the classic RPSLS diagram.

---

## Tech stack

| Layer | Technology |
|---|---|
| API | ASP.NET Core (.NET 10), EF Core 10, Dapper, SQLite (in-memory) |
| Portal | Next.js 16, React 19, TypeScript, Tailwind CSS 4 |
| Tests | xUnit, Moq, EF Core InMemory |

---

## Prerequisites

| Tool | Version |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0+ |
| [Node.js](https://nodejs.org) | 18+ (includes npm) |
| [Docker](https://www.docker.com/) | Any recent version *(optional — API only)* |

---

## Quickstart

You need two terminals running at the same time.

**Terminal 1 — API**

```bash
cd BigBangTheoryGame.Api
dotnet run
```

The API starts at `http://localhost:5000`.
Swagger UI is available at `http://localhost:5000/swagger`.

**Terminal 2 — Portal**

```bash
cd bigbangtheorygame-portal
npm install
npm run dev
```

Open `http://localhost:3000` in your browser.

> The portal reads the API base URL from `bigbangtheorygame-portal/.env.local`.
> The default value is `http://localhost:5000`. Update it if you change the API port.

---

## Running with Docker (API only)

```bash
docker build -t bigbangtheorygame .
docker run -p 5000:8080 bigbangtheorygame
```

The container exposes port `8080` internally; the command above maps it to `5000` on your machine.

---

## Running tests

```bash
cd BigBangTheoryGame.Tests
dotnet test
```

42 tests covering game logic (all win/lose/tie combinations), scoreboard behaviour, and the random number service fallback.

---

## API reference

### Game

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/choices` | Returns all five choices |
| `GET` | `/choice` | Returns a single random computer choice |
| `POST` | `/play` | Plays a round and records the result |

**POST /play** — request body:

```json
{
  "player": 1,
  "playerId": "alice"
}
```

`player` must be an integer from 1 to 5 (see choice IDs below).
`playerId` is optional. When provided, results can be filtered on the scoreboard.

**POST /play** — response:

```json
{
  "results": "win",
  "player": 1,
  "computer": 3
}
```

`results` is one of `"win"`, `"lose"`, or `"tie"`.

---

### Scoreboard

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/scoreboard` | Last 10 results across all players |
| `GET` | `/scoreboard?playerId={id}` | Last 10 results for a specific player |
| `GET` | `/scoreboard/stats` | Aggregate win/loss/tie stats per choice (Dapper report) |
| `DELETE` | `/scoreboard` | Clears all results |

**GET /scoreboard/stats** — response:

```json
[
  {
    "choiceId": 1,
    "timesChosen": 5,
    "wins": 3,
    "losses": 1,
    "ties": 1
  }
]
```

Results are ordered by `timesChosen` descending. Only choices that have been played at least once appear.

---

## Choice IDs

| ID | Name |
|----|------|
| 1 | Rock |
| 2 | Paper |
| 3 | Scissors |
| 4 | Lizard |
| 5 | Spock |

---

## Environment variables

### Portal (`bigbangtheorygame-portal/.env.local`)

| Variable | Default | Description |
|---|---|---|
| `NEXT_PUBLIC_API_URL` | `http://localhost:5000` | Base URL of the API |

---

## Project structure

```
BigBangTheoryGame.Api/
  Controllers/          — GameController, ScoreboardController
  Middleware/           — GlobalExceptionMiddleware
  Models/               — PlayRequest
  Services/             — GameService, RandomNumberService

BigBangTheoryGame.Infrastructure/
  Data/                 — GameDbContext (EF Core, SQLite in-memory)
  Models/               — ScoreEntry, ChoiceStatDto
  Services/
    Interfaces/         — IScoreboardService, IReportService
    ScoreboardService   — EF Core (CRUD)
    ReportService       — Dapper (aggregate queries)
  Settings/             — ExternalServicesOptions

BigBangTheoryGame.Tests/
  GameServiceTests        — win/lose/tie logic
  ScoreboardServiceTests  — record, retrieve, trim, reset
  RandomNumberServiceTests — fallback behaviour

bigbangtheorygame-portal/
  app/
    components/         — PentagonChoices, ChoiceButton, RoundResult,
                          Scoreboard, StatsPanel, PlayerNameForm
    models/             — Choice, PlayResult, ScoreEntry, ChoiceStat
    services/           — gameService.ts (all API calls)
    page.tsx            — main game page
```

---

## Architecture notes

### Data access

EF Core handles all writes. Dapper is used exclusively for the `GET /scoreboard/stats` reporting endpoint, where a raw aggregation query is more expressive than building it through LINQ.

Both share the same **in-memory SQLite database** (shared-cache mode). A single keep-alive connection holds the database open for the process lifetime; EF Core and Dapper open their own short-lived connections on top of it. No files are written to disk — the database is recreated fresh each time the API starts.

### Random number service

The computer's choice is driven by an external random number service (`https://codechallenge.boohma.com/random`). If that service is unavailable, the API transparently falls back to `Random.Shared` so the game always works.

### Pentagon layout

The five choices are positioned at the vertices of a regular pentagon (Scissors at the top, then clockwise: Spock → Paper → Rock → Lizard). An SVG layer beneath the buttons draws all ten "beats" connections, forming the classic RPSLS pentagram.

---

## Testing with the legacy challenge UI

You can also drive the API through the reference frontend from the original challenge spec. Paste `http://localhost:5000` into:
[https://codechallenge.boohma.com/](https://codechallenge.boohma.com/)

---

## What I'd improve given more time

- **Persistent storage.** Swapping in-memory SQLite for a real SQL Server or PostgreSQL instance is a one-line change in `Program.cs` (`UseSqlServer` / `UseNpgsql` + a connection string). The EF Core schema and all Dapper queries are already SQL-compatible.

- **Auth on the reset endpoint.** `DELETE /scoreboard` is currently open. An API key check on that route would be the minimum viable protection.

- **Integration tests.** The unit tests cover the service layer well but there are no tests that spin up the full HTTP pipeline. `WebApplicationFactory<Program>` would cover routing, middleware, and serialisation in one pass.

- **docker-compose.** A single `docker-compose up` to start both the API and the portal would make handoff and demoing easier.

- **Pagination on the scoreboard.** The current hard limit of 10 entries is fine for a demo but a proper `page` / `pageSize` query parameter would be needed in production.

---

## Game rules

| Choice | Beats |
|--------|-------|
| Rock | Scissors, Lizard |
| Paper | Rock, Spock |
| Scissors | Paper, Lizard |
| Lizard | Paper, Spock |
| Spock | Rock, Scissors |

Full rules: [http://www.samkass.com/theories/RPSSL.html](http://www.samkass.com/theories/RPSSL.html)

---

## Credits

- Game rules: [Sam Kass](http://www.samkass.com/theories/RPSSL.html)
- Random number endpoint: [codechallenge.boohma.com](https://codechallenge.boohma.com/)
