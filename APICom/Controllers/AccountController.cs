using APICom.DataAccessLayer;
using APICom.Model;
using APICom.Repository;
using APICom.Repository.Interfaces;
using APICom.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using System.Web;
using System.IO;
using  System.Net.Mime;
using Microsoft.Net.Http.Headers;
using MimeTypes;

using ContentDispositionHeaderValue = Microsoft.Net.Http.Headers.ContentDispositionHeaderValue;
using MediaTypeHeaderValue = Microsoft.Net.Http.Headers.MediaTypeHeaderValue;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging;
//using ApplicationDbContext = APISC4.DataAccessLayer.ApplicationDbContext;

namespace APICom.Core.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Route("Account")]
    public class AccountController : ControllerBase
    {
        const string fileUploadPath = "C:\\Uploads\\Images\\";
    //    readonly Func<string, string, string, string, string, string> GetFilePath = (uploadType, customerId, fileExtenstion, UserRole, folderPath) => Path.Combine(folderPath + $"{UserRole}", $"{uploadType}_{customerId}_{Guid.NewGuid()}_{fileExtenstion}");

        readonly Func<string, string, string, string, string> GetFilePath = (customerId, fileExtenstion, UserRole, folderPath) => Path.Combine(folderPath + $"{UserRole}", $"{customerId}{fileExtenstion}");

        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IConfiguration _configuration;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly ApplicationDbContext databaseContext;
        private readonly IAccountRepository accountRepository;
        private readonly ILogger<AccountController> _logger;
        public AccountController(UserManager<ApplicationUser> userManager
            , RoleManager<IdentityRole> roleManager
            , SignInManager<ApplicationUser> signInManager
            , IConfiguration configuration
            , ApplicationDbContext applicationDbContext
            , IAccountRepository accountRepository
            , ILogger<AccountController> logger
            )
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.signInManager = signInManager;
            _configuration = configuration;
            databaseContext = applicationDbContext;
            this.accountRepository = accountRepository;
            _logger = logger;
        }





        [HttpPost("api/Account/Login")]
        [AllowAnonymous]
       // [Route("login")]

        public async Task<IActionResult> Login([FromBody] Login loginModel)
        {

            
            if (_configuration["ParamAPP:VersionApp"] != loginModel.VersionApp.ToString ())
            {
                _logger.LogInformation("Login Er Version:{Username} {Name}!", loginModel.Username,  "Login");
                return Unauthorized(new
                {
                    Status = "Error",
                    Message = "Error, Version obsolète, Veuillez installer la nouvelle version."

                });

            }
            

            var user = await userManager.FindByNameAsync(loginModel.Username);
            if (user != null
                && await userManager.CheckPasswordAsync(user, loginModel.Password)
                && (await signInManager.PasswordSignInAsync(user, loginModel.Password, false, false)).Succeeded)
            {
                RefreshTokenModel refreshTokenModel = await GenerateAccessToken(user);
                var rolesUser = await userManager.GetRolesAsync(user);
                string Role = rolesUser.First();
                _logger.LogInformation("Login Access:{Username}-Role{UserRole}, {Name}!", loginModel.Username , rolesUser, "Login");
                    return Ok(new
                    {
                        Status = "Success",
                        token = refreshTokenModel.Token,
                        refreshToken = refreshTokenModel.RefreshToken,
                        expiration = refreshTokenModel.Expiration,
                        role = Role

                    });
                
            }
            _logger.LogInformation("Login Unauthorized:{Username} {Name}!", loginModel.Username, "Login");
            return Unauthorized(new
            {
                Status = "Error",
                Message = "Error: Login ou mot de passe incorrect."

            });
        }

        /// <summary>
        /// Generate the access token
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private async Task<RefreshTokenModel> GenerateAccessToken(ApplicationUser user)
        {
            var userRoles = await userManager.GetRolesAsync(user);

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("id", user.Id)
            };

            foreach (var userRole in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, userRole));
            }

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.UtcNow.AddSeconds(600),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            var refreshTokenModel = new RefreshTokenModel
            {
                RefreshToken = (await GenerateRefreshToken(user.Id, token.Id)).Token,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = token.ValidTo
            };

            return refreshTokenModel;
        }

        /// <summary>
        /// Generate Refresh Token
        /// </summary>
        /// <param name="UserId"></param>
        /// <param name="TokenId"></param>
        /// <returns><see cref="Task{RefreshToken}"/></returns>
        private async Task<RefreshToken> GenerateRefreshToken(string UserId, string TokenId)
        {
            var refreshToken = new RefreshToken();
            var randomNumber = new byte[32];

            using (var randomNumerGenerator = RandomNumberGenerator.Create())
            {
                randomNumerGenerator.GetBytes(randomNumber);
                refreshToken.Token = Convert.ToBase64String(randomNumber);
                refreshToken.ExpiryDateTimeUtc = DateTime.UtcNow.AddMonths(6);
                refreshToken.CreatedDateTimeUtc = DateTime.UtcNow;
                refreshToken.UserId = UserId;
                refreshToken.JwtId = TokenId;
            }

            await databaseContext.AddAsync(refreshToken);
            await databaseContext.SaveChangesAsync();

            return refreshToken;
        }


        

        [HttpPost]
        [Route("RegisterV3")]
        public async Task<IActionResult> RegisterV3([FromBody] Register jsonData)
        {
            try
            {


                var HttpRequest = HttpContext.Request;
                var userExists = await userManager.FindByNameAsync(jsonData.Username);
                if (userExists != null)
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User already exists!" });
                                               
                ApplicationUser user = new ApplicationUser()
                {
                    Email = jsonData.Email,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    UserName = jsonData.Username,
                    IdDevice = jsonData.IdDevice,
                  
                };

                var result = await userManager.CreateAsync(user, jsonData.Password);
                if (!result.Succeeded)
                {
                    _logger.LogInformation("Register creation FAil:{Username}-Role{UserRole}, {Name}!", jsonData.Username, jsonData.Role, "Register");
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = result + ".....User creation failed! Vérifiez vos informations et réessayez." });
                }

                // Checking roles in database and creating if not exists
                if (!await roleManager.RoleExistsAsync(ApplicationUserRoles.Admin))
                    await roleManager.CreateAsync(new IdentityRole(ApplicationUserRoles.Admin));
                if (!await roleManager.RoleExistsAsync(ApplicationUserRoles.User))
                    await roleManager.CreateAsync(new IdentityRole(ApplicationUserRoles.User));
                
                // Add role to user
                if (!string.IsNullOrEmpty(jsonData.Role) && jsonData.Role == ApplicationUserRoles.Admin)
                {
                    await userManager.AddToRoleAsync(user, ApplicationUserRoles.Admin);
                }
                else
                {
                    await userManager.AddToRoleAsync(user, ApplicationUserRoles.User);
                }

                var profile = new Profile()
                {
                    Address1 = jsonData.Address1,
                    UserId = user.Id
                };

                await databaseContext.AddAsync(profile);
                await databaseContext.SaveChangesAsync();
                _logger.LogInformation("Register Success:{Username}-Role{UserRole}, {Name}!", jsonData.Username, jsonData.Role, "Register");
                return Ok(new Response { Status = "Success", Message = "User created successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message =  ".....User creation failed! " });


            }

        }
        [HttpPost]
        [Route("UpdateAccount")]
        public async Task<IActionResult> UdapteAccount([FromBody] Register jsonData)
        {
            try
            {
                var HttpRequest = HttpContext.Request;
                var user = await userManager.FindByNameAsync(jsonData.Username);
                if (user == null)
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User not exists!" });
                string CIN;
               
                    var list = new List<ParamUserModel>();
                    list = DbClientFactory<ResultatDbClient>.Instance.GetParmUser(jsonData.Username, jsonData.Role, _configuration.GetSection("ConnectionStrings").GetSection("ConnStr").Value);
                             
                user.Email = jsonData.Email;
                user.SecurityStamp = Guid.NewGuid().ToString();
                user.UserName = jsonData.Username;
                user.IdDevice = jsonData.IdDevice;
               

                var result = await userManager.UpdateAsync(user);
                return Ok(new Response { Status = "Success", Message = "User Updated successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = ".....User Update failed! " });


            }

        }
        
        [HttpPost]
        [Route("register-admin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] Register model)
        {
            var userExists = await userManager.FindByNameAsync(model.Username);
            if (userExists != null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User already exists!" });

            ApplicationUser user = new ApplicationUser()
            {
                Email = model.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
                UserName = model.Username
            };
            var result = await userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User creation failed! Please check user details and try again." });

            if (!await roleManager.RoleExistsAsync(ApplicationUserRoles.Admin))
                await roleManager.CreateAsync(new IdentityRole(ApplicationUserRoles.Admin));
            if (!await roleManager.RoleExistsAsync(ApplicationUserRoles.User))
                await roleManager.CreateAsync(new IdentityRole(ApplicationUserRoles.User));

            if (await roleManager.RoleExistsAsync(ApplicationUserRoles.Admin))
            {
                await userManager.AddToRoleAsync(user, ApplicationUserRoles.Admin);
            }

            return Ok(new Response { Status = "Success", Message = "User created successfully!" });
        }

        
        [HttpPost]
        [AllowAnonymous]
        [Route("ResetPassword")]
        public async Task<IActionResult> ResetPassword(string Username, string otp, string newPassword)
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(newPassword))
            {
                return BadRequest("Username & New Password should not be null or empty");
            }

            // Get Identity User details user user manager
            var user = await userManager.FindByNameAsync(Username);

            // getting token from otp
            var resetPasswordDetails = await databaseContext.ResetPasswords
                .Where(rp => rp.OTP == otp && rp.UserId == user.Id)
                .OrderByDescending(rp => rp.InsertDateTimeUTC)
                .FirstOrDefaultAsync();

            // Verify if token is older than 15 minutes
            var expirationDateTimeUtc = resetPasswordDetails.InsertDateTimeUTC.AddMinutes(15);

            if (expirationDateTimeUtc < DateTime.UtcNow)
            {
                return BadRequest("OTP is expired, please generate the new OTP");
            }

            var res = await userManager.ResetPasswordAsync(user
                , resetPasswordDetails.Token, newPassword);

            if (!res.Succeeded)
            {
                return BadRequest();
            }

            return Ok();
        }

       


        [HttpGet]
        [Authorize]
        [Route("UserInfo")]
        public IActionResult Userinfo(String MatEtd, string Role)
        {
            var list = new List<ParamUserModel>();

            list = DbClientFactory<ResultatDbClient>.Instance.GetParmUser(MatEtd, Role, _configuration.GetSection("ConnectionStrings").GetSection("ConnStr").Value);
            return Ok(list);
        }


      


    }



}