using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoAPI.Domain.Models.TodoModels;
using TodoAPI.Repository.TodoServices;

namespace TodoAPI.Controllers
{
    /// <summary>
    /// Contrôleur pour la gestion des tâches (Todo).
    /// Fournit des endpoints CRUD pour créer, lire, modifier et supprimer des tâches.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController(ITodoService _service) : ControllerBase
    {
        /// <summary>
        /// Récupère toutes les tâches d'un utilisateur spécifique.
        /// </summary>
        /// <param name="id">L'identifiant unique de l'utilisateur (GUID).</param>
        /// <returns>
        /// 200 OK : Liste des tâches de l'utilisateur.
        /// 400 BadRequest : Si l'ID utilisateur est vide ou invalide.
        /// </returns>
        /// <response code="200">Retourne la liste des tâches de l'utilisateur</response>
        /// <response code="400">L'ID utilisateur est requis</response>
        [HttpGet]
        [Route("/")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<Todo>> GetAll(Guid id)
        {
            // Validation : L'ID utilisateur ne doit pas être vide
            if (id == Guid.Empty)
            {
                return BadRequest("L'id de l'utilisateur est requis");
            }

            try
            {
                var todos = _service.GetAllTodos(id);
                return Ok(todos);
            }
            catch (Exception ex)
            {
                // Log l'erreur ici (recommandé d'utiliser ILogger)
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    "Une erreur est survenue lors de la récupération des tâches");
            }
        }

        /// <summary>
        /// Récupère une tâche spécifique par son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant unique de la tâche (GUID).</param>
        /// <returns>
        /// 200 OK : La tâche trouvée.
        /// 400 BadRequest : Si l'ID est vide.
        /// 404 NotFound : Si la tâche n'existe pas.
        /// </returns>
        /// <response code="200">Retourne la tâche demandée</response>
        /// <response code="400">L'ID de la tâche est requis</response>
        /// <response code="404">La tâche n'existe pas</response>
        [HttpGet]
        [Route("/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Todo> Get(Guid id)
        {
            // Validation : L'ID de la tâche ne doit pas être vide
            if (id == Guid.Empty)
            {
                return BadRequest("L'id de la tâche est requis");
            }

            try
            {
                var todo = _service.GetTodoById(id);

                if (todo == null)
                {
                    return NotFound("La tâche n'existe pas");
                }

                return Ok(todo);
            }
            catch (Exception ex)
            {
                // Log l'erreur ici (recommandé d'utiliser ILogger)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Une erreur est survenue lors de la récupération de la tâche");
            }
        }

        /// <summary>
        /// Crée une nouvelle tâche.
        /// </summary>
        /// <param name="todoForm">Les données de la tâche à créer.</param>
        /// <returns>
        /// 200 OK : La tâche créée avec son ID généré.
        /// 400 BadRequest : Si les données sont invalides ou manquantes.
        /// </returns>
        /// <response code="200">La tâche a été créée avec succès</response>
        /// <response code="400">Le formulaire de création est vide ou invalide</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Todo> Create([FromBody] TodoCreate todoForm)
        {
            // Validation : Le formulaire ne doit pas être null
            if (todoForm == null)
            {
                return BadRequest("Le formulaire de création est vide");
            }

            // Validation des données du modèle (annotations de validation)
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var todo = _service.AddTodo(todoForm);

                // Bonne pratique : Utiliser CreatedAtAction pour retourner 201 avec l'URL de la ressource
                return CreatedAtAction(nameof(Get), new { id = todo.Id }, todo);
            }
            catch (Exception ex)
            {
                // Log l'erreur ici (recommandé d'utiliser ILogger)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Une erreur est survenue lors de la création de la tâche");
            }
        }

        /// <summary>
        /// Supprime une tâche spécifique.
        /// Vérifie que l'utilisateur est bien le propriétaire de la tâche avant la suppression (sécurité).
        /// </summary>
        /// <param name="id">L'identifiant unique de la tâche à supprimer (GUID).</param>
        /// <param name="userId">L'identifiant de l'utilisateur effectuant la suppression (pour validation de propriété).</param>
        /// <returns>
        /// 200 OK : La tâche a été supprimée avec succès.
        /// 400 BadRequest : Si l'ID est vide.
        /// 404 NotFound : Si la tâche n'existe pas ou n'appartient pas à l'utilisateur.
        /// </returns>
        /// <response code="200">La tâche a été supprimée avec succès</response>
        /// <response code="400">L'ID de la tâche est requis</response>
        /// <response code="404">La tâche n'existe pas ou vous n'avez pas les permissions</response>
        [HttpDelete]
        [Route("/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult Delete(Guid id, [FromQuery] Guid userId)
        {
            // Validation : L'ID de la tâche ne doit pas être vide
            if (id == Guid.Empty)
            {
                return BadRequest("L'id de la tâche est requis");
            }

            // Validation : L'userId ne doit pas être vide
            if (userId == Guid.Empty)
            {
                return BadRequest("L'id de l'utilisateur est requis");
            }

            try
            {
                // Vérifier si la suppression a réussi
                // Note : Le service vérifie automatiquement que la tâche appartient à l'utilisateur
                var success = _service.DeleteTodo(id, userId);

                if (!success)
                {
                    // Note de sécurité : On ne révèle pas si la tâche existe pour éviter l'énumération
                    return NotFound("La tâche n'existe pas ou ne peut pas être supprimée");
                }

                return Ok(new { message = "La tâche a été supprimée avec succès", todoId = id });
            }
            catch (Exception ex)
            {
                // Log l'erreur ici (recommandé d'utiliser ILogger)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Une erreur est survenue lors de la suppression de la tâche");
            }
        }

        /// <summary>
        /// Met à jour une tâche existante.
        /// Vérifie que l'utilisateur est bien le propriétaire de la tâche avant la modification (sécurité).
        /// </summary>
        /// <param name="id">L'identifiant unique de la tâche à modifier (GUID).</param>
        /// <param name="todoForm">Les nouvelles données de la tâche.</param>
        /// <param name="userId">L'identifiant de l'utilisateur effectuant la modification (pour validation de propriété).</param>
        /// <returns>
        /// 200 OK : La tâche a été mise à jour avec succès.
        /// 400 BadRequest : Si les données sont invalides.
        /// 404 NotFound : Si la tâche n'existe pas ou n'appartient pas à l'utilisateur.
        /// </returns>
        /// <response code="200">La tâche a été mise à jour avec succès</response>
        /// <response code="400">L'ID de la tâche est requis ou le formulaire est invalide</response>
        /// <response code="404">La tâche n'existe pas ou vous n'avez pas les permissions</response>
        [HttpPut]
        [Route("/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Todo> Update(Guid id, [FromBody] TodoUpdate todoForm, [FromQuery] Guid userId)
        {
            // Validation : L'ID de la tâche ne doit pas être vide
            if (id == Guid.Empty)
            {
                return BadRequest("L'id de la tâche est requis");
            }

            // Validation : Le formulaire ne doit pas être null
            if (todoForm == null)
            {
                return BadRequest("Le formulaire de mise à jour est vide");
            }

            // Validation : L'userId ne doit pas être vide
            if (userId == Guid.Empty)
            {
                return BadRequest("L'id de l'utilisateur est requis");
            }

            // Validation des données du modèle (annotations de validation)
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var success = _service.UpdateTodo(todoForm, id, userId);

                // Si la mise à jour échoue, la tâche n'existe pas ou n'appartient pas à l'utilisateur
                if (!success)
                {
                    // Note de sécurité : On ne révèle pas si la tâche existe pour éviter l'énumération
                    return NotFound("La tâche n'existe pas");
                }

                // Bonne pratique : Retourner la tâche mise à jour au lieu d'un booléen
                var updatedTodo = _service.GetTodoById(id);
                return Ok(updatedTodo);
            }
            catch (Exception ex)
            {
                // Log l'erreur ici (recommandé d'utiliser ILogger)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Une erreur est survenue lors de la mise à jour de la tâche");
            }
        }
    }
}
