using HW1_ShirMuharer_EdenChen_Group39.Models;
using Microsoft.AspNetCore.Mvc;

namespace HW1_ShirMuharer_EdenChen_Group39.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MealsController : ControllerBase
    {
        // GET: api/<MealsController>
        // Get all meals (all 250 meals from database)
        [HttpGet]
        public ActionResult<List<Meal>> Get()
        {
            try
            {
                Meal m = new Meal();
                List<Meal> meals = m.Read();
                return Ok(meals);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/<MealsController>/GetByName?name=pasta
        // Search meals by name
        [HttpGet("GetByName")]
        public ActionResult<List<Meal>> GetByName([FromQuery] string name)
        {
            try
            {
                Meal m = new Meal();
                List<Meal> meals = m.GetByName(name);
                return Ok(meals);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/<MealsController>/GetAllIngredients
        // Get all unique ingredients (NEW in HW4)
        [HttpGet("GetAllIngredients")]
        public ActionResult<List<string>> GetAllIngredients()
        {
            try
            {
                Meal m = new Meal();
                List<string> ingredients = m.GetAllIngredients();
                return Ok(ingredients);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/<MealsController>/GetByIngredients
        // Get meals that contain all specified ingredients (NEW in HW4)
        [HttpPost("GetByIngredients")]
        public ActionResult<List<Meal>> GetByIngredients([FromBody] List<string> ingredients)
        {
            try
            {
                Meal m = new Meal();
                List<Meal> meals = m.GetByIngredients(ingredients);
                return Ok(meals);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/<MealsController>/5
        // Delete meal by ID
        [HttpDelete("{id}")]
        public ActionResult<string> Delete(int id)
        {
            try
            {
                Meal m = new Meal();
                bool isDeleted = m.DeleteMeal(id);
                if (isDeleted)
                {
                    return Ok("Meal deleted successfully");
                }
                else
                {
                    return NotFound("Meal not found");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
