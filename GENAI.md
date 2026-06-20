# AI-Assisted Development (GenAI)

Football Team Manager was built with [Cursor](https://cursor.com) in agent mode. This document lists the **user prompts** from the development session, translated into English, in chronological order.

Related documentation: [USER_STORY.md](USER_STORY.md), [README.md](README.md), [.cursor/rules/project-guidelines.mdc](.cursor/rules/project-guidelines.mdc).

---

## User prompts

### 1. Project bootstrap

> In this folder we will initialize a Git repository.
>
> We will build a project from scratch. This is the OVERVIEW:
>
> Project Overview  
> Your task is to develop a simple web application with an API and data layer using .NET C#, ASP.NET MVC, Web API, and a database or data store, while adhering to Clean Architecture principles and using Test-Driven Development (TDD) methodologies.  
> Your development should be driven by an informal user story that you will create, and which should be included in your presentation.  
> The application should allow users to create, read, update, and delete records from the data via the API endpoints. Additionally, you should create a user, login as the user, and ensure that the user information is stored in the data.  
> To showcase your ability to work with modern data storage systems you cannot use Entity Framework, Dapper, or Mediator to complete this assignment.
>
> Add this to the root project documentation in a `.cursor` file that will serve as our guideline.
>
> These are the requirements:
>
> **Backend**
> - **Database:** Create a database or other data storage solution with at least one table/object/container for application data and an additional one for users. The table/object/container should have a unique identifier (primary key) and at least two other fields.
> - **API:** Develop an ASP.NET Web API with endpoints that allow users to perform CRUD operations on the data. Each endpoint should have appropriate HTTP verbs, parameters, and return values. Additionally, a second API should include endpoints for user creation, user login, and authorized and non-authorized endpoints.
> - **Data layer:** Develop a data access layer that interacts with the data and provides the necessary CRUD operations for the API endpoints.
> - **Business logic layer:** Develop a business logic layer that includes all business rules and validation. This layer should be independent of the data layer and the API.
> - **Unit tests:** Write unit tests for all components, including the data access layer, business logic layer, and API endpoints.
>
> **Frontend**
> - Integrate the backend with a frontend framework of your choice (React, Vue, etc.).
> - The frontend should be responsive and user-friendly.
> - Implement CRUD operations associated with the use case.
> - Organize components and state cleanly.
>
> **Submission guidelines**
> - Include a README with setup instructions and any other documentation you deem necessary.
> - The application should have seeded data / credentials for demo purposes.
>
> What will we build?  
> The OVERVIEW asks us to create a user story for the presentation. We will start with the user story and all development will follow it.
>
> In the user story, our application is a **Football Team Manager**.  
> The user is the coach and can create, edit, and delete players.  
> Only starters—exactly **11 players**.  
> Players have basic information: **name** and **age**.  
> The default team name is **Brazil**.
>
> The frontend should look like a **FIFA Ultimate Team lineup**: each player is a **card**.
>
> Business logic: derive each player's **position** from where the card is placed on the pitch map.  
> The frontend renders a pitch map; based on **X and Y coordinates**, the field is split into zones:
> - defensive small area → goalkeeper  
> - defensive area → center backs  
> - defensive wide areas → left and right backs  
> - near midfield → defensive midfielder  
> - midfield wide areas → left or right midfielder  
> - between midfield and attack → attacking midfielder  
> - attacking area → forwards  
>
> Tactical formation (e.g. 4-4-2, 4-3-3, 5-4-1, 3-4-3) is shown **dynamically** from player positions on the map.
>
> Follow all backend requirements.  
> On the frontend, simulate **login** as specified.  
> Use **React**; cards must use **drag and drop** with state control similar to PotionBoard:  
> `C:\potion-brewery-full-stack-challenge\frontend\src\components\PotionBoard.tsx`
>
> Create an execution plan for everything above. Use **English** for variable names and all other text.

### 2. User story file

> Add to the plan a separate **USER_STORY** file at the project root, in Markdown.

### 3. Execute the plan

> Football Team Manager Execution Plan — Implement the plan as specified. Do not edit the plan file. Mark todos as in progress and complete all of them.

### 4. SQLite package version

> To resolve the current warning, update to version **3.50.2**.

### 5. Pitch orientation

> On the frontend, rotate the pitch **180 degrees**, placing the goalkeeper and defensive area in the **south**.  
> This must also be reflected in position mapping on the **backend**.

### 6. Full-screen pitch UI

> Improve the frontend UI.  
> The pitch should take most of the screen; only **Logout** and the sidebar info (e.g. Brazil, 4-4-2, 11/11 players) should appear in the corner beside the pitch.  
> Remove the top header area—the pitch should use that space.  
> Fit the pitch to the **full viewport height** with **no scroll**.

### 7. Add player button

> Add the **Add player** button **above** the **Logout** button.

### 8. Drag-and-drop UX and card size

> The UX feels sluggish because the frontend only updates position after a **200** response from the backend—it feels slow to drag.  
> Cards are too large, take too much space, and sometimes overlap depending on formation. **Shrink them a bit** and replace the **Edit** and **Delete** text with **icons**.

### 9. Team confirmation and public lineup

> Remove the `/auth/public` route—it has no use.  
> Add **confirm team** functionality.  
> Create a **public** route on `TeamController` that returns the current lineup **only when marked as confirmed**.  
> The public route must return the **latest confirmed** team configuration.  
> Return only:  
> - tactical scheme (442, 433, 343, etc.)  
> - player list (**name**, **position**)

### 10. Tests and documentation

> Update unit tests and documentation with the latest changes, if not already done.

### 11. API test organization

> Split the tests inside `ApiFlowTests` into folders that match the tests being run.

### 12. Unit test fakes

> In unit tests we have private classes only for in-memory control—is that the best approach? Should we have a dedicated place for that?

### 13. Extract shared test doubles

> Do that separation.

### 14. Test naming convention

> What is the best naming convention for tests? What pattern should we follow?

### 15. Apply test naming standard

> Update test names as suggested and update `.cursor/rules/project-guidelines.mdc` with the chosen standard.

### 16. GENAI documentation (scope)

> Ignore charts and HTML. Plan **GENAI.md** with the chat history so far, the adjustments we made, and the architecture chosen.

---

## Architecture (summary)

The prompts above led to this structure:

- **Domain** — players, position zones, formation rules (no external dependencies)
- **Application** — services and repository interfaces
- **Infrastructure** — SQLite repositories, JWT, password hashing
- **Api** — `AuthController`, `PlayersController`, `TeamController`
- **Frontend** — React login, pitch drag/drop, CRUD, lineup confirmation
- **Public read** — `GET /api/team/public` (latest confirmed lineup only), not `/api/auth/public`

See [README.md](README.md) for setup, endpoints, and test commands.

Based on the my idealization, AI built the plan for this [USER_STORY.md](USER_STORY.md) approved by me.
Also [README.md](README.md) was built using AI.
