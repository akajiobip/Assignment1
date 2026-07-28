using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Assignment1.Models;

namespace Assignment1.Services;

public class PostService(HttpClient httpClient) : IPostService
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<IReadOnlyList<Post>> GetAllPostsAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync("posts", cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var posts = await response.Content.ReadFromJsonAsync<List<Post>>(cancellationToken);
        return posts ?? [];
    }

    public async Task<Post?> GetPostByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"posts/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await EnsureSuccessOrThrowAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<Post>(cancellationToken);
    }

    public async Task<IReadOnlyList<Post>> GetPostsByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"posts?userId={userId}", cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var posts = await response.Content.ReadFromJsonAsync<List<Post>>(cancellationToken);
        return posts ?? [];
    }

    public async Task<Post> CreatePostAsync(CreatePostRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("posts", request, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var post = await response.Content.ReadFromJsonAsync<Post>(cancellationToken);
        return post ?? throw new InvalidOperationException("The external API returned an empty response.");
    }

    public async Task<Post> ReplacePostAsync(int id, ReplacePostRequest request, CancellationToken cancellationToken = default)
    {
        var post = new Post
        {
            Id = id,
            UserId = request.UserId,
            Title = request.Title,
            Body = request.Body
        };

        var response = await _httpClient.PutAsJsonAsync($"posts/{id}", post, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var updatedPost = await response.Content.ReadFromJsonAsync<Post>(cancellationToken);
        return updatedPost ?? throw new InvalidOperationException("The external API returned an empty response.");
    }

    public async Task<Post> PartiallyUpdatePostAsync(int id, PatchPostRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PatchAsJsonAsync($"posts/{id}", request, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        using var document = JsonDocument.Parse(content);
        var root = document.RootElement;

        return new Post
        {
            Id = root.TryGetProperty("id", out var idProperty) && idProperty.ValueKind == JsonValueKind.Number
                ? idProperty.GetInt32()
                : id,
            UserId = root.TryGetProperty("userId", out var userIdProperty) && userIdProperty.ValueKind == JsonValueKind.Number
                ? userIdProperty.GetInt32()
                : 0,
            Title = root.TryGetProperty("title", out var titleProperty) && titleProperty.ValueKind == JsonValueKind.String
                ? titleProperty.GetString() ?? string.Empty
                : string.Empty,
            Body = root.TryGetProperty("body", out var bodyProperty) && bodyProperty.ValueKind == JsonValueKind.String
                ? bodyProperty.GetString() ?? string.Empty
                : string.Empty
        };
    }

    public async Task DeletePostAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.DeleteAsync($"posts/{id}", cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    private static async Task EnsureSuccessOrThrowAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new HttpRequestException(
            $"External API request failed with status {(int)response.StatusCode} ({response.StatusCode}). {body}");
    }
}
