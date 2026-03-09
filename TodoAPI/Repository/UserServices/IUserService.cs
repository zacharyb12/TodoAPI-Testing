using TodoAPI.Domain.Models.UserModels;

namespace TodoAPI.Repository.UserServices
{
    public interface IUserService
    {
        User? GetUserById(Guid id);

        bool UpdateUser(UpdateUser user, Guid id);

        bool DeleteUser(Guid id);
    }
}
