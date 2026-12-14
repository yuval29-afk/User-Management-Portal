using LoginPage.Data;
using LoginPage.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;


namespace LoginPage.Controllers
{
    public class AccountController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        private readonly AppDbContext _context;

        public AccountController(AppDbContext context , IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Register model)
        {

            bool emailExists = _context.Users.Any(u => u.Email == model.Email);

            if (emailExists)
            {
                ModelState.AddModelError("Email", "This email is already registered.");
            }

            if (ModelState.IsValid)
            {

                User user = new User()

                {
                    Name = model.Name,
                    Email = model.Email,
                    Password = model.Password,
                    PhoneNo = model.PhoneNo,
                    DOB = model.DOB,
                    Role = "User"
                };

                _context.Users.Add(user);

                _context.SaveChanges();

                return RedirectToAction("Login");
            }
                
            return View(model);
        }

           


        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Login model)
        {
            if (ModelState.IsValid)
            {
                User? user = _context.Users.FirstOrDefault(u =>
                    u.Email ==  model.Email && 
                    u.Password == model.Password);
                
                if(user != null)
                {
                    List<Claim> claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Name, user.Name),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim("ProfileImage", user.ProfileImage ?? ""),
                        new Claim(ClaimTypes.Role, user.Role)
                    };

                    ClaimsIdentity identity = new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults.AuthenticationScheme);

                    ClaimsPrincipal principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        principal);

                    return RedirectToAction("Dashboard");
                }

                ModelState.AddModelError("","Invalid Email or Password");

            }

            return View(model);

        }

        //public IActionResult ThankYou()
        //{
        //    return View();
        //}

        [Authorize]
        public IActionResult User(string search)
        {
            List<User> users;

            if (string.IsNullOrWhiteSpace(search))
            {
                users = _context.Users.ToList();
            }
            else
            {
                users = _context.Users.Where(u => u.Name.Contains(search)).ToList();
            }
            ViewBag.Search = search;
            return View(users);
        }


        [Authorize]
        public IActionResult Edit(int id)
        {
       
            string? email = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;
            int loggedInUserId = int.Parse(
                    HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            User? user = _context.Users.Find(id);

            if (user == null)
            {
                return NotFound();
            }



            EditUser model = new EditUser()
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PhoneNo = user.PhoneNo,
                DOB = user.DOB,
                ProfileImage = user.ProfileImage
            };

            if (!HttpContext.User.IsInRole("Admin") && loggedInUserId != model.Id)
            {
                return Forbid();
            }

            return View(model);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(EditUser model)
        {
            if (ModelState.IsValid)
            {
                bool emailExists = _context.Users.Any(u => u.Email == model.Email && u.Id != model.Id);

                if (emailExists)
                {
                    ModelState.AddModelError("Email", "This email is already registered.");
                    return View(model);
                }

                int loggedInUserId = int.Parse(
                    HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                User? user = _context.Users.Find(model.Id);

                if (user == null)
                {
                    return NotFound();
                }

                // Only Admin OR the owner can edit
                if (!HttpContext.User.IsInRole("Admin") && loggedInUserId != model.Id)
                {
                    return Forbid();
                }

                if (model.ProfileImageFile != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");

                    string fileName = Guid.NewGuid().ToString() +
                                      Path.GetExtension(model.ProfileImageFile.FileName);

                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        model.ProfileImageFile.CopyTo(fileStream);
                    }

                    user.ProfileImage = fileName;
                }

                user.Name = model.Name;
                user.Email = model.Email;
                user.PhoneNo = model.PhoneNo;
                user.DOB = model.DOB;

                _context.SaveChanges();

                // Refresh claims ONLY if the logged in user edited themselves
                if (loggedInUserId == user.Id)
                {
                    List<Claim> claims = new()
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim("ProfileImage", user.ProfileImage ?? "")
                };

                    ClaimsIdentity identity = new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults.AuthenticationScheme);

                    ClaimsPrincipal principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        principal);
                }

                if (loggedInUserId == user.Id)
                    return RedirectToAction("Profile");

                return RedirectToAction("User");
            }

            return View(model);
        }


        [Authorize]
        public IActionResult Delete(int id)
        {
            int loggedInUserId = int.Parse(
                HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            User? user = _context.Users.Find(id);

            if (user == null)
            {
                return NotFound();
            }

            // Admin OR owner can delete
            if (!HttpContext.User.IsInRole("Admin") && loggedInUserId != id)
            {
                return Forbid();
            }

            return View(user);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Delete(User model)
        {
            int loggedInUserId = int.Parse(
                HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            User? user = _context.Users.Find(model.Id);

            if (user == null)
            {
                return NotFound();
            }

            // Admin OR owner can delete
            if (!HttpContext.User.IsInRole("Admin") && loggedInUserId != model.Id)
            {
                return Forbid();
            }

            _context.Users.Remove(user);
            _context.SaveChanges();

            // If user deleted themselves, log them out
            if (loggedInUserId == model.Id)
            {
                await HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);

                return RedirectToAction("Login");
            }

            return RedirectToAction("User");
        }

        public IActionResult HomePage()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Services()
        {
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        [Authorize]
        public IActionResult Dashboard()
        {
            ViewBag.TotalUsers = _context.Users.Count();

            ViewBag.RecentUsers = _context.Users
                .OrderByDescending(u => u.Id)
                .Take(5)
                .ToList();

            return View();
        }

        [Authorize]
        public IActionResult Profile()
        {
            string? email = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;

            if (email == null)
            {
                return RedirectToAction("Login");
            }

            User? user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            return View(user);
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(ForgotPassword model)
        {
            if (ModelState.IsValid)
            {
                User? user = _context.Users.FirstOrDefault(u =>
                    u.Email == model.Email);

                if (user != null)
                {
                    return RedirectToAction("ResetPassword",
                        new { id = user.Id });
                }

                ModelState.AddModelError("", "Email not found.");
            }

            return View(model);
        }

        public IActionResult ResetPassword(int id)
        {
            User? user = _context.Users.Find(id);

            if (user == null)
            {
                return RedirectToAction("ForgotPassword");
            }

            ResetPassword model = new ResetPassword()
            {
                Id = user.Id
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPassword model)
        {
            if (ModelState.IsValid)
            {
                User? user = _context.Users.Find(model.Id);

                if (user == null)
                {
                    return RedirectToAction("ForgotPassword");
                }


                if (user.Password == model.Password)
                {
                    ModelState.AddModelError("", "New password cannot be the same as the old password.");
                    return View(model);
                }

                user.Password = model.Password;
                _context.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(model);
        }

        public IActionResult Contact()
        {
            return View();
        }
        [Authorize]
        public IActionResult RemoveProfilePicture()
        {
            string? email = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;

            if (email == null)
            {
                return RedirectToAction("Login");
            }

            User? user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            if (!string.IsNullOrEmpty(user.ProfileImage))
            {
                string filePath = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    "uploads",
                    user.ProfileImage);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                user.ProfileImage = null;
                _context.SaveChanges();

                // Refresh authentication claims
                List<Claim> claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim("ProfileImage", user.ProfileImage ?? ""),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                ClaimsIdentity identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                ClaimsPrincipal principal = new ClaimsPrincipal(identity);

                HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal).Wait();
            }

            return RedirectToAction("Profile");
        }


    }
}



