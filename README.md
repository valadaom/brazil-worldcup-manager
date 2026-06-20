# Football Team Manager

Football Team Manager is a full-stack technical interview project built with .NET, ASP.NET Core Web API, SQLite, and React. The app lets a football coach manage Brazil's starting eleven through authenticated API endpoints and a responsive drag-and-drop pitch UI.

The project is driven by the user story in [USER_STORY.md](USER_STORY.md).

## Documentation

- [USER_STORY.md](USER_STORY.md) — informal story, acceptance criteria, and business rules
- [GENAI.md](GENAI.md) — user prompts (English) from the Cursor development session

## Technical Goals

- Clean Architecture with Domain, Application, Infrastructure, and API layers.
- Test-Driven Development for domain rules, application services, repositories, and API endpoints.
- ASP.NET Core Web API with CRUD endpoints for players.
- Authentication endpoints for user registration, login, and protected access.
- Public confirmed lineup endpoint for the latest published team configuration.
- SQLite data store with handwritten SQL access through `Microsoft.Data.Sqlite`.
- React frontend with player cards, pitch drag/drop, CRUD flows, login, lineup confirmation, and dynamic formation display.

## Restrictions

This project intentionally does not use:

- Entity Framework
- Dapper
- Mediator

## Project Structure

```text
backend/
  FootballTeamManager.sln
  src/
    FootballTeamManager.Domain/
    FootballTeamManager.Application/
    FootballTeamManager.Infrastructure/
    FootballTeamManager.Api/
  tests/
    FootballTeamManager.UnitTests/
    FootballTeamManager.ApiTests/
frontend/
  src/
USER_STORY.md
```

## Demo Credentials

```text
Email: coach@brazil.test
Password: Demo123!
```

## Backend Setup

```bash
cd backend
dotnet restore
dotnet test
dotnet run --project src/FootballTeamManager.Api
```

The API runs at `http://localhost:5101`, creates and seeds the SQLite database on startup, and stores the database under `backend/data/football-team-manager.db` by default.

If you already ran the API before lineup confirmation was added, restart it so the `TeamConfirmations` table is created. To reset seeded data completely, delete `backend/data/football-team-manager.db` and run the API again.

## Frontend Setup

```bash
cd frontend
npm install
npm run dev
```

The frontend expects the API to be running locally at `http://localhost:5101` and proxies `/api` requests to the ASP.NET Core application.

## Pitch Orientation

- North (`y = 0`): attack.
- South (`y = 100`): defense and goalkeeper.
- The coach works on a full-screen pitch with a compact sidebar for team status and actions.

## API Summary

The exercise requires a second auth API alongside the data CRUD API. In this project:

- **Auth API** (`/api/auth/*`): user creation, login, and protected profile access.
- **Data API** (`/api/players`, `/api/team`): authenticated team management.
- **Public data endpoint** (`GET /api/team/public`): non-authorized read access to the latest confirmed lineup only.

### Authentication

- `POST /api/auth/register`: create a user.
- `POST /api/auth/login`: authenticate and receive a JWT.
- `GET /api/auth/me`: protected endpoint.

### Players

- `GET /api/players`: list players.
- `GET /api/players/{id}`: get one player.
- `POST /api/players`: create a player.
- `PUT /api/players/{id}`: update a player.
- `DELETE /api/players/{id}`: delete a player.

### Team

- `GET /api/team`: get Brazil, players, and current formation.
- `POST /api/team/confirm`: protected endpoint that saves the current 11-player lineup as confirmed.
- `GET /api/team/public`: public endpoint that returns the latest confirmed lineup only.

### Public lineup response

```json
{
  "formation": "442",
  "players": [
    {
      "name": "Alisson Becker",
      "position": "Goalkeeper"
    },
    {
      "name": "Marquinhos",
      "position": "CenterBack"
    }
  ]
}
```

If no lineup has been confirmed yet, `GET /api/team/public` returns `404`.

## Demo Flow

1. Log in with the seeded coach credentials.
2. Drag player cards on the pitch to adjust positions.
3. Click `Confirm lineup` when Brazil has exactly 11 players.
4. Call `GET /api/team/public` without authentication to read the published lineup.

## Test Commands

Stop the running API process before running the full backend test suite, otherwise `FootballTeamManager.Api` DLLs may be locked on Windows.

```bash
cd backend
dotnet test

cd ../frontend
npm test
```

## Test Coverage Highlights

- **23 unit tests** for domain position mapping, formation calculation, player rules, team confirmation, and compact formation formatting.
- **10 API integration tests** for register/login, protected `/api/auth/me`, removed `/api/auth/public`, player auth protection, and team confirmation/public lineup flow.
