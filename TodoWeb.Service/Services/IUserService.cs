using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Helpers;
using ToDoApp.Domain.AppsettingsConfigurations;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace ToDoApp.Application.Services
{
    public interface IUserService
    {
        public int Register(CreateUser data);
        public User Login(LoginUser data);

        string GenerateJwt(User user);
        public bool CheckEmailExist(string email);
        public User FindUserById(int id);
        string GenerateRefreshToken(int userId);
        User GetUserByRefreshToken(string refreshToken);
        public void DeleteOldRefreshToken(string refreshToken);
        public void DeleteOldAccessToken(int userId);

    }


    public class UserService : IUserService
    {
        private readonly IApplicationDbContext _context;
        private readonly JwtSettings _jwtSettings;

        public UserService(IApplicationDbContext context, IOptions<JwtSettings> jwtSettingOptions)
        {
            _context = context;
            _jwtSettings = jwtSettingOptions.Value;
        }

        public string GenerateJwt(User user)
        {
            var claims = new List<Claim>
            {
                new (ClaimTypes.NameIdentifier, user.Id.ToString()),
                new (ClaimTypes.Email, user.EmailAddress.ToString()),
                new (ClaimTypes.Role, user.Role.ToString()),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var token = new JwtSecurityToken(
                    issuer: _jwtSettings.Issuer,
                    audience: _jwtSettings.Audience,
                    claims = claims,
                    expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes),
                    signingCredentials: new SigningCredentials(
                        key,
                        SecurityAlgorithms.HmacSha256Signature
                    ));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public int Register(CreateUser data)
        {
            var salting = HashHelper.GenerateRandomString(100);
            data.PassWord += salting;
            var newUser = new User()
            {
                EmailAddress = data.EmailAddress,
                FullName = data.FullName,
                PassWord = HashHelper.BCriptHash(data.PassWord),
                Role = data.Role,
                Salting = salting,
            };
            _context.Users.Add(newUser);
            _context.SaveChanges();
            return newUser.Id;
        }

        public User Login(LoginUser data)
        {
            var user = _context.Users.FirstOrDefault(x => x.EmailAddress == data.Email);
            if (user == null)
            {
                return null;
            }

            data.Password += user.Salting;
            if (!HashHelper.BCriptVerify(data.Password, user.PassWord))
            {
                return null;
            }

            return user;
        }

        public bool CheckEmailExist(string email)
        {
            return _context.Users.Any(x => x.EmailAddress.Equals(email));
        }

        public User FindUserById(int id)
        {
            return _context.Users.FirstOrDefault(x => x.Id == id);
        }

        public string GenerateRefreshToken(int userId)
        {
            string refreshToken = HashHelper.GenerateRandomString(64);

            string hashedRefreshToken = HashHelper.Hash256(refreshToken);

            var data = new RefreshToken
            {
                UserId = userId,
                Token = hashedRefreshToken,
                ExpireTime = DateTime.UtcNow.AddDays(7)
            };

            _context.RefreshTokens.Add(data);
            _context.SaveChanges();
            return hashedRefreshToken;
        }

        public User GetUserByRefreshToken(string refreshToken)
        {
            var user = _context.RefreshTokens
                    .Where(x => x.Token == refreshToken && !x.IsRevoked && x.ExpireTime > DateTime.Now)
                    .Select(x => x.User)
                    .FirstOrDefault();

            return user;
        }

        public void DeleteOldRefreshToken(string refreshToken)
        {
            var entity = _context.RefreshTokens.FirstOrDefault(x => x.Token == refreshToken);

            if (entity == null)
            {
                return;
            }

            _context.RefreshTokens.Remove(entity);
            _context.SaveChanges();
        }

        public void DeleteOldAccessToken(int userId)
        {
            var entity = _context.RefreshTokens.Where(x => x.UserId == userId).ToList();

            if (entity == null)
            {
                return;
            }

            _context.RefreshTokens.RemoveRange(entity);
            _context.SaveChanges();
        }

    }
}
