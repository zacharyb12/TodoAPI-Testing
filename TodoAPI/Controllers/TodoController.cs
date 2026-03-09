using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoAPI.Domain.Models.TodoModels;
using TodoAPI.Repository.TodoServices;

namespace TodoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController(ITodoService _service) : ControllerBase
    {
        [HttpGet]
        [Route("/")]
        public ActionResult GetAll(Guid id)
        {
            if(id == Guid.Empty)
            {
                return BadRequest("L'id de l'utilisateur est requis");
            }

            var todos = _service.GetAllTodos(id);

            return Ok(todos);

        }

        [HttpGet]
        [Route("/{id:guid}")]
        public ActionResult Get(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("L'id de la tâche est requis");
            }
            var todo = _service.GetTodoById(id);
            if (todo == null)
            {
                return NotFound("La tâche n'existe pas");
            }
            return Ok(todo);
        }

        [HttpPost]
        public ActionResult Create(TodoCreate todoForm)
        {
            if (todoForm == null)
            {
                return BadRequest("Le formulaire de création est vide");
            }
            var todo = _service.AddTodo(todoForm);
            return Ok(todo);


        }

        [HttpDelete]
        public ActionResult Delete(Guid id) {
            if (id == Guid.Empty)
            {
                return BadRequest("L'id de la tâche est requis");
            }
            _service.DeleteTodo(id);
            return Ok("La tâche a été supprimée avec succès");
        }

        [HttpPut]
        public ActionResult Update(Guid id,TodoUpdate todoForm,Guid userId)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("L'id de la tâche est requis");
            }
            if (todoForm == null)
            {
                return BadRequest("Le formulaire de mise à jour est vide");
            }
            var success = _service.UpdateTodo( todoForm,id,userId);

            if (!success)
            {
                return NotFound("La tâche n'existe pas");
            }
            return Ok(success);
        }
    }
}
