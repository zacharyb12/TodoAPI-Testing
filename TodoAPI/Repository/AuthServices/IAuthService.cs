using TodoAPI.Domain.Models.AuthModels;

namespace TodoAPI.Repository.AuthServices
{
    /// <summary>
    /// Interface définissant le contrat pour le service d'authentification.
    /// Gère l'inscription et la connexion des utilisateurs avec génération de tokens JWT.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Authentifie un utilisateur existant.
        /// Vérifie l'email et le mot de passe, puis génère un token JWT si les identifiants sont corrects.
        /// </summary>
        /// <param name="loginForm">Les identifiants de connexion (email, mot de passe).</param>
        /// <returns>
        /// Un token JWT si l'authentification réussit, null si les identifiants sont incorrects.
        /// </returns>
        string? Login(LoginForm loginForm);

        /// <summary>
        /// Inscrit un nouvel utilisateur dans le système.
        /// Vérifie l'unicité de l'email, hash le mot de passe avec BCrypt, et génère un token JWT.
        /// </summary>
        /// <param name="registerForm">Les données d'inscription (email, mot de passe).</param>
        /// <returns>
        /// Un token JWT si l'inscription réussit, null si l'email existe déjà.
        /// </returns>
        string? Register(RegisterForm registerForm);
    }
}
