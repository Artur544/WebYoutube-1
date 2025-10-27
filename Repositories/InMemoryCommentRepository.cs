using trabYoutube.Model;

namespace trabYoutube.Repositories;

public class InMemoryCommentRepository : ICommentRepository
{
    private readonly Dictionary<Guid, Comment> _memory = [];

    public void Save(Comment comment)
    {
        var id = Guid.NewGuid();
        comment.Id = id;
        _memory[id] = comment;
    }
    
    public IEnumerable<Comment> GetAll() => _memory.Values;
}