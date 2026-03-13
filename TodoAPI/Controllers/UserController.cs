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
            try
            {

                if (id == Guid.Empty)
                {
                    throw new Exception("L'id de l'utilisateur est requis");
                }

                var user = _service.GetUserById(id);

                if (user == null)
                {
                    throw new Exception("L'utilisateur n'existe pas");
                }

                return Ok(user);

            }catch(InvalidDataException ex)
            {
                return NotFound(ex.Message);
                
            }
            catch(Exception ex)
            {
                return BadRequest("Une erreur est survenue : " + ex.Message);
            }
        }

        [HttpPut]
        public ActionResult Update(UpdateUser updatedUser,Guid id)
        {
            try
            {
                if (updatedUser == null)
                {
                    throw new Exception("Les informations de l'utilisateur sont requise");
                }


                bool response = _service.UpdateUser(updatedUser,id);

                if (!response)
                {
                    throw new Exception("Une erreur est survenue lors de la modification de l'utilisateur");
                }

                return Ok(true);
            }
            catch (Exception ex)
            {
                return BadRequest("" + ex.Message);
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
