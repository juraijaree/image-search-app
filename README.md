# Image Search

Full-stack image search app. User submits a query to see the top 10 by likes images.

- **Frontend** — Angular 21
- **Backend** — ASP.NET Core (.NET 10) minimal API, SkiaSharp for resizing
- **Orchestration** — Docker Compose

## Run

You'll need an Unsplash API access key.

- Run
```bash
UNSPLASH_ACCESS_KEY=<key-here> docker compose up --build
```

- Open http://localhost:8080.


## Develop locally (without Docker)

- **Run Backend:**
```bash
cd backend/Server
Unsplash__AccessKey=<key-here> dotnet run --project Server/Server.csproj
```

- **Run Frontend:**
```bash
cd frontend
npm install
npm start
```

- Open http://localhost:4200.
