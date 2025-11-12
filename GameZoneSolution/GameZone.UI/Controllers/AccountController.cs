using GameZone.Core.Domain.IdentityEntities;
using GameZone.Core.DTO;
using GameZone.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GameZone.UI.Controllers
{
    [Route("[Controller]")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [HttpGet("[action]")]
        [Authorize("NotAuthorized")]
        public IActionResult Register()
        {

            return View();
        }

        [HttpPost("[action]")]
        [Authorize("NotAuthorized")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            // Check for validation errors
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return View(registerDTO);
            }
            // Create an Object for this application user class to Create a new User
            ApplicationUser user = new ApplicationUser
            {
                UserName = registerDTO.Email,
                Email = registerDTO.Email,
                PersonName = registerDTO.Name,
                PhoneNumber = registerDTO.Phone,
            };
            // Create the User in the Database using UserManager in table : AspNetUsers
            IdentityResult result = await _userManager.CreateAsync(user, registerDTO.Password);
            if (result.Succeeded) // if user creation is successful that means the user is created
            {
                // check the UserType and assign role accordingly 
                if (registerDTO.UserType == UserTypeOptions.Admin)
                {
                    // create 'Admin' role  
                    // check if the role already exists or not 
                    if (await _roleManager.FindByNameAsync(UserTypeOptions.Admin.ToString()) is null)
                    { // role does not exist , create it in table : AspNetRoles
                        ApplicationRole adminRole = new ApplicationRole
                        {
                            Name = UserTypeOptions.Admin.ToString(),
                        };
                        await _roleManager.CreateAsync(adminRole);
                    }
                    // Add the new user to 'Admin' role in table : AspNetUserRoles
                    await _userManager.AddToRoleAsync(user, UserTypeOptions.Admin.ToString());
                }
                else
                {
                    // Create User Role
                    // Check if the role already exists or not
                    if (await _roleManager.FindByNameAsync(UserTypeOptions.User.ToString()) is null)
                    {
                        // user  does not exist , create it in table : AspNetRoles
                        ApplicationRole applicationRole = new ApplicationRole
                        {
                            Name = UserTypeOptions.User.ToString()
                        };
                        await _roleManager.CreateAsync(applicationRole);
                    }
                    // Add the new user into user role 'User' in table : AspNetUserRoles
                    await _userManager.AddToRoleAsync(user, UserTypeOptions.User.ToString());
                }

                // Sign in the User after successful registration in table (AspNetUsers)                                                  
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction(nameof(HomeController.Index), "Home");

            }
            else // if user creation failed then show the errors
            {
                foreach (IdentityError error in result.Errors)
                {
                    ModelState.AddModelError("Register", error.Description);
                }
                return View(registerDTO);
            }

        }

        [HttpGet("[action]")]
        [Authorize("NotAuthorized")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost("[action]")]
        [Authorize("NotAuthorized")]
        public async Task<IActionResult> Login(LoginDTO loginDTO, string? ReturnUrl)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return View(loginDTO);
            }
            // Sign in the User using SignInManager
            var result = await _signInManager.PasswordSignInAsync(loginDTO.Email, loginDTO.Password, isPersistent: false, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                // Admin
                ApplicationUser? user = await _userManager.FindByEmailAsync(loginDTO.Email);
                if (user != null)
                {
                    if (await _userManager.IsInRoleAsync(user, UserTypeOptions.Admin.ToString()))  // takes the user object and it searchs for the particular user in AspNetUserRoles
                    {
                        return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "Admin" });
                    }
                }
                if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                {
                    return LocalRedirect(ReturnUrl);
                }

                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            else
            {
                ModelState.AddModelError("Login", "Invalid Email or Password");
                return View(loginDTO);
            }

        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet("[action]")]
        [AllowAnonymous]
        public async Task<IActionResult> IsEmailAlreadyRegistered(string email)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return Json(true); // valid
            }
            else
            {
                return Json(false); // invalid
            }

        }



    }
}