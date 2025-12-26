using Microsoft.AspNetCore.Mvc;
using Npgsql;

[ApiController]
[Route("api/test")]
public class TestDbController : ControllerBase
{
    private readonly IConfiguration _config;

    public TestDbController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet("db")]
    public IActionResult TestDb()
    {
        try
        {
            using var conn = new NpgsqlConnection(
                _config.GetConnectionString("DefaultConnection")
            );
            conn.Open();
            return Ok("DB CONNECTED 🔥");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
