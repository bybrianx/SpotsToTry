# Spots to Try

A personal checklist for coffee shops, restaurants, and trails in the Denver metro area and Colorado Springs.

## Run the starter

Open `SpotsToTry.slnx` in Visual Studio and run the `SpotsToTry` project, or run this from the solution folder with the .NET 10 SDK.

```powershell
dotnet run --project SpotsToTry/SpotsToTry.csproj
```

The project uses Blazor WebAssembly. The home page in `SpotsToTry/Pages/Home.razor` is the starting point for the compact list.

## First version

- Show each spot’s name, city, and visit status. Show the rating when one is available.
- Add quick filters for city, category, and visit status.
- Add a spot by typing its name and city. A category and a Google Maps or Apple Maps link can be added when available.
- Save each spot to Supabase when it’s added. Let a spot be marked visited immediately and rated or given a short note later.
- Leave photos as an optional follow-up.

## Supabase starting point

Start with one `spots` table. Each entry needs an ID, a name, a city, and a visit status that starts as **Want to Try**. Category, maps URL, rating, and visit note can be optional. Use a nullable integer for the rating and constrain any value to 1–5.

For a private list, associate each spot with its signed-in owner and use Row Level Security to restrict access to that owner. Blazor WebAssembly runs in the browser, so use a Supabase publishable key there and keep privileged credentials server-side.

The first end-to-end flow is to add one spot, reload the page, and see it in the list. Then try marking it visited, reloading, and adding a rating later.
