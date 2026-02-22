using HW1_ShirMuharer_EdenChen_Group39.DAL;

namespace HW1_ShirMuharer_EdenChen_Group39.Models
{
    public class Meal
    {
        int id;
        string name;
        string category;
        string area;
        string instructions;
        string image;
        string video;
        string source;
        List<string> ingredients = new List<string>();

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Category { get => category; set => category = value; }
        public string Area { get => area; set => area = value; }
        public string Instructions { get => instructions; set => instructions = value; }
        public string Image { get => image; set => image = value; }
        public string Video { get => video; set => video = value; }
        public string Source { get => source; set => source = value; }
        public List<string> Ingredients { get => ingredients; set => ingredients = value; }

        public Meal(int id, string name, string category, string area, string instructions, string image, string video, string source, List<string> ingredients)
        {
            Id = id;
            Name = name;
            Category = category;
            Area = area;
            Instructions = instructions;
            Image = image;
            Video = video;
            Source = source;
            Ingredients = ingredients;
        }

        public Meal() { }

        //--------------------------------------------------------------------------------------------------
        // Read all meals
        //--------------------------------------------------------------------------------------------------
        public List<Meal> Read()
        {
            DBservices dbs = new DBservices();
            return dbs.GetAllMeals();
        }

        //--------------------------------------------------------------------------------------------------
        // Get meals by name
        //--------------------------------------------------------------------------------------------------
        public List<Meal> GetByName(string name)
        {
            DBservices dbs = new DBservices();
            return dbs.GetMealsByName(name);
        }

        //--------------------------------------------------------------------------------------------------
        // Delete meal
        //--------------------------------------------------------------------------------------------------
        public bool DeleteMeal(int id)
        {
            DBservices dbs = new DBservices();
            return dbs.DeleteMeal(id);
        }

        //--------------------------------------------------------------------------------------------------
        // Get all ingredients (distinct)
        //--------------------------------------------------------------------------------------------------
        public List<string> GetAllIngredients()
        {
            DBservices dbs = new DBservices();
            return dbs.GetAllIngredients();
        }

        //--------------------------------------------------------------------------------------------------
        // Get meals by ingredients
        //--------------------------------------------------------------------------------------------------
        public List<Meal> GetByIngredients(List<string> ingredients)
        {
            DBservices dbs = new DBservices();
            return dbs.GetMealsByIngredients(ingredients);
        }

        //--------------------------------------------------------------------------------------------------
        // Insert meal with ingredients (For First Data Load)
        //--------------------------------------------------------------------------------------------------
        public int InsertWithIngredients()
        {
            DBservices dbs = new DBservices();
            return dbs.InsertMealWithIngredients(this);
        }
    }
}
