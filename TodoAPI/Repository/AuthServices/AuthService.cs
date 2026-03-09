using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoAPI.Domain.Data;
using TodoAPI.Domain.Models.AuthModels;
using TodoAPI.Domain.Models.UserModels;

namespace TodoAPI.Repository.AuthServices
{
    /// <summary>
    /// Service d'authentification et d'inscription des utilisateurs.
    /// Gère le hashage des mots de passe avec BCrypt et la génération de tokens JWT.
    /// </summary>
    public class AuthService(TodoContext _context, IConfiguration _configuration) : IAuthService
    {
        /// <summary>
        /// Authentifie un utilisateur existant.
        /// Vérifie l'email et le mot de passe hashé avec BCrypt.
        /// </summary>
        /// <param name="loginForm">Les identifiants de connexion (email, mot de passe).</param>
        /// <returns>
        /// Un token JWT si l'authentification réussit, null sinon.
        /// </returns>
        /// <exception cref="ArgumentNullException">Si loginForm est null.</exception>
        /// <exception cref="ArgumentException">Si l'email ou le mot de passe est vide.</exception>
        public string? Login(LoginForm loginForm)
        {
            // Validation : Le formulaire ne doit pas être null
            if (loginForm == null)
            {
                throw new ArgumentNullException(nameof(loginForm), "Le formulaire de connexion ne peut pas être null.");
            }

            // Validation : L'email ne doit pas être vide
            if (string.IsNullOrWhiteSpace(loginForm.Email))
            {
                throw new ArgumentException("L'email est requis.", nameof(loginForm.Email));
            }

            // Validation : Le mot de passe ne doit pas être vide
            if (string.IsNullOrWhiteSpace(loginForm.Password))
            {
                throw new ArgumentException("Le mot de passe est requis.", nameof(loginForm.Password));
            }

            try
            {
                // Recherche de l'utilisateur par email
                User? user = _context.Users.FirstOrDefault(u => u.Email == loginForm.Email);

                // Si l'utilisateur n'existe pas, retourner null (identifiants incorrects)
                if (user == null)
                {
                    // Note de sécurité : Ne pas révéler si c'est l'email ou le mot de passe qui est incorrect
                    return null;
                }

                // Vérification du mot de passe hashé avec BCrypt
                // BCrypt.Verify compare le mot de passe en clair avec le hash stocké
                if (!BCrypt.Net.BCrypt.Verify(loginForm.Password, user.PasswordHash))
                {
                    // Mot de passe incorrect
                    return null;
                }

                // Authentification réussie : Génération du token JWT
                string token = GenerateToken(user);
                return token;
            }
            catch (Exception ex)
            {
                // Log l'exception ici (recommandé d'utiliser ILogger)
                // En production, ne jamais exposer les détails techniques
                throw new InvalidOperationException("Une erreur est survenue lors de la connexion.", ex);
            }
        }

