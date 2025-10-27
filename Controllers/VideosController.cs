using Microsoft.AspNetCore.Mvc;
using trabYoutube.Model;
using trabYoutube.Repositories;

namespace WebYoutube.Controllers;

[ApiController]
[Route("api/v1/videos")]
public class VideosController : ControllerBase
{

    private readonly ILogger<WeatherForecastController> _logger;
    private readonly IVideoRepository _repo;

    public VideosController(ILogger<WeatherForecastController> logger, IVideoRepository repo)
    {
        _logger = logger;
        _repo = repo;
    }

    [HttpPost(Name = "NewVideo")]
    public IActionResult NewVideo([FromBody] NewVideoDTO newVideo)
    {
        var video = new Video()
        {
            Title = newVideo.Title,
            Description = newVideo.Description,
            Runtime = newVideo.Runtime,
            Channel = newVideo.Channel
        };
        _repo.Save(video);
        return Ok("Video Saved");
    }

    [HttpGet(Name = "GetAllVideos")]
    public ActionResult<IEnumerable<Video>> GetAll()
    {
        return Ok(_repo.GetAll());
    }
}

// representa o payload
public record class NewVideoDTO(string Title, string Description, uint Runtime, Channel Channel);
