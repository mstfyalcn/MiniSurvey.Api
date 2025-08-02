using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MiniSurvey.Data.Interfaces;
using MiniSurvey.Data.Models.Entities;
using MiniSurvey.Data.Models.Results;
using MiniSurvey.Service.Interfaces;

namespace MiniSurvey.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;
        public AuthService(IUserRepository userRepo, IConfiguration configuration)
        {
            _userRepo = userRepo;
            _config = configuration;
        }

        public async Task<RegisterResult> LoginAsync(string username, string password)
        {
            var user = await _userRepo.GetByUsernameAsync(username);
            if (user == null || user.Password != password)
            {
                return new RegisterResult
                {
                    Success = false,
                    ErrorMessage = "Invalid username or password"
                };
            }

            string key = _config["JwtSettings:SecretKey"];
            string issuer = _config["JwtSettings:Issuer"];
            string audience = _config["JwtSettings:Audience"];
            int expiryHours = int.Parse(_config["JwtSettings:ExpiryHours"] ?? "1");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.UniqueName, user.Username)
    };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(expiryHours),
                signingCredentials: credentials
            );

            string tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new RegisterResult
            {
                Success = true,
                Token = tokenString
            };
        }

        public async Task<RegisterResult> RegisterAsync(User newUser)
        {
            var existingUser = await _userRepo.GetByUsernameAsync(newUser.Username);
            if (existingUser != null)
            {
                return new RegisterResult
                {
                    Success = false,
                    ErrorMessage = "Username already exists."
                };
            }

            await _userRepo.CreateAsync(newUser);
            return new RegisterResult { Success = true };
        }
    }
}
