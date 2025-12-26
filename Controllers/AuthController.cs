using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Npgsql;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        using var conn = new NpgsqlConnection(
            _config.GetConnectionString("DefaultConnection")
        );
        conn.Open();

        var cmd = new NpgsqlCommand(
            "SELECT password FROM users WHERE username = @username",
            conn
        );
        cmd.Parameters.AddWithValue("username", request.Username);

        var result = cmd.ExecuteScalar();

        if (result == null)
        {
            return Unauthorized("Username tidak ditemukan");
        }

        if (result.ToString() != request.Password)
        {
            return Unauthorized("Password salah");
        }

        return Ok(new { message = "Login berhasil 🎉" });
    }
}
