using Microsoft.IdentityModel.Tokens;
using NuGet.Protocol.Plugins;
using OneSchool.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OneSchool.Auth
{
    public class Gettoken
    {
        public static string GetJwtToken(LoginResponse res, IConfiguration config, HttpContext context)
        {
            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var ip = "";

            context.Session.SetString("Token", Guid.NewGuid().ToString());
            context.Session.SetInt32("UserID", res.UserID);
            context.Session.SetString("FullName", res.FullName ?? "");
            context.Session.SetInt32("RoleID", res.RoleID);
            context.Session.SetString("RoleName", res.RoleName ?? "");
            context.Session.SetInt32("CompanyID", res.CompanyID);
            context.Session.SetString("CompanyName", res.CompanyName ?? "");
            context.Session.SetString("CompanyCode", res.CompanyCode ?? "");
            context.Session.SetString("UserLoginID", res.UserLoginID ?? "");
            context.Session.SetString("ClientIP", ip ?? "");
            context.Session.SetString("LoginTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, res.UserID.ToString()),
                new Claim(ClaimTypes.Name, res.FullName ?? ""),
                new Claim(ClaimTypes.Role, res.RoleID.ToString()),

                new Claim("RoleName", res.RoleName ?? ""),
                new Claim("CompanyID", res.CompanyID.ToString()),
                new Claim("CompanyName", res.CompanyName ?? ""),
                new Claim("CompanyCode", res.CompanyCode ?? ""),
                new Claim("UserLoginID", res.UserLoginID ?? ""),
                new Claim("ClientIP", ip ?? ""),
                new Claim("LoginTime", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"))
            };

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

            context.Session.SetString("JwtToken", jwtToken);

            return jwtToken;
        }
    }
}
