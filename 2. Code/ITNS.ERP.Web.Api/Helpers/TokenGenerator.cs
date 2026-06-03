using ITNS.ERP.Web.Api.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers
{
    internal static class TokenGenerator
    {
        public static string GenerarTokenJWT(UsuarioInfo usuarioInfo)
        {
            // RECUPERAMOS LAS VARIABLES DE CONFIGURACIÓN
            var _ClaveSecreta = ConfigurationManager.AppSettings["JWT_SECRET_KEY"];
            var _Issuer = ConfigurationManager.AppSettings["JWT_ISSUER_TOKEN"];
            var _Audience = ConfigurationManager.AppSettings["JWT_AUDIENCE_TOKEN"];
            if (!Int32.TryParse(ConfigurationManager.AppSettings["JWT_EXPIRE_MINUTES"], out int _Expires))
                _Expires = 24;


            // CREAMOS EL HEADER //
            var _symmetricSecurityKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_ClaveSecreta));
            var _signingCredentials = new SigningCredentials(
                    _symmetricSecurityKey, SecurityAlgorithms.HmacSha256
                );
            var _Header = new JwtHeader(_signingCredentials);

            // CREAMOS LOS CLAIMS //
            var _Claims = new[] {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("UserId", usuarioInfo.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, usuarioInfo.UserName),
                new Claim("CompanyId",usuarioInfo.CompanyId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email,usuarioInfo.Email),
                new Claim("UserWarehouseId", usuarioInfo.WarehouseId.ToString())
            };

            

            // CREAMOS EL PAYLOAD //
            var _Payload = new JwtPayload(
                    issuer: _Issuer,
                    audience: _Audience,
                    claims: _Claims,
                    notBefore: DateTime.UtcNow,
                    expires: DateTime.UtcNow.AddHours(_Expires)
                );

            // GENERAMOS EL TOKEN //
            var _Token = new JwtSecurityToken(
                    _Header,
                    _Payload
                );

            return new JwtSecurityTokenHandler().WriteToken(_Token);
        }

       
    }
}