# User Story

## Title

Manage Brazil's Starting Eleven

## Informal Story

As a football coach, I want to log in and manage Brazil's starting eleven by placing player cards on a tactical field, so that I can create, edit, delete, and position players while the application automatically derives each player's role and the team's formation from their field coordinates.

## Persona

The user is the coach of a default team named `Brazil`. The coach is responsible for maintaining the starting lineup and deciding where each player should be placed on the pitch.

## Acceptance Criteria

- The coach can register and log in with an email and password.
- The application stores the coach user in the data store with a hashed password.
- Anyone can read the latest confirmed lineup through `GET /api/team/public` without logging in.
- The coach must log in to access protected user and team management endpoints.
- The coach can create, read, update, and delete players.
- The team can have no more than 11 active players.
- Each player has a unique identifier, name, age, pitch coordinates, and a derived football position.
- The default team name is `Brazil`.
- The backend derives each player's position from normalized pitch coordinates.
- The backend calculates the tactical formation dynamically from the current player positions.
- The frontend shows a responsive football pitch with draggable player cards.
- Dropping a card on the pitch updates the player's coordinates, derived position, and team formation with optimistic UI feedback.
- The coach can confirm the current 11-player lineup and publish it as the latest public team configuration.

## Business Rules

- A player name is required and must not be blank.
- A player age must be realistic for a football player.
- Player coordinates are normalized percentages from `0` to `100`, with `0` at the north (attack) and `100` at the south (defense).
- A team cannot contain more than 11 players.
- Position assignment is based on pitch zones from south to north:
  - Southern defensive small area: goalkeeper.
  - Southern defensive area: center backs.
  - Southern defensive side areas: left back or right back.
  - Near midfield center: defensive midfielder.
  - Midfield side areas: left midfielder or right midfielder.
  - Between midfield and attack: attacking midfielder.
  - Northern offensive area: forwards.
- Formation is calculated from non-goalkeeper outfield lines, such as `4-4-2`, `4-3-3`, `5-4-1`, or `3-4-3`.
- Confirmed lineups are stored as snapshots and exposed publicly in compact formation format, such as `442`, `433`, or `343`.
- Only the most recent confirmed lineup is returned by the public endpoint.
- Team confirmation requires exactly 11 players.

## Demo Scenario

1. The coach logs in with seeded demo credentials.
2. The coach views the default `Brazil` team on the pitch.
3. The coach creates or edits player cards with name and age.
4. The coach drags cards around the pitch.
5. The application updates positions and shows the current tactical formation.
6. The coach confirms the lineup when the starting eleven is ready.
7. The public endpoint returns the latest confirmed formation and player list.
8. The coach deletes a player when the player should no longer be in the starting eleven.
