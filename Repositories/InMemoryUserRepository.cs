using trabYoutube.Model;

namespace trabYoutube.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<Guid, User> _memory = [];

    public void Save(User user)
    {
        var id = Guid.NewGuid();
        user.Id = id;
        _memory[id] = user;
    }
    
    public IEnumerable<User> GetAll() => _memory.Values;
}