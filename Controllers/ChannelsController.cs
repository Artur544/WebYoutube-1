using Microsoft.AspNetCore.Mvc;
using trabYoutube.Model;
using trabYoutube.Repositories;

namespace WebYoutube.Controllers;

[ApiController]
[Route("api/v1/channels")]
public class ChannelsController : ControllerBase
{

    private readonly ILogger<WeatherForecastController> _logger;
    private readonly IChannelRepository _repo;

    public ChannelsController(ILogger<WeatherForecastController> logger, IChannelRepository repo)
    {
        _logger = logger;
        _repo = repo;
    }

    [HttpPost(Name = "NewChannel")]
    public IActionResult NewChannel([FromBody] NewChannelDTO newChannel)
    {
        var channel = new Channel()
        {
            Name = newChannel.Name
        };
        _repo.Save(channel);
        return Ok("Channel Saved");
    }

    [HttpGet(Name = "GetAllChannels")]
    public ActionResult<IEnumerable<Channel>> GetAll()
    {
        return Ok(_repo.GetAll());
    }
}

// representa o payload
public record class NewChannelDTO(string Name);
