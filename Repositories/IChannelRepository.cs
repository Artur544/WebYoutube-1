using trabYoutube.Model;

namespace trabYoutube.Repositories;

public interface IChannelRepository
{
    public void Save(Channel channel);

    public IEnumerable<Channel> GetAll();
}