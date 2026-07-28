using Assignment1.Models;

namespace Assignment1.Services;

public interface IPostService
{
    Task<IReadOnlyList<Post>> GetAllPostsAsync(CancellationToken cancellationToken = default);
    Task<Post?> GetPostByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Post>> GetPostsByUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<Post> CreatePostAsync(CreatePostRequest request, CancellationToken cancellationToken = default);
    Task<Post> ReplacePostAsync(int id, ReplacePostRequest request, CancellationToken cancellationToken = default);
    Task<Post> PartiallyUpdatePostAsync(int id, PatchPostRequest request, CancellationToken cancellationToken = default);
    Task DeletePostAsync(int id, CancellationToken cancellationToken = default);
}
