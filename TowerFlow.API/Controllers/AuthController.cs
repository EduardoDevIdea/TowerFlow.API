using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TowerFlow.API.Data;
using TowerFlow.API.Models;

namespace TowerFlow.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly TowerFlowDbContext _context;
    private readonly IConfiguration _config;

    public AuthController(TowerFlowDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public record LoginRequest(string Email, string Senha);

    [HttpPost("towerflow-suporte/login")]
    [AllowAnonymous]
    public async Task<IActionResult> LoginSuporte([FromBody] LoginRequest request)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.Papel == "suporte");

        if (usuario == null || !usuario.Ativo)
            return Unauthorized(new { mensagem = "Usuário inválido ou inativo." });

        if (!BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
            return Unauthorized(new { mensagem = "Credenciais inválidas." });

        var token = GerarToken(usuario);
        return Ok(new { token, papel = usuario.Papel, nome = usuario.Nome });
    }

    [HttpPost("towerflow/login")]
    [AllowAnonymous]
    public async Task<IActionResult> LoginCondominio([FromBody] LoginRequest request)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Condominio)
            .FirstOrDefaultAsync(u => u.Email == request.Email
                && (u.Papel == "administrador" || u.Papel == "portaria"));

        if (usuario == null)
            return Unauthorized(new { mensagem = "Credenciais inválidas." });

        if (!usuario.Ativo)
            return Unauthorized(new { mensagem = "Usuário inativo. Contate o suporte." });

        if (usuario.Condominio == null || !usuario.Condominio.Ativo)
            return Unauthorized(new { mensagem = "Condomínio inativo. Contate o suporte." });

        if (!BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
            return Unauthorized(new { mensagem = "Credenciais inválidas." });

        var token = GerarToken(usuario);
        return Ok(new { token, papel = usuario.Papel, nome = usuario.Nome, idCondominio = usuario.IdCondominio });
    }

    private string GerarToken(Usuario usuario)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, $"{usuario.Nome} {usuario.Sobrenome}"),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Papel)
        };

        if (usuario.IdCondominio.HasValue)
            claims.Add(new Claim("id_condominio", usuario.IdCondominio.Value.ToString()));

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}