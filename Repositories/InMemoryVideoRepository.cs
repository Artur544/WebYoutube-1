using trabYoutube.Model;

namespace trabYoutube.Repositories;

public class InMemoryVideoRepository : IVideoRepository
{
    private readonly Dictionary<Guid, Video> _memory = [];

    public void Save(Video video)
    {
        var id = Guid.NewGuid();
        video.Id = id;
        _memory[id] = video;
    }
    
    public IEnumerable<Video> GetAll() => _memory.Values;
}