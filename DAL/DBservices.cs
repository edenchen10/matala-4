using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HW1_ShirMuharer_EdenChen_Group39.Models;
using Microsoft.Extensions.Configuration;

namespace HW1_ShirMuharer_EdenChen_Group39.DAL
{
    public class DBservices
    {
        public DBservices()
        {
        }

        public void RemoveMealFromUser(int userId, int mealId)
        {
            SqlConnection con;
            SqlCommand cmd;
            try { con = connect("myProjDB"); }
            catch (Exception ex) { throw (ex); }

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@UserId", userId);
            paramDic.Add("@MealId", mealId);

            cmd = CreateCommandWithStoredProcedureGeneral("SP_UsersMeals_RemoveMealFromUser", con, paramDic);
            try { cmd.ExecuteNonQuery(); }
            catch (Exception ex) { throw (ex); }
            finally { if (con != null) con.Close(); }
        }

        //--------------------------------------------------------------------------------------------------
        // Connect to database
        //--------------------------------------------------------------------------------------------------
        public SqlConnection connect(String conString)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json").Build();
            string cStr = configuration.GetConnectionString(conString);
            SqlConnection con = new SqlConnection(cStr);
            con.Open();
            return con;
        }

        //--------------------------------------------------------------------------------------------------
        // Create SqlCommand with Stored Procedure
        //--------------------------------------------------------------------------------------------------
        private SqlCommand CreateCommandWithStoredProcedureGeneral(String spName, SqlConnection con, Dictionary<string, object> paramDic)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = spName;
            cmd.CommandTimeout = 10;
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            if (paramDic != null)
                foreach (KeyValuePair<string, object> param in paramDic)
                {
                    cmd.Parameters.AddWithValue(param.Key, param.Value);
                }

