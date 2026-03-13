using TodoAPI.Domain.Data;
using TodoAPI.Domain.Models.TodoModels;

namespace TodoAPI.Repository.TodoServices
{
    /// <summary>
    /// Service de gestion des tâches (Todo).
    /// Implémente la logique métier pour les opérations CRUD sur les tâches.
    /// </summary>
    public class TodoService(TodoContext _context) : ITodoService
    {
        /// <summary>
        /// Récupère toutes les tâches d'un utilisateur spécifique.
        /// </summary>
        /// <param name="userId">L'identifiant unique de l'utilisateur.</param>
        /// <returns>Une collection énumérable de tâches appartenant à l'utilisateur.</returns>
        /// <exception cref="ArgumentException">Si l'userId est vide.</exception>
        /// 

        public IEnumerable<Todo> GetAllTodos(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentException("L'identifiant utilisateur ne peut pas être vide.", nameof(userId));
            }

            // Utilisation d'un nom de variable clair pour éviter les conflits
            return _context.Todos
                .Where(todo => todo.UserId == userId)
                .ToList();
        }




        /// <summary>
        /// Récupère une tâche spécifique par son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant unique de la tâche.</param>
        /// <returns>
        /// La tâche trouvée, ou null si aucune tâche ne correspond à l'identifiant.
        /// </returns>
        /// <exception cref="ArgumentException">Si l'id est vide.</exception>
        public Todo? GetTodoById(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("L'identifiant de la tâche ne peut pas être vide.", nameof(id));
            }

            // Simplification : FirstOrDefault retourne déjà null si non trouvé
            // Pas besoin de vérification supplémentaire
            return _context.Todos.FirstOrDefault(todo => todo.Id == id);
        }

        /// <summary>
        /// Ajoute une nouvelle tâche dans la base de données.
        /// </summary>
        /// <param name="todoCreate">Les données de création de la tâche.</param>
        /// <returns>La tâche créée avec son identifiant généré.</returns>
        /// <exception cref="ArgumentNullException">Si todoCreate est null.</exception>
        /// <exception cref="ArgumentException">Si l'userId est vide.</exception>
        public Todo AddTodo(TodoCreate todoCreate)
        {
            if (todoCreate == null)
            {
                throw new ArgumentNullException(nameof(todoCreate), "Les données de la tâche ne peuvent pas être null.");
            }

            if (todoCreate.UserId == Guid.Empty)
            {
                throw new ArgumentException("L'identifiant utilisateur ne peut pas être vide.", nameof(todoCreate.UserId));
            }

            // Création de l'entité Todo à partir des données de création
            var newTodo = new Todo
            {
                Id = Guid.NewGuid(), // Génération d'un nouvel identifiant unique
                Name = todoCreate.Name,
                Description = todoCreate.Description,
                isComplete = todoCreate.isComplete,
                UserId = todoCreate.UserId
            };

            // Ajout de la tâche au contexte et sauvegarde dans la base de données
            _context.Todos.Add(newTodo);
            _context.SaveChanges();

            return newTodo;
        }

        /// <summary>
        /// Supprime une tâche de la base de données.
        /// IMPORTANT : Vérifie que la tâche appartient à l'utilisateur avant suppression (sécurité).
        /// </summary>
        /// <param name="id">L'identifiant unique de la tâche à supprimer.</param>
        /// <param name="userId">L'identifiant de l'utilisateur effectuant la suppression (pour validation de propriété).</param>
        /// <returns>
        /// True si la tâche a été supprimée avec succès, false si la tâche n'existe pas ou n'appartient pas à l'utilisateur.
        /// </returns>
        /// <exception cref="ArgumentException">Si l'id ou l'userId est vide.</exception>
        public bool DeleteTodo(Guid id, Guid userId)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("L'identifiant de la tâche ne peut pas être vide.", nameof(id));
            }

            if (userId == Guid.Empty)
            {
                throw new ArgumentException("L'identifiant utilisateur ne peut pas être vide.", nameof(userId));
            }

            // Recherche de la tâche à supprimer
            var todoToDelete = _context.Todos.FirstOrDefault(todo => todo.Id == id);

            // Vérification : La tâche existe-t-elle ?
            if (todoToDelete == null)
            {
                return false;
            }

            // Sécurité : Vérification que l'utilisateur est bien le propriétaire de la tâche
            // Cette vérification était absente dans la version précédente (vulnérabilité de sécurité!)
            if (todoToDelete.UserId != userId)
            {
                return false; // L'utilisateur ne peut pas supprimer une tâche qui ne lui appartient pas
            }

            // Suppression de la tâche et sauvegarde
            _context.Todos.Remove(todoToDelete);
            _context.SaveChanges();

            return true;
        }

        /// <summary>
        /// Met à jour une tâche existante.
        /// Vérifie que l'utilisateur est bien le propriétaire de la tâche avant modification (sécurité).
        /// </summary>
        /// <param name="todoUpdate">Les nouvelles données de la tâche.</param>
        /// <param name="id">L'identifiant unique de la tâche à modifier.</param>
        /// <param name="userId">L'identifiant de l'utilisateur effectuant la modification (pour validation de propriété).</param>
        /// <returns>
        /// True si la mise à jour a réussi, false si la tâche n'existe pas ou n'appartient pas à l'utilisateur.
        /// </returns>
        /// <exception cref="ArgumentNullException">Si todoUpdate est null.</exception>
        /// <exception cref="ArgumentException">Si l'id ou l'userId est vide.</exception>
        public bool UpdateTodo(TodoUpdate todoUpdate, Guid id, Guid userId)
        {
            if (todoUpdate == null)
            {
                throw new ArgumentNullException(nameof(todoUpdate), "Les données de mise à jour ne peuvent pas être null.");
            }

            if (id == Guid.Empty)
            {
                throw new ArgumentException("L'identifiant de la tâche ne peut pas être vide.", nameof(id));
            }

            if (userId == Guid.Empty)
            {
                throw new ArgumentException("L'identifiant utilisateur ne peut pas être vide.", nameof(userId));
            }

            // Recherche de la tâche à modifier
            // CORRECTION : Utilisation d'un nom de variable clair pour éviter le conflit de noms
            // (le paramètre lambda avait le même nom que la variable locale)
            var todoToUpdate = _context.Todos.FirstOrDefault(todo => todo.Id == id);

            // Vérification : La tâche existe-t-elle ?
            if (todoToUpdate == null)
            {
                return false;
            }

            // Sécurité : Vérification que l'utilisateur est bien le propriétaire de la tâche
            if (todoToUpdate.UserId != userId)
            {
                return false; // L'utilisateur ne peut pas modifier une tâche qui ne lui appartient pas
            }

            // Mise à jour des propriétés de la tâche
            todoToUpdate.Name = todoUpdate.Name;
            todoToUpdate.Description = todoUpdate.Description;
            todoToUpdate.isComplete = todoUpdate.isComplete;

            // Sauvegarde des modifications dans la base de données
            _context.SaveChanges();

            return true;
        }
    }
}
