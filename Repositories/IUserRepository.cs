using trabYoutube.Model;

namespace trabYoutube.Repositories;

public interface IUserRepository
{
    public void Save(User user);

    public IEnumerable<User> GetAll();
}