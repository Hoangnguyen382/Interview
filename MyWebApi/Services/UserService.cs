using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MimeKit.Cryptography;
using MimeKit.Encodings;
using MyWebApi.Interface.IService;
using MyWebApi.Interface.IRepository;
using MyWebApi.Model;
using MyWebApi.Model.DTOs;
using System.Security.Cryptography;

namespace MyWebApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        public UserService(IUserRepository userRepository, IEmailService emailService, IConfiguration configuration)
        {
            _emailService = emailService;
            _userRepository = userRepository;
            _configuration = configuration;
        }
        public async Task<User?> CreateUserAsync(UserDTO user)
        {
            var existingUser = await _userRepository.GetUserByEmailAsync(user.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Email already exists");
            }
            if (!IsPasswordStrong(user.Password))
            {
                throw new ArgumentException("Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, and one special character.");
            }
            // mã hóa mật khẩu
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            // Create token to vrify account
            var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            // tạo link verify new account
            var baseUrl = _configuration["AppSettings:BaseUrl"];
            var verifyLink = $"{baseUrl}/verify-email?token={token}";

            var newUser = new User
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = DateTime.Now,
                VerificationToken = token,
                IsEmailVerified = false,
            };
            await _userRepository.CreateUserAsync(newUser);
            // send email
            var emailBody = $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <style>
                    body {{
                        font-family: Arial, sans-serif;
                        background-color: #f4f4f4;
                        margin: 0;
                        padding: 0;
                    }}
                    .container {{
                        max-width: 600px;
                        margin: 20px auto;
                        background-color: #ffffff;
                        padding: 20px;
                        border-radius: 8px;
                        box-shadow: 0 4px 6px rgba(0,0,0,0.1);
                    }}
                    .header {{
                        text-align: center;
                        padding-bottom: 20px;
                    }}
                    .header h1 {{
                        color: #333333;
                    }}
                    .content {{
                        font-size: 16px;
                        line-height: 1.6;
                        color: #555555;
                    }}
                    .button {{
                        display: inline-block;
                        padding: 12px 25px;
                        margin: 20px 0;
                        background-color: #28a745;
                        color: #ffffff !important;
                        text-decoration: none;
                        border-radius: 5px;
                        font-weight: bold;
                    }}
                    .footer {{
                        text-align: center;
                        font-size: 12px;
                        color: #888888;
                        margin-top: 30px;
                    }}
                    .social-icons img {{
                        width: 30px;
                        margin: 0 5px;
                    }}
                </style>
                </head>
                <body>
                <div class='container'>
                    <div class='header'>
                        <h1>You're almost there!</h1>
                        <p>Just confirm your email to activate your account</p>
                    </div>
                    <div class='content'>
                        <p>Hello <strong>{user.FirstName} {user.LastName}</strong>,</p>
                        <p>Thanks for signing up! Please click the button below to verify your email address and activate your account.</p>
                        <p style='text-align:center;'>
                            <a href='{verifyLink}' class='button'>Activate Your Account</a>
                        </p>
                        <p>If you didn’t request this, you can safely ignore this email.</p>
                    </div>
                    <div class='footer'>
                        <p>Cheers,<br/>The Team</p>
                        <div class='social-icons'>
                            <a href='#'><img src='https://cdn-icons-png.flaticon.com/512/145/145802.png'/></a>
                            <a href='#'><img src='https://cdn-icons-png.flaticon.com/512/145/145805.png'/></a>
                            <a href='#'><img src='https://cdn-icons-png.flaticon.com/512/145/145812.png'/></a>
                        </div>
                        <p><a href='#'>Unsubscribe</a> - <a href='#'>Preferences</a></p>
                    </div>
                </div>
                </body>
                </html>
                ";
            await _emailService.SendEmailAsync(user.Email, "Welcome", emailBody);
            return newUser;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            var item = await _userRepository.GetUserByIdAsync(id);
            if (item == null)
                throw new KeyNotFoundException("Menu item not found");

            return item;
        }
        public async Task<User?> VerifyEmailAsync(string token)
        {
            var user = await _userRepository.GetUserByVerificationTokenAsync(token);
            if (user == null) return null;
            user.IsEmailVerified = true;
            user.VerificationToken = null;
            await _userRepository.UpdateUserAsync(user);
            return user;
        }


        // define token
        public string GenerateJwtToken(User user)
        {
            var secretKey = _configuration["Jwt:Key"];
            var formatKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(formatKey, SecurityAlgorithms.HmacSha256);

            // tạo claims
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserID.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            };
            // tạo token
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task<string?> LoginAsync(LoginDTO loginDTO)
        {
            var user = await _userRepository.GetUserByEmailAsync(loginDTO.Email);

            if (user == null)
            {
                return null;
            }
            //check password
            if (!BCrypt.Net.BCrypt.Verify(loginDTO.Password, user.Password))
            {
                return null;
            }
            // check if email is verified
            if (!user.IsEmailVerified)
            {
                return null;
            }
            var token = GenerateJwtToken(user);
            return token;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetUserByEmailAsync(email);
        }
        private bool IsPasswordStrong(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            bool hasUpperCase = password.Any(char.IsUpper);
            bool hasLowerCase = password.Any(char.IsLower);
            bool hasSpecialChar = password.Any(ch => !char.IsLetterOrDigit(ch));

            return hasUpperCase && hasLowerCase && hasSpecialChar;
        }
    }
}