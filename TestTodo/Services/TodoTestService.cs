using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TodoAPI.Domain.Data;
using TodoAPI.Domain.Models.TodoModels;
using TodoAPI.Repository.TodoServices;

namespace TestTodo.Services
{
    public class TodoTestService
    {
        // Microsoft.EntityFrameworkCore.InMemory : Permet de creer un environnement pour les tests

        private readonly DbContextOptions<TodoContext> _options;

        // Constructeur qui sera executé avant chaque test
        public TodoTestService()
        {
            _options = new DbContextOptionsBuilder<TodoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        // Helper qui permet de facilité la création des objets
        private TodoContext CreateContext()
        {
            return new TodoContext(_options);
        }


        #region GetAllTodos
        [Fact]
        public void TestGetAll_WhenUserHaveTodos()
        {
            // ARRANGE
            // Création de deux Guid pour les utilisateurs
            Guid userId = Guid.NewGuid();
            Guid OtherId = Guid.NewGuid();


            // ACT 

            // utilisation du bloc using pour gérer le nettoyage de la memoire
            using(var context = CreateContext())
            {
                // Creation des objets pour tester la recuperation
                Todo todo1 = new Todo 
                {
                    Id = Guid.NewGuid(),
                    Name = "Todo 1",
                    Description = "Description 1",
                    isComplete = false,
                    UserId = userId,
                };

                Todo todo2 = new Todo
                {
                    Id = Guid.NewGuid(),
                    Name = "Todo 2",
                    Description = "Description 2",
                    isComplete = false,
                    UserId = OtherId,
                };

                // ajout des objets dans le contexte de la base de données
                context.Add(todo1);
                context.Add(todo2);

                // Sauvegarde des changements dans la base de données
                context.SaveChanges();

            }

            IEnumerable<Todo> todos;
            using(var context = CreateContext())
            {
                var todoService = new TodoService(context);

                todos = todoService.GetAllTodos(userId);
            }

            //ASSERT

            // verifie que le resultat n'est pas null
            Assert.NotNull(todos);

            // Verifie le nombre de resultats retournés
            Assert.Equal(1,todos.Count());

            // verifie que la appartient bien au bon utilisateur
            Assert.All(todos, todo => Assert.Equal(userId , todo.UserId)) ;
        }


        [Fact]
        public void TestGetAll_WhenUserdoesntHaveTodos()
        {
            // ARRANGE
            // Création de deux Guid pour les utilisateurs
            Guid userId = Guid.NewGuid();
            Guid OtherId = Guid.NewGuid();


            // ACT 

            // utilisation du bloc using pour gérer le nettoyage de la memoire
            using (var context = CreateContext())
            {
                // Creation des objets pour tester la recuperation
                Todo todo1 = new Todo
                {
                    Id = Guid.NewGuid(),
                    Name = "Todo 1",
                    Description = "Description 1",
                    isComplete = false,
                    UserId = OtherId
                };

                Todo todo2 = new Todo
                {
                    Id = Guid.NewGuid(),
                    Name = "Todo 2",
                    Description = "Description 2",
                    isComplete = false,
                    UserId = OtherId
                };

                // ajout des objets dans le contexte de la base de données
                context.Add(todo1);
                context.Add(todo2);

                // Sauvegarde des changements dans la base de données
                context.SaveChanges();

            }

            IEnumerable<Todo> todos;
            using (var context = CreateContext())
            {
                var todoService = new TodoService(context);

                todos = todoService.GetAllTodos(userId);
            }

            //ASSERT


            // Verifie le nombre de resultats retournés
            Assert.Equal(0, todos.Count());
        }



        [Fact]
        public void ShouldReturnArgumentException()
        {
            Guid userId = Guid.Empty;

            // utilisation du bloc using pour gérer le nettoyage de la memoire
            using (var context = CreateContext())
            {
                // Creation des objets pour tester la recuperation
                Todo todo1 = new Todo
                {
                    Id = Guid.NewGuid(),
                    Name = "Todo 1",
                    Description = "Description 1",
                    isComplete = false,
                    UserId = Guid.NewGuid()
                };

                Todo todo2 = new Todo
                {
                    Id = Guid.NewGuid(),
                    Name = "Todo 2",
                    Description = "Description 2",
                    isComplete = false,
                    UserId = Guid.NewGuid()
                };

                // ajout des objets dans le contexte de la base de données
                context.Add(todo1);
                context.Add(todo2);

                // Sauvegarde des changements dans la base de données
                context.SaveChanges();

            }


            using(var context = CreateContext())
            {
                var todoService = new TodoService(context);

                Assert.Throws<ArgumentException>(() => todoService.GetAllTodos(userId));
            }

        }
        #endregion

    }
}
