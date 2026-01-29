using Microsoft.AspNetCore.Mvc;
using GestionBeneficiarios.Api.Data;
using GestionBeneficiarios.Api.Models;
using System.Data;
using Microsoft.Data.SqlClient;


namespace GestionBeneficiarios.Api.Controllers
{
    [ApiController]
    [Route("api/beneficiarios")]
    public class BeneficiarioController : ControllerBase
    {
        private readonly DatabaseContext _context;

        public BeneficiarioController(DatabaseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var lista = new List<object>();

            using var connection = _context.GetConnection();
            using var command = new SqlCommand("sp_ListarBeneficiarios", connection);
            command.CommandType = CommandType.StoredProcedure;

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new
                {
                    Id = reader["Id"],
                    Nombres = reader["Nombres"],
                    Apellidos = reader["Apellidos"],
                    DocumentoIdentidadId = reader["DocumentoIdentidadId"],
                    NumeroDocumento = reader["NumeroDocumento"],
                    FechaNacimiento = Convert.ToDateTime(reader["FechaNacimiento"])
        .ToString("yyyy-MM-dd"),
                    Sexo = reader["Sexo"],
                    TipoDocumento = reader["TipoDocumento"]
                });


            }

            return Ok(lista);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Beneficiario b)
        {
            using var connection = _context.GetConnection();
            using var command = new SqlCommand("sp_InsertarBeneficiario", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@Nombres", b.Nombres);
            command.Parameters.AddWithValue("@Apellidos", b.Apellidos);
            command.Parameters.AddWithValue("@DocumentoIdentidadId", b.DocumentoIdentidadId);
            command.Parameters.AddWithValue("@NumeroDocumento", b.NumeroDocumento);
            command.Parameters.AddWithValue("@FechaNacimiento", b.FechaNacimiento);
            command.Parameters.AddWithValue("@Sexo", b.Sexo);

            connection.Open();
            command.ExecuteNonQuery();

            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Beneficiario b)
        {
            using var connection = _context.GetConnection();
            using var command = new SqlCommand("sp_ActualizarBeneficiario", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@Nombres", b.Nombres);
            command.Parameters.AddWithValue("@Apellidos", b.Apellidos);
            command.Parameters.AddWithValue("@DocumentoIdentidadId", b.DocumentoIdentidadId);
            command.Parameters.AddWithValue("@NumeroDocumento", b.NumeroDocumento);
            command.Parameters.AddWithValue("@FechaNacimiento", b.FechaNacimiento);
            command.Parameters.AddWithValue("@Sexo", b.Sexo);

            connection.Open();
            command.ExecuteNonQuery();

            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using var connection = _context.GetConnection();
            using var command = new SqlCommand("sp_EliminarBeneficiario", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@Id", id);

            connection.Open();
            command.ExecuteNonQuery();

            return Ok();
        }
    }
}
