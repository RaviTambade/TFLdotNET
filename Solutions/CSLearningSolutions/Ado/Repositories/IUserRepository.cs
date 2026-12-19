using database_connectivity.Models;

namespace database_connectivity.Repositories;

public interface IUserRepository
{
    IReadOnlyList<User> GetAll();

    bool Add(User user);

    bool Update(User user);

    bool Delete(int id);
}
