using trabYoutube.Model;

namespace trabYoutube.Repositories;

public interface IVideoRepository
{
    public void Save(Video video);

    public IEnumerable<Video> GetAll();
}