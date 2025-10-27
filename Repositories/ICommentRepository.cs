using trabYoutube.Model;

namespace trabYoutube.Repositories;

public interface ICommentRepository
{
    public void Save(Comment comment);

    public IEnumerable<Comment> GetAll();
}