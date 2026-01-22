using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using GopalGauShakti.Models;


namespace GopalGauShakti.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _config;

        public HomeController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index() => View();
        public IActionResult About() => View();
        public IActionResult Organic() => View();
        public IActionResult Contact() => View();

        public IActionResult Products()
        {
            List<Product> items = new List<Product>();
            string con = _config.GetConnectionString("GopalDB");

            using (SqlConnection conn = new SqlConnection(con))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT ProductId, Name, Price, Unit, BaseQuantity, ImagePath FROM Products", conn);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    items.Add(new Product
                    {
                        ProductId = (int)dr["ProductId"],
                        Name = dr["Name"].ToString(),
                        Price = Convert.ToDecimal(dr["Price"]),
                        Unit = dr["Unit"].ToString(),
                        BaseQuantity = Convert.ToInt32(dr["BaseQuantity"]),
                        ImagePath = dr["ImagePath"].ToString()
                    });
                }
            }
            return View(items);
        }
        public IActionResult Details(int id)
        {
            Product item = null;
            string con = _config.GetConnectionString("GopalDB");

            using (SqlConnection conn = new SqlConnection(con))
            {
                SqlCommand cmd = new SqlCommand(
                @"SELECT ProductId, Name, Price, Unit, BaseQuantity, ImagePath,
                 PackInfo, UseInfo, NutrientInfo, Benefits, DeliveryNote
          FROM Products
          WHERE ProductId=@id", conn);

                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    item = new Product
                    {
                        ProductId = (int)dr["ProductId"],
                        Name = dr["Name"].ToString(),
                        Price = Convert.ToDecimal(dr["Price"]),
                        Unit = dr["Unit"].ToString(),
                        BaseQuantity = Convert.ToInt32(dr["BaseQuantity"]),
                        ImagePath = dr["ImagePath"].ToString(),

                        PackInfo = dr["PackInfo"]?.ToString(),
                        UseInfo = dr["UseInfo"]?.ToString(),
                        NutrientInfo = dr["NutrientInfo"]?.ToString(),
                        Benefits = dr["Benefits"]?.ToString(),
                        DeliveryNote = dr["DeliveryNote"]?.ToString()
                    };
                }
            }
            return View(item);
        }


    }
}
