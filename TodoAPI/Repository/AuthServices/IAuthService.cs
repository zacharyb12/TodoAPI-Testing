using TodoAPI.Domain.Models.AuthModels;

namespace TodoAPI.Repository.AuthServices
{
    public interface IAuthService
    {
        string Login(LoginForm loginForm);

        string Register(RegisterForm registerForm);
    }
}
