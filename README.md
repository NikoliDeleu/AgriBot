\# AgriBot — AI-Powered Agricultural Advisory Platform



> Bachelor's thesis project · Technical University of Moldova · Information Technology



AgriBot helps small and medium farmers make data-driven decisions — what to plant, when, and where — by combining an NLP chatbot, a crop-recommendation engine, and live environmental data (weather, soil, geolocation) into a single advisory platform.



\## What it does



\- \*\*Conversational AI advisor\*\* — farmers ask questions in natural language and get recommendations tailored to their crops, budget, and location

\- \*\*Crop recommendation engine\*\* — suggests strategies based on climate data, soil characteristics, user goals, and available budget

\- \*\*Offline-capable AI\*\* — runs a local LLM (Llama 3.2 via Ollama) instead of depending on a cloud API, so the advisory chatbot keeps working without an internet connection

\- \*\*Live external data integrations\*\* — OpenWeatherMap (weather), SoilGrids (soil), Mapbox (geolocation/mapping)

\- \*\*Notifications\*\* — SendGrid (email) and Telegram alerts for time-sensitive recommendations

\- \*\*Authentication \& user profiles\*\* — JWT-based auth, role management, user history



\## Architecture

Angular (frontend)  ─▶  .NET Web API (backend)  ─▶  NLP layer ─▶ ML recommendation engine



│



▼



SQL Server (persistence)



│



┌─────────────────┼─────────────────┐



OpenWeatherMap      SoilGrids          Ollama (local LLM)

A layered, modular architecture: the frontend handles UI/UX and chatbot interaction, the backend orchestrates requests and security, an NLP layer extracts intent and entities from user messages, and an ML engine turns environmental + user data into a recommendation.



\## Tech stack



| Layer | Technology |

|---|---|

| Frontend | Angular |

| Backend | .NET Web API (C#) |

| Database | Microsoft SQL Server (EF Core) |

| AI / LLM | Ollama (Llama 3.2) — local inference |

| External APIs | OpenWeatherMap · SoilGrids · Mapbox · SendGrid · Telegram Bot API |



\## Running locally



1\. Set up the database connection string and the JWT secret key (see `appsettings.json` — use environment variables or .NET User Secrets, do \*\*not\*\* commit real values)

2\. Apply migrations with EF Core: `dotnet ef database update`

3\. Run the API: `dotnet run` (from `AgriBot.API/`)

4\. Install frontend dependencies and run the dev server:

cd AngularAgriBot



npm install



ng serve



5\. Open `http://localhost:4200`



> \*\*Note on secrets:\*\* API keys for SendGrid, Telegram, OpenWeatherMap, and Mapbox are read from a local `secrets/` folder, which is git-ignored. You'll need your own keys to run the notification and mapping features end-to-end.



\## Author



\*\*Nicoleta Deleu\*\* — \[LinkedIn](https://www.linkedin.com/in/nicoleta-deleu-420b77326/) · \[GitHub](https://github.com/NikoliDeleu)

