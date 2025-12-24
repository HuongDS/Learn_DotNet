using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Services;

namespace ToDoApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IGoogleCredentialService _googleCredentialService;
        private readonly IConfiguration _configuration;

        public UserController(IUserService userService, IGoogleCredentialService googleCredentialService, IConfiguration configuration)
        {
            _userService = userService;
            _googleCredentialService = googleCredentialService;
            _configuration = configuration;
        }

        [HttpPost]
        public IActionResult Register(CreateUser data)
        {
            return Ok(_userService.Register(data));
        }

        [HttpPost("/login")]
        public IActionResult Login(LoginUser data)
        {
            var user = _userService.Login(data);
            if (user == null)
            {
                return BadRequest("Username or password is wrong !");
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Role", user.Role.ToString());

            return Ok("Login successfully!");
        }

        [HttpPost("/login-cookies")]
        public async Task<IActionResult> LoginCookies(LoginUser data)
        {
            var user = _userService.Login(data);
            if (user == null)
            {
                return BadRequest("Username or password is wrong !");
            }

            var claims = new List<Claim>
           {
               new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
               new Claim(ClaimTypes.Role, "Admin"),
               new Claim("UserId", "12345"),
           };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPricipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPricipal);

            return Ok("Login successfully!");
        }

        [HttpPost("/login-jwt")]
        public async Task<IActionResult> LoginJwt(LoginUser data)
        {
            var user = _userService.Login(data);
            if (user == null)
            {
                return BadRequest("Username or password is wrong !");
            }

            _userService.DeleteOldAccessToken(user.Id);

            var accessToken = _userService.GenerateJwt(user);
            var refreshToken = _userService.GenerateRefreshToken(user.Id);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTime.UtcNow.AddDays(7),
            };

            HttpContext.Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);

            return Ok(accessToken);
        }

        [HttpPost("login-google")]
        public async Task<IActionResult> LoginGoogle(GoogleLoginModel model)
        {

            var clientId = _configuration["GoogleAuthentication:ClientId"];
            //var clientId = "84015124226-baippu8pf7bia7rgjeme5uq3s8b06cqb.apps.googleusercontent.com";
            var payload = await _googleCredentialService.VerifyCredential(clientId, model.Credential);

            var email = payload.Email;

            var newId = 0;

            if (!_userService.CheckEmailExist(email))
            {
                var newUser = new CreateUser
                {
                    EmailAddress = email,
                    PassWord = "",
                    FullName = payload.Name,
                    Role = Domain.Entities.Role.Student
                };
                newId = _userService.Register(newUser);
            }

            var user = _userService.FindUserById(newId);

            var jwt = _userService.GenerateJwt(user);

            return Ok(jwt);
        }

        [HttpPost("refresh-token")]
        public IActionResult RefreshToken()
        {
            var isExist = HttpContext.Request.Cookies.TryGetValue("refreshToken", out var refreshToken);

            if (!isExist)
            {
                return Unauthorized("Refresh token is not found.");
            }

            var user = _userService.GetUserByRefreshToken(refreshToken!);

            if (user == null)
            {
                return Unauthorized("Refresh token is not found.");
            }

            _userService.DeleteOldAccessToken(user.Id);
            _userService.DeleteOldRefreshToken(refreshToken!);

            var accessToken = _userService.GenerateJwt(user);
            var newRefreshToken = _userService.GenerateRefreshToken(user.Id);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTime.Now.AddDays(7)
            };

            HttpContext.Response.Cookies.Append("refreshToken", newRefreshToken, cookieOptions);

            return Ok(accessToken);
        }


        [HttpPost("/logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok("Log out successfully!");
        }

        [HttpPost("Revoke")]
        public IActionResult Revoke(int userId)
        {

            return Ok();
        }
    }
}
