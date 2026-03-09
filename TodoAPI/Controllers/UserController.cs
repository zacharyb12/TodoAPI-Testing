using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoAPI.Domain.Models.AuthModels;
using TodoAPI.Domain.Models.UserModels;
using TodoAPI.Repository.AuthServices;
using TodoAPI.Repository.UserServices;

namespace TodoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService _service) : ControllerBase
    {
        [HttpGet]
        public ActionResult Get(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("L'id de l'utilisateur est requis");
            }
            var user = _service.GetUserById(id);
            if (user == null)
            {
                return NotFound("L'utilisateur n'existe pas");
            }
            return Ok(user);
        }

        [HttpPut]
        public ActionResult Update(UpdateUser updatedUser,Guid id)
        {
            try
            {
                if (updatedUser == null)
                {
                    return BadRequest("Le formulaire d'inscription est vide");
                }
                bool response = _service.UpdateUser(updatedUser,id);
                if (!response)
                {
                    return BadRequest("Les informations de connexion sont incorrectes");
                }
                return Ok(true);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        public ActionResult Delete(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("L'id de l'utilisateur est requis");
            }
            _service.DeleteUser(id);
            return Ok(true);
        }
        }
}
