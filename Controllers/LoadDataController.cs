using HW1_ShirMuharer_EdenChen_Group39.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace HW1_ShirMuharer_EdenChen_Group39.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoadDataController : ControllerBase
    {
        // POST api/<LoadDataController>/LoadMeals
        // קבלת רשימת ארוחות והכנסה לדאטה בייס - חד פעמי!
        [HttpPost("LoadMeals")]
        public ActionResult<string> LoadMeals([FromBody] List<Meal> meals)
        {
            try
            {
                int successCount = 0;
                int failCount = 0;

                foreach (Meal meal in meals)
                {
                    try
                    {
                        int result = meal.InsertWithIngredients();
                        if (result > 0)
                        {
                            successCount++;
                        }
                        else
                        {
                            failCount++;
                        }
                    }
                    catch
                    {
                        failCount++;
                    }
                }

                return Ok($"Data Load Completed! Success: {successCount}, Failed: {failCount}");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }
    }
}
