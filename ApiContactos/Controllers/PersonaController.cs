using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ApiContactos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonaController : ControllerBase
    {
        private readonly string conexion =
            "Server=localhost\\SQLEXPRESS;Database=contactos;Trusted_Connection=True;TrustServerCertificate=True;";

        [HttpGet]
        public IActionResult Get()
        {
            List<object> lista = new List<object>();

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Persona", con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new
                    {
                        id = reader["id"],
                        nombre = reader["nombre"].ToString(),
                        telefono = reader["telefono"].ToString()
                    });
                }
            }

            return Ok(lista);
        }
    }
}