            return cmd;
        }

        //==================================================================================================
        // USERS METHODS
        //==================================================================================================

        //--------------------------------------------------------------------------------------------------
        // Get All Users
        //--------------------------------------------------------------------------------------------------
        public List<User> GetAllUsers()
        {
            SqlConnection con;
            SqlCommand cmd;
            List<User> users = new List<User>();

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Users_GetAll", con, null);
            SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                while (dataReader.Read())
                {
                    User u = new User();
                    u.Id = Convert.ToInt32(dataReader["Id"]);
                    u.Name = dataReader["Name"].ToString();
                    u.Email = dataReader["Email"].ToString();
                    u.Password = dataReader["Password"].ToString();
                    u.Active = Convert.ToBoolean(dataReader["Active"]);
                    users.Add(u);
                }
                return users;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //--------------------------------------------------------------------------------------------------
        // Register User
        //--------------------------------------------------------------------------------------------------
        public User RegisterUser(User user)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@Name", user.Name);
            paramDic.Add("@Email", user.Email);
            paramDic.Add("@Password", user.Password);
            paramDic.Add("@Active", user.Active);

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Users_Register", con, paramDic);
            SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                if (dataReader.Read())
                {
                    int id = Convert.ToInt32(dataReader["Id"]);
                    if (id == -1)
                    {
                        return null; // Email already exists
                    }
                    user.Id = id;
                    user.Name = dataReader["Name"].ToString();
                    user.Email = dataReader["Email"].ToString();
                    user.Password = dataReader["Password"].ToString();
                    user.Active = Convert.ToBoolean(dataReader["Active"]);
                    return user;
                }
                return null;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //--------------------------------------------------------------------------------------------------
        // Login User
        //--------------------------------------------------------------------------------------------------
        public User LoginUser(string email, string password)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@Email", email);
            paramDic.Add("@Password", password);

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Users_Login", con, paramDic);
            SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                if (dataReader.Read())
                {
                    User u = new User();
                    u.Id = Convert.ToInt32(dataReader["Id"]);
                    u.Name = dataReader["Name"].ToString();
                    u.Email = dataReader["Email"].ToString();
                    u.Password = dataReader["Password"].ToString();
                    u.Active = Convert.ToBoolean(dataReader["Active"]);
                    return u;
                }
                return null; // User not found
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //--------------------------------------------------------------------------------------------------
        // Update User
        //--------------------------------------------------------------------------------------------------
        public User UpdateUser(User user)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@Id", user.Id);
            paramDic.Add("@Name", user.Name);
            paramDic.Add("@Email", user.Email);
            paramDic.Add("@Password", user.Password);
            paramDic.Add("@Active", user.Active);

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Users_Update", con, paramDic);
            SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                if (dataReader.Read())
                {
                    int id = Convert.ToInt32(dataReader["Id"]);
                    if (id == -1)
                    {
                        return null; // User not found
                    }
                    if (id == -2)
                    {
                        return null; // Email already exists
                    }
                    user.Id = id;
                    user.Name = dataReader["Name"].ToString();
                    user.Email = dataReader["Email"].ToString();
                    user.Password = dataReader["Password"].ToString();
                    user.Active = Convert.ToBoolean(dataReader["Active"]);
                    return user;
                }
                return null;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //--------------------------------------------------------------------------------------------------
        // Get User Meals
        //--------------------------------------------------------------------------------------------------
        public List<Meal> GetUserMeals(int userId)
        {
            SqlConnection con;
            SqlCommand cmd;
            List<Meal> meals = new List<Meal>();

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@UserId", userId);

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Users_GetUserMeals", con, paramDic);
            SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                while (dataReader.Read())
                {
                    Meal m = new Meal();
                    m.Id = Convert.ToInt32(dataReader["Id"]);
                    m.Name = dataReader["Name"].ToString();
                    m.Category = dataReader["Category"].ToString();
                    m.Area = dataReader["Area"].ToString();
                    m.Instructions = dataReader["Instructions"].ToString();
                    m.Image = dataReader["Image"].ToString();
                    m.Video = dataReader["Video"].ToString();
                    m.Source = dataReader["Source"].ToString();
                    meals.Add(m);
                }
                return meals;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //==================================================================================================
        // MEALS METHODS
        //==================================================================================================

        //--------------------------------------------------------------------------------------------------
        // Get All Meals
        //--------------------------------------------------------------------------------------------------
        public List<Meal> GetAllMeals()
        {
            SqlConnection con;
            SqlCommand cmd;
            List<Meal> meals = new List<Meal>();

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Meals_GetAll", con, null);
            SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                while (dataReader.Read())
                {
                    Meal m = new Meal();
                    m.Id = Convert.ToInt32(dataReader["Id"]);
                    m.Name = dataReader["Name"].ToString();
                    m.Category = dataReader["Category"].ToString();
                    m.Area = dataReader["Area"].ToString();
                    m.Instructions = dataReader["Instructions"].ToString();
                    m.Image = dataReader["Image"].ToString();
                    m.Video = dataReader["Video"].ToString();
                    m.Source = dataReader["Source"].ToString();
                    meals.Add(m);
                }
                return meals;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //--------------------------------------------------------------------------------------------------
        // Get Meals By Name
        //--------------------------------------------------------------------------------------------------
        public List<Meal> GetMealsByName(string name)
        {
            SqlConnection con;
            SqlCommand cmd;
            List<Meal> meals = new List<Meal>();

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@Name", name);

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Meals_GetByName", con, paramDic);
            SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                while (dataReader.Read())
                {
                    Meal m = new Meal();
                    m.Id = Convert.ToInt32(dataReader["Id"]);
                    m.Name = dataReader["Name"].ToString();
                    m.Category = dataReader["Category"].ToString();
                    m.Area = dataReader["Area"].ToString();
                    m.Instructions = dataReader["Instructions"].ToString();
                    m.Image = dataReader["Image"].ToString();
                    m.Video = dataReader["Video"].ToString();
                    m.Source = dataReader["Source"].ToString();
                    meals.Add(m);
                }
                return meals;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //--------------------------------------------------------------------------------------------------
        // Delete Meal
        //--------------------------------------------------------------------------------------------------
        public bool DeleteMeal(int id)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@Id", id);

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Meals_Delete", con, paramDic);

            try
            {
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                if (dataReader.Read())
                {
                    int success = Convert.ToInt32(dataReader["Success"]);
                    return success == 1;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //--------------------------------------------------------------------------------------------------
        // Get All Ingredients (Distinct)
        //--------------------------------------------------------------------------------------------------
        public List<string> GetAllIngredients()
        {
            SqlConnection con;
            SqlCommand cmd;
            List<string> ingredients = new List<string>();

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Meals_GetAllIngredients", con, null);
            SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                while (dataReader.Read())
                {
                    ingredients.Add(dataReader["IngredientName"].ToString());
                }
                return ingredients;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //--------------------------------------------------------------------------------------------------
        // Get Meals By Ingredients
        //--------------------------------------------------------------------------------------------------
        public List<Meal> GetMealsByIngredients(List<string> ingredients)
        {
            SqlConnection con;
            SqlCommand cmd;
            List<Meal> meals = new List<Meal>();

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            // Join ingredients with comma
            string ingredientsStr = string.Join(",", ingredients);

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@Ingredients", ingredientsStr);

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Meals_GetByIngredients", con, paramDic);
            SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                while (dataReader.Read())
                {
                    Meal m = new Meal();
                    m.Id = Convert.ToInt32(dataReader["Id"]);
                    m.Name = dataReader["Name"].ToString();
                    m.Category = dataReader["Category"].ToString();
                    m.Area = dataReader["Area"].ToString();
                    m.Instructions = dataReader["Instructions"].ToString();
                    m.Image = dataReader["Image"].ToString();
                    m.Video = dataReader["Video"].ToString();
                    m.Source = dataReader["Source"].ToString();
                    meals.Add(m);
                }
                return meals;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //--------------------------------------------------------------------------------------------------
        // Insert Meal with Ingredients (For First Data Load)
        //--------------------------------------------------------------------------------------------------
        public int InsertMealWithIngredients(Meal meal)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            string ingredientsStr = "";
            if (meal.Ingredients != null && meal.Ingredients.Count > 0)
            {
                ingredientsStr = string.Join(",", meal.Ingredients);
            }

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@Name", meal.Name);
            paramDic.Add("@Category", meal.Category ?? "");
            paramDic.Add("@Area", meal.Area ?? "");
            paramDic.Add("@Instructions", meal.Instructions ?? "");
            paramDic.Add("@Image", meal.Image ?? "");
            paramDic.Add("@Video", meal.Video ?? "");
            paramDic.Add("@Source", meal.Source ?? "");
            paramDic.Add("@Ingredients", ingredientsStr);

            cmd = CreateCommandWithStoredProcedureGeneral("SP_Meals_InsertWithIngredients", con, paramDic);

            try
            {
                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                return newId;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //==================================================================================================
        // USERS-MEALS METHODS
        //==================================================================================================

        //--------------------------------------------------------------------------------------------------
        // Add Meal To User
        //--------------------------------------------------------------------------------------------------
        public int AddMealToUser(int userId, int mealId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@UserId", userId);
            paramDic.Add("@MealId", mealId);

            cmd = CreateCommandWithStoredProcedureGeneral("SP_UsersMeals_AddMealToUser", con, paramDic);

            try
            {
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                if (dataReader.Read())
                {
                    return Convert.ToInt32(dataReader["Success"]);
                    // 1 = success, 0 = already exists, -1 = user not found, -2 = meal not found
                }
                return 0;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }
    }
}
