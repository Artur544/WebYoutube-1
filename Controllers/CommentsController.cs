using Microsoft.AspNetCore.Mvc;
using trabYoutube.Model;
using trabYoutube.Repositories;

namespace WebYoutube.Controllers;

[ApiController]
[Route("api/v1/comments")]
public class CommentsController : ControllerBase
{

    private readonly ILogger<WeatherForecastController> _logger;
    private readonly ICommentRepository _repo;

    public CommentsController(ILogger<WeatherForecastController> logger, ICommentRepository repo)
    {
        _logger = logger;
        _repo = repo;
    }

    [HttpPost(Name = "NewComment")]
    public IActionResult NewComment([FromBody] NewCommentDTO newComment)
    {
        var comment = new Comment()
        {
            Description = newComment.Description
        };
        _repo.Save(comment);
        return Ok("Comment Saved");
    }

    [HttpGet(Name = "GetAllComments")]
    public ActionResult<IEnumerable<Comment>> GetAll()
    {
        return Ok(_repo.GetAll());
    }
}

// representa o payload
public record class NewCommentDTO(string Description);
