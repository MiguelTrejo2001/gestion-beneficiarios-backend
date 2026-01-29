using Microsoft.AspNetCore.Mvc;
using GestionBeneficiarios.Api.Data;
using GestionBeneficiarios.Api.Models;
using System.Data;
using Microsoft.Data.SqlClient;


namespace GestionBeneficiarios.Api.Controllers
{
    [ApiController]
    [Route("api/documentos")]
    public class DocumentoIdentidadController : ControllerBase
    {
        private readonly DatabaseContext _context;

        public DocumentoIdentidadController(DatabaseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var documentos = new List<DocumentoIdentidad>();

            using var connection = _context.GetConnection();
            using var command = new SqlCommand("sp_ListarDocumentosActivos", connection);
            command.CommandType = CommandType.StoredProcedure;

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                documentos.Add(new DocumentoIdentidad
                {
                    Id = (int)reader["Id"],
                    Nombre = reader["Nombre"].ToString()?? "",
                    Abreviatura = reader["Abreviatura"].ToString()?? "",
                    Pais = reader["Pais"].ToString()?? "",
                    Longitud = (int)reader["Longitud"],
                    SoloNumeros = (bool)reader["SoloNumeros"]
                });
            }

            return Ok(documentos);
        }
    }
}
