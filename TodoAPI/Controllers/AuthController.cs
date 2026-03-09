using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoAPI.Domain.Models.AuthModels;
using TodoAPI.Repository.AuthServices;

namespace TodoAPI.Controllers
{
    /// <summary>
    /// Contrôleur pour la gestion de l'authentification et de l'inscription.
    /// Fournit des endpoints pour l'inscription, la connexion et l'obtention de tokens JWT.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService _service) : ControllerBase
    {
        /// <summary>
        /// Inscrit un nouvel utilisateur dans le système.
        /// Génère automatiquement un token JWT après inscription réussie.
        /// </summary>
        /// <param name="registerForm">Les données d'inscription (email, mot de passe).</param>
        /// <returns>
        /// 200 OK : Un token JWT pour l'utilisateur nouvellement inscrit.
        /// 400 BadRequest : Si les données sont invalides ou si l'email existe déjà.
        /// 500 InternalServerError : Si une erreur inattendue se produit.
        /// </returns>
        /// <response code="200">Inscription réussie, retourne un token JWT</response>
        /// <response code="400">Les données d'inscription sont invalides ou l'email existe déjà</response>
        /// <response code="500">Une erreur interne est survenue</response>
        [HttpPost]
        [Route("/register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<string> Register([FromBody] RegisterForm registerForm)
        {
            try
            {
                // Validation : Le formulaire ne doit pas être null
                if (registerForm == null)
                {
                    return BadRequest(new { error = "Le formulaire d'inscription est vide" });
                }

                // Validation du ModelState (annotations de validation sur RegisterForm)
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Tentative d'inscription de l'utilisateur
                string? token = _service.Register(registerForm);

                // Si le token est null, l'inscription a échoué (probablement email déjà utilisé)
                if (token == null)
                {
                    return BadRequest(new { error = "L'inscription a échoué. L'email est peut-être déjà utilisé." });
                }

                // Succès : Retour du token JWT
                return Ok(new { token, message = "Inscription réussie" });
            }
            catch (ArgumentException argEx)
            {
                // Erreur de validation métier
                return BadRequest(new { error = argEx.Message });
            }
            catch (InvalidOperationException invEx)
            {
                // Erreur d'opération invalide (ex: email déjà existant)
                return Conflict(new { error = invEx.Message });
            }
            catch (Exception ex)
            {
                // Log l'erreur ici (recommandé d'utiliser ILogger)
                // Ne jamais exposer les détails techniques de l'erreur au client en production
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { error = "Une erreur est survenue lors de l'inscription" });
            }
        }

        /// <summary>
        /// Authentifie un utilisateur existant.
        /// Génère un token JWT si les identifiants sont corrects.
        /// </summary>
        /// <param name="loginForm">Les identifiants de connexion (email, mot de passe).</param>
        /// <returns>
        /// 200 OK : Un token JWT pour l'utilisateur authentifié.
        /// 400 BadRequest : Si les données sont manquantes ou mal formatées.
        /// 401 Unauthorized : Si les identifiants sont incorrects.
        /// 500 InternalServerError : Si une erreur inattendue se produit.
        /// </returns>
        /// <response code="200">Connexion réussie, retourne un token JWT</response>
        /// <response code="400">Les données de connexion sont invalides</response>
        /// <response code="401">Les identifiants sont incorrects</response>
        /// <response code="500">Une erreur interne est survenue</response>
        [HttpPost]
        [Route("/login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<string> Login([FromBody] LoginForm loginForm)
        {
            try
            {
                // Validation : Le formulaire ne doit pas être null
                if (loginForm == null)
                {
                    return BadRequest(new { error = "Le formulaire de connexion est vide" });
                }

                // Validation du ModelState (annotations de validation sur LoginForm)
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Tentative de connexion de l'utilisateur
                string? token = _service.Login(loginForm);

                // Si le token est null, la connexion a échoué (identifiants incorrects)
                if (token == null)
                {
                    // IMPORTANT : Utiliser 401 Unauthorized pour les échecs d'authentification
                    // Ne pas révéler si c'est l'email ou le mot de passe qui est incorrect (sécurité)
                    return Unauthorized(new { error = "Les informations de connexion sont incorrectes" });
                }

                // Succès : Retour du token JWT
                return Ok(new { token, message = "Connexion réussie" });
            }
            catch (ArgumentException argEx)
            {
                // Erreur de validation métier
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                // Log l'erreur ici (recommandé d'utiliser ILogger)
                // Ne jamais exposer les détails techniques de l'erreur au client en production
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "Une erreur est survenue lors de la connexion" });
            }
        }
    }
}
