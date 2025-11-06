# MAUI Fetch & Save Demo

## API used
I used JSONPlaceholder's posts endpoint:
https://jsonplaceholder.typicode.com/posts

## What this app does
- Fetches a list of posts from the public API.
- Saves the posts into a local SQLite database using a Repository pattern.
- Reads all posts back from the database and displays them in the UI.

## How to run
1. Clone the repo.
2. Open the solution in Visual Studio 2022/2023 with .NET MAUI workload installed.
3. Restore NuGet packages (`sqlite-net-pcl`).
4. Build and run on your target (Windows, Android, iOS, or macOS).
5. Open "Fetch and Save Posts" page and click the "Fetch and Save Data" button.

## Files of interest
- `Services/ApiService.cs` — uses `HttpClient` to fetch JSON and deserialize to `Post` objects.
- `Repositories/SqliteRepository.cs` — repository pattern using `sqlite-net-pcl`.
- `Pages/FetchPosts.razor` — UI for the fetch/save/display flow.
- `MauiProgram.cs` — Dependency Injection registration.

## Repository
(put your public GitHub repo URL here)
