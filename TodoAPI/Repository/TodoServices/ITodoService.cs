using TodoAPI.Domain.Models.TodoModels;

namespace TodoAPI.Repository.TodoServices
{
    /// <summary>
    /// Interface définissant le contrat pour le service de gestion des tâches.
    /// Expose les opérations CRUD pour les tâches (Todo).
    /// </summary>
    public interface ITodoService
    {
        /// <summary>
        /// Récupère toutes les tâches d'un utilisateur spécifique.
        /// </summary>
        /// <param name="userId">L'identifiant unique de l'utilisateur.</param>
        /// <returns>Une collection de tâches appartenant à l'utilisateur.</returns>
        IEnumerable<Todo> GetAllTodos(Guid userId);

        /// <summary>
        /// Récupère une tâche spécifique par son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant unique de la tâche.</param>
        /// <returns>La tâche trouvée, ou null si elle n'existe pas.</returns>
        Todo? GetTodoById(Guid id);

        /// <summary>
        /// Crée une nouvelle tâche.
        /// </summary>
        /// <param name="todoCreate">Les données de création de la tâche.</param>
        /// <returns>La tâche créée avec son identifiant généré.</returns>
        Todo AddTodo(TodoCreate todoCreate);

        /// <summary>
        /// Supprime une tâche.
        /// Vérifie que l'utilisateur est bien le propriétaire avant suppression.
        /// </summary>
        /// <param name="id">L'identifiant unique de la tâche à supprimer.</param>
        /// <param name="userId">L'identifiant de l'utilisateur effectuant la suppression.</param>
        /// <returns>True si la suppression a réussi, false sinon.</returns>
        bool DeleteTodo(Guid id, Guid userId);

        /// <summary>
        /// Met à jour une tâche existante.
        /// Vérifie que l'utilisateur est bien le propriétaire avant modification.
        /// </summary>
        /// <param name="todoUpdate">Les nouvelles données de la tâche.</param>
        /// <param name="id">L'identifiant unique de la tâche à modifier.</param>
        /// <param name="userId">L'identifiant de l'utilisateur effectuant la modification.</param>
        /// <returns>True si la mise à jour a réussi, false sinon.</returns>
        bool UpdateTodo(TodoUpdate todoUpdate, Guid id, Guid userId);
    }
}
