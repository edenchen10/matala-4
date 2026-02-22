using HW1_ShirMuharer_EdenChen_Group39.Models;
using HW1_ShirMuharer_EdenChen_Group39.DAL;
using Microsoft.AspNetCore.Mvc;

namespace HW1_ShirMuharer_EdenChen_Group39.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        // GET: api/<UsersController>
        // Get all users
        [HttpGet]
        public ActionResult<List<User>> Get()
        {
            try
            {
                User u = new User();
                List<User> users = u.Read();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/<UsersController>/Register
        // Register a new user
        [HttpPost("Register")]
        public ActionResult<User> Register([FromBody] User user)
        {
            try
            {
                User registeredUser = user.Register();
                if (registeredUser == null)
                {
                    return BadRequest("Email already exists");
                }
                return Ok(registeredUser);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/<UsersController>/Login
        // Login user
        [HttpPost("Login")]
        public ActionResult<User> Login([FromBody] User user)
        {
            try
            {
                User u = new User();
                User foundUser = u.Login(user.Email, user.Password);
                return Ok(foundUser); // null if not found
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/<UsersController>/5
        // Update user details (NEW in HW4)
        [HttpPut("{id}")]
        public ActionResult<User> Put(int id, [FromBody] User user)
        {
            try
            {
                user.Id = id; // Make sure the ID matches
                User updatedUser = user.Update();
                if (updatedUser == null)
                {
                    return NotFound("User not found or email already exists");
                }
                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/<UsersController>/GetUserMeals/5
        // Get all meals for a specific user (NEW in HW4)
        [HttpGet("GetUserMeals/{userId}")]
        public ActionResult<List<Meal>> GetUserMeals(int userId)
        {
            try
            {
                User u = new User();
                List<Meal> meals = u.GetUserMeals(userId);
                return Ok(meals);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/<UsersController>/RemoveMealFromUser/5/3
        [HttpDelete("RemoveMealFromUser/{userId}/{mealId}")]
        public ActionResult<string> RemoveMealFromUser(int userId, int mealId)
        {
            try
            {
                DBservices dbs = new DBservices();
                dbs.RemoveMealFromUser(userId, mealId);
                return Ok("Meal removed from user's list");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/<UsersController>/AddMealToUser
        // Add a meal to user's favorites (THIS IS WHAT YOU NEED!)
        [HttpPost("AddMealToUser")]
        public ActionResult<string> AddMealToUser([FromBody] UserMealRequest request)
        {
            try
            {
                DBservices dbs = new DBservices();
                int result = dbs.AddMealToUser(request.UserId, request.MealId);

                if (result == 1)
                {
                    return Ok("Meal added to user successfully");
                }
                else if (result == 0)
                {
                    return Ok("Meal already in user's list");
                }
                else if (result == -1)
                {
                    return NotFound("User not found");
                }
                else if (result == -2)
                {
                    return NotFound("Meal not found");
                }
                else
                {
                    return BadRequest("Error adding meal to user");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    // Helper class for AddMealToUser request
    public class UserMealRequest
    {
        public int UserId { get; set; }
        public int MealId { get; set; }
    }
}
