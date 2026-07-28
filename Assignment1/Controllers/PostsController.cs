using Assignment1.Models;
using Assignment1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Assignment1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController(IPostService postService, ILogger<PostsController> logger) : ControllerBase
{
    private readonly IPostService _postService = postService;
    private readonly ILogger<PostsController> _logger = logger;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Post>>> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            var posts = await _postService.GetAllPostsAsync(cancellationToken);
            return Ok(posts);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Failed to retrieve posts from the external API.");
            return StatusCode(StatusCodes.Status502BadGateway, "Unable to reach the external posts API.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while retrieving all posts.");
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Post>> GetById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("Post ID must be greater than zero.");
        }

        try
        {
            var post = await _postService.GetPostByIdAsync(id, cancellationToken);

            if (post is null)
            {
                return NotFound($"Post with ID {id} was not found.");
            }

            return Ok(post);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Failed to retrieve post {PostId} from the external API.", id);
            return StatusCode(StatusCodes.Status502BadGateway, "Unable to reach the external posts API.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while retrieving post {PostId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }

    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<IReadOnlyList<Post>>> GetByUser(int userId, CancellationToken cancellationToken)
    {
        if (userId <= 0)
        {
            return BadRequest("User ID must be greater than zero.");
        }

        try
        {
            var posts = await _postService.GetPostsByUserAsync(userId, cancellationToken);
            return Ok(posts);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Failed to retrieve posts for user {UserId} from the external API.", userId);
            return StatusCode(StatusCodes.Status502BadGateway, "Unable to reach the external posts API.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while retrieving posts for user {UserId}.", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }

    [HttpPost]
    public async Task<ActionResult<Post>> Create([FromBody] CreatePostRequest? request, CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return BadRequest("Request body is required.");
        }

        if (request.UserId <= 0)
        {
            return BadRequest("User ID must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Title is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Body))
        {
            return BadRequest("Body is required.");
        }

        try
        {
            var createdPost = await _postService.CreatePostAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = createdPost.Id }, createdPost);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Failed to create a post through the external API.");
            return StatusCode(StatusCodes.Status502BadGateway, "Unable to reach the external posts API.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while creating a post.");
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Post>> Replace(int id, [FromBody] ReplacePostRequest? request, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("Post ID must be greater than zero.");
        }

        if (request is null)
        {
            return BadRequest("Request body is required.");
        }

        if (request.UserId <= 0)
        {
            return BadRequest("User ID must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Title is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Body))
        {
            return BadRequest("Body is required.");
        }

        try
        {
            var updatedPost = await _postService.ReplacePostAsync(id, request, cancellationToken);
            return Ok(updatedPost);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Failed to replace post {PostId} through the external API.", id);
            return StatusCode(StatusCodes.Status502BadGateway, "Unable to reach the external posts API.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while replacing post {PostId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<Post>> PartiallyUpdate(int id, [FromBody] PatchPostRequest? request, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("Post ID must be greater than zero.");
        }

        if (request is null)
        {
            return BadRequest("Request body is required.");
        }

        if (request.UserId is <= 0)
        {
            return BadRequest("User ID must be greater than zero when provided.");
        }

        if (request.UserId is null && request.Title is null && request.Body is null)
        {
            return BadRequest("At least one property must be provided for a partial update.");
        }

        if (request.Title is not null && string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Title cannot be empty.");
        }

        if (request.Body is not null && string.IsNullOrWhiteSpace(request.Body))
        {
            return BadRequest("Body cannot be empty.");
        }

        try
        {
            var updatedPost = await _postService.PartiallyUpdatePostAsync(id, request, cancellationToken);
            return Ok(updatedPost);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Failed to partially update post {PostId} through the external API.", id);
            return StatusCode(StatusCodes.Status502BadGateway, "Unable to reach the external posts API.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while partially updating post {PostId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("Post ID must be greater than zero.");
        }

        try
        {
            await _postService.DeletePostAsync(id, cancellationToken);
            return NoContent();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Failed to delete post {PostId} through the external API.", id);
            return StatusCode(StatusCodes.Status502BadGateway, "Unable to reach the external posts API.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while deleting post {PostId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }
}
