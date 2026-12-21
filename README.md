# SimpleStore

SimpleStore is a small full-stack sample project: an ASP.NET Core REST API backed by SQLite, with a React and TypeScript frontend.

## How the API and frontend work together

1. The React app calls API helpers in `SimpleStore.React/src/clients/ProductsClient.ts`.
2. Requests use the `/api` prefix, for example `GET /api/products`.
3. During development, Vite forwards `/api` requests to `http://localhost:5185` and removes the prefix. The API receives `GET /products`.
4. The API reads or writes data through Entity Framework Core and SQLite, then returns JSON.
5. React uses the JSON response to render the product list.

The current page displays products. The client also contains helpers for creating, updating, and deleting products, and for reading tags.

## Run locally

You need the .NET 10 SDK and Node.js with npm installed.

Start the API from the repository root:

```powershell
dotnet run --project .\SimpleStore.Api\SimpleStore.Api.csproj
```

In another terminal, start the frontend:

```powershell
cd .\SimpleStore.React
npm install
npm run dev
```

Open the local address printed by Vite. The API applies database migrations on startup and seeds sample tags when the tag table is empty.

## REST API

The API base URL is `http://localhost:5185`. The frontend accesses these routes through the `/api` Vite proxy.

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/products` | List products with their tag names |
| `GET` | `/products/{id}` | Get a product by ID |
| `POST` | `/products` | Create a product |
| `PUT` | `/products/{id}` | Replace a product's details |
| `DELETE` | `/products/{id}` | Delete a product |
| `GET` | `/tags` | List tags |
| `GET` | `/tags/{id}` | Get a tag by ID |

Example request to create a product:

```http
POST http://localhost:5185/products
Content-Type: application/json

{
  "name": "Example product",
  "price": 10,
  "tagId": 1,
  "releaseDate": "2024-04-25"
}
```

Product list items contain `id`, `name`, `price`, `tag`, and `releaseDate`. A product detail contains `id`, `name`, `price`, `tagId`, and `releaseDate`.

The API's sample requests are also in [`SimpleStore.Api/products.http`](./SimpleStore.Api/products.http).
