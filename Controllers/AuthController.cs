using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NoteJwtMvc.Data;
using NoteJwtMvc.Models;

namespace NoteJwtMvc.Controllers
{
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IPasswordHasher<AppUser> _hasher;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, IPasswordHasher<AppUser> hasher, IConfiguration config)
        {
            _db = db;
            _hasher = hasher;
            _config = config;
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterVm());

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            if (await _db.UsersTbl.AnyAsync(u => u.UserName == vm.UserName))
            {
                ModelState.AddModelError("UserName", "Username already exists.");
                return View(vm);
            }

            var user = new AppUser
            {
                UserName = vm.UserName,
                Email = vm.Email
            };
            user.PasswordHash = _hasher.HashPassword(user, vm.Password);

            _db.UsersTbl.Add(user);
            await _db.SaveChangesAsync();

            TempData["Msg"] = "Registration successful. Please login.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login() => View(new LoginVm());

        [HttpPost]
        public async Task<IActionResult> Login(LoginVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _db.UsersTbl.FirstOrDefaultAsync(u => u.UserName == vm.UserName);
            if (user is null)
            {
                ModelState.AddModelError("UserName", "Invalid credentials.");
                return View(vm);
            }

            var res = _hasher.VerifyHashedPassword(user, user.PasswordHash, vm.Password);
            if (res == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("UserName", "Invalid credentials.");
                return View(vm);
            }

            var jwtSection = _config.GetSection("Jwt");
            var issuer = jwtSection["Issuer"]!;
            var audience = jwtSection["Audience"]!;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiryMinutes = int.Parse(jwtSection["ExpiryMinutes"] ?? "60");

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName)
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            Response.Cookies.Append("AccessToken", tokenString, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddMinutes(expiryMinutes)
            });

            return RedirectToAction("Index", "Notes");
        }

        [Authorize]
        [HttpPost]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("AccessToken");
            TempData["Msg"] = "Logged out.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult NotAuthenticated() => View();
    }
}