        /// <summary>
        /// Inscrit un nouvel utilisateur dans le système.
        /// Vérifie l'unicité de l'email et hash le mot de passe avec BCrypt.
        /// </summary>
        /// <param name="registerForm">Les données d'inscription (email, mot de passe).</param>
        /// <returns>
        /// Un token JWT si l'inscription réussit, null si l'email existe déjà.
        /// </returns>
        /// <exception cref="ArgumentNullException">Si registerForm est null.</exception>
        /// <exception cref="ArgumentException">Si l'email ou le mot de passe est vide.</exception>
        /// <exception cref="InvalidOperationException">Si l'email existe déjà ou si une erreur survient.</exception>
        public string? Register(RegisterForm registerForm)
        {
            // Validation : Le formulaire ne doit pas être null
            if (registerForm == null)
            {
                throw new ArgumentNullException(nameof(registerForm), "Le formulaire d'inscription ne peut pas être null.");
            }

            // Validation : L'email ne doit pas être vide
            if (string.IsNullOrWhiteSpace(registerForm.Email))
            {
                throw new ArgumentException("L'email est requis.", nameof(registerForm.Email));
            }

            // Validation : Le mot de passe ne doit pas être vide
            if (string.IsNullOrWhiteSpace(registerForm.Password))
            {
                throw new ArgumentException("Le mot de passe est requis.", nameof(registerForm.Password));
            }

            // Validation supplémentaire : Format email (optionnel, peut aussi être fait avec DataAnnotations)
            if (!registerForm.Email.Contains("@"))
            {
                throw new ArgumentException("Le format de l'email est invalide.", nameof(registerForm.Email));
            }

            // Validation supplémentaire : Longueur minimale du mot de passe
            if (registerForm.Password.Length < 6)
            {
                throw new ArgumentException("Le mot de passe doit contenir au moins 6 caractères.", nameof(registerForm.Password));
            }

            try
            {
                // Vérification : L'email est-il déjà utilisé ?
                if (_context.Users.Any(u => u.Email == registerForm.Email))
                {
                    // L'email existe déjà, impossible de créer un compte
                    throw new InvalidOperationException("Cet email est déjà utilisé.");
                }

                // Création du nouvel utilisateur
                var newUser = new User
                {
                    // CORRECTION IMPORTANTE : Ne pas utiliser Guid.Empty!
                    // Laisser la base de données générer l'ID ou utiliser Guid.NewGuid()
                    Id = Guid.NewGuid(), // Génération d'un nouvel identifiant unique
                    Email = registerForm.Email.Trim().ToLowerInvariant(), // Normalisation de l'email
                    // Sécurité : Le mot de passe est hashé avec BCrypt avant stockage
                    // BCrypt inclut automatiquement un salt pour chaque mot de passe
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerForm.Password)
                };

                // Ajout de l'utilisateur à la base de données
                _context.Users.Add(newUser);
                _context.SaveChanges();

                // Inscription réussie : Génération du token JWT
                string token = GenerateToken(newUser);
                return token;
            }
            catch (InvalidOperationException)
            {
                // Re-lever l'exception pour la gestion d'email déjà existant
                throw;
            }
            catch (Exception ex)
            {
                // Log l'exception ici (recommandé d'utiliser ILogger)
                throw new InvalidOperationException("Une erreur est survenue lors de l'inscription.", ex);
            }
        }

        /// <summary>
        /// Génère un token JWT (JSON Web Token) pour un utilisateur authentifié.
        /// Le token contient les claims de l'utilisateur (ID, email, rôle) et expire après 1 heure.
        /// </summary>
        /// <param name="user">L'utilisateur pour lequel générer le token.</param>
        /// <returns>Une chaîne de caractères représentant le token JWT signé.</returns>
        /// <exception cref="ArgumentNullException">Si user est null.</exception>
        /// <exception cref="InvalidOperationException">Si la clé secrète JWT n'est pas configurée.</exception>
        private string GenerateToken(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "L'utilisateur ne peut pas être null.");
            }

            // Récupération de la clé secrète depuis appsettings.json
            var secretKey = _configuration["Jwt:SecretKey"];

            if (string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException("La clé secrète JWT n'est pas configurée dans appsettings.json.");
            }

            // Durée de validité du token : 1 heure (peut être configurable)
            var expirationHours = 1;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secretKey);

            // Configuration du token JWT avec les claims (revendications)
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                // Claims : Informations encodées dans le token
                Subject = new ClaimsIdentity(new[]
                {
                    // Claim standard : Subject (identifiant de l'utilisateur)
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),

                    // Claim de rôle pour l'autorisation
                    new Claim(ClaimTypes.Role, user.Role),

                    // Claim d'email
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),

                    // Claim standard : JWT ID (identifiant unique du token)
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),

                // Date d'expiration du token
                Expires = DateTime.UtcNow.AddHours(expirationHours),

                // Informations de signature du token pour garantir son intégrité
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), // Clé symétrique pour signer le token
                    SecurityAlgorithms.HmacSha256Signature // Algorithme de signature HMAC-SHA256
                )
            };

            // Création du token JWT
            var token = tokenHandler.CreateToken(tokenDescriptor);

            // Conversion du token en chaîne de caractères et retour
            return tokenHandler.WriteToken(token);
        }
    }
}
