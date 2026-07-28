# Public Posts API Gateway

ASP.NET Core Web API that acts as a gateway to the [JSONPlaceholder](https://jsonplaceholder.typicode.com) posts API.

## Setup

1. Open `Assignment1.slnx` in Visual Studio or run the project from the `Assignment1` folder.
2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```
3. Run the API:
   ```bash
   dotnet run --project Assignment1
   ```
4. Open the OpenAPI document at `http://localhost:5256/openapi/v1.json` while running in Development mode, or use the included `Assignment1.http` file.

The external API base URL is configured in `appsettings.json`:

```json
"ExternalApis": {
  "JsonPlaceholder": "https://jsonplaceholder.typicode.com/"
}
```

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/posts` | Get all posts |
| GET | `/api/posts/{id}` | Get one post by ID |
| GET | `/api/posts/user/{userId}` | Get posts for a user |
| POST | `/api/posts` | Create a post |
| PUT | `/api/posts/{id}` | Replace a post |
| PATCH | `/api/posts/{id}` | Partially update a post |
| DELETE | `/api/posts/{id}` | Delete a post |

## Testing

Use Swagger, Postman, Bruno, or the included `Assignment1.http` file to test all endpoints.

Required test cases covered in `Assignment1.http`:

1. Get all posts
2. Get post 5
3. Get posts for user 3
4. Create a post
5. Replace a post
6. Change only a post title
7. Delete a post
8. Request a post using an invalid ID
9. Submit an invalid POST body

## PUT vs PATCH

**PUT** replaces the entire resource. When updating a post with PUT, the client must send all editable fields (`userId`, `title`, and `body`). The gateway forwards the complete object to JSONPlaceholder, so any omitted field would be treated as missing rather than unchanged.

**PATCH** updates only the fields included in the request body. For example, sending `{ "title": "Only the title was changed" }` changes just the title and leaves the other properties untouched on the external API side. PATCH is appropriate for small, targeted changes; PUT is appropriate when the client intends to replace the whole post.

## AI Assistance

The following portions were assisted by Cursor:

- `Post`, request, and patch model classes
- `IPostService` interface and `PostService` HttpClient implementation
- `PostsController` with validation and status code handling
- `Program.cs` dependency injection and Swagger setup
- `Assignment1.http` test requests
- This README
