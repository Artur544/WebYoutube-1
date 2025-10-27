using trabYoutube.Model;

namespace trabYoutube.Repositories;

public class InMemoryChannelRepository : IChannelRepository
{
    private readonly Dictionary<Guid, Channel> _memory = [];

    public void Save(Channel channel)
    {
        var id = Guid.NewGuid();
        channel.Id = id;
        _memory[id] = channel;
    }
    
    public IEnumerable<Channel> GetAll() => _memory.Values;
}