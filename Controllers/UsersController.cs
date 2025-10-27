using Microsoft.AspNetCore.Mvc;
using trabYoutube.Model;
using trabYoutube.Repositories;

namespace WebYoutube.Controllers;

[ApiController]
[Route("api/v1/users")]
public class UsersController : ControllerBase
{

    private readonly ILogger<WeatherForecastController> _logger;
    private readonly IUserRepository _repo;

    public UsersController(ILogger<WeatherForecastController> logger, IUserRepository repo)
    {
        _logger = logger;
        _repo = repo;
    }

    [HttpPost(Name = "NewUser")]
    public IActionResult NewUser([FromBody] NewUserDTO newUser)
    {
        var user = new User()
        {
            Name = newUser.Name
        };
        _repo.Save(user);
        return Ok("User Saved");
    }

    [HttpGet(Name = "GetAllUsers")]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        return Ok(_repo.GetAll());
    }
}

// representa o payload
public record class NewUserDTO(string Name);
