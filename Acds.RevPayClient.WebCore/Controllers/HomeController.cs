using Acds.Core.AccessManagement.Infrastructures;
using Acds.Core.AccessManagement.Services; 
using Acds.Core.AccessManagement.Workflows;
using Acds.Core.Cryptography;
using Acds.RevPayClient.Services.Branches;
using Acds.RevPayClient.WebCore.Models;
using Acds.RevPayClient.WebCore.ViewModels;
using Acds.RevPayClient.WebCore.ViewModels.Login;
using Acds.RevPayClient.WebCore.ViewModels.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Diagnostics;
using System.Security.Claims;

namespace Acds.RevPayClient.WebCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly Acds.Core.AccessManagement.Authentications.IAuthenticationService _authenticationService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserPasswordsService _userPasswordsService;
        private readonly IBranchService _branchService;
        private readonly IUserService _userService;
        private readonly IUserActivationService _activationService;

        private readonly IUserMgmtFlows _userMgmtFlows;
        private readonly IEncryptionService _encryptionService;

        public HomeController ( ILogger<HomeController> logger, Acds.Core.AccessManagement.Authentications.IAuthenticationService authenticationService, IUserPasswordsService userPasswordsService, IUserService userService, IUserMgmtFlows userMgmtFlows,
            IUserActivationService activationService, IBranchService branchService, IHttpContextAccessor httpContextAccessor, IEncryptionService encryptionService )
        {
            _logger = logger;
            this._authenticationService = authenticationService;
            this._httpContextAccessor = httpContextAccessor;
            this._userPasswordsService = userPasswordsService;
            this._branchService = branchService;
            this._userService = userService;
            this._userMgmtFlows = userMgmtFlows;
            this._encryptionService = encryptionService;
            this._activationService = activationService;

        }
        [HttpGet("/")]
        public IActionResult Index ()
        {

            return View("Index");
        }
        [HttpPost("/signin")]
        public async Task<IActionResult> SignIn ( LoginViewModel model )
        {
            if (ModelState.IsValid)
            {
                var loginResult = await _authenticationService.LoginAsync(model.UserName, model.Password);
                if (loginResult.Status == "Success")
                {
                    var branchInfo = _branchService.GetUserBranchInfo(loginResult.UserId);
                    var claims = new List<Claim>();
                    if (branchInfo != null)
                    {
                        if (branchInfo.Status == "Success")
                        {
                            if (!string.IsNullOrEmpty(branchInfo.TellerID))
                                claims.Add(new Claim(ClaimTypes.GroupSid, branchInfo.TellerID, ClaimValueTypes.String, AcdsAuthenicationDefaults.ClaimsIssuer));

                            if (!string.IsNullOrEmpty(branchInfo.BranchCode))
                                claims.Add(new Claim(ClaimTypes.PrimarySid, branchInfo.BranchCode, ClaimValueTypes.String, AcdsAuthenicationDefaults.ClaimsIssuer));
                        }

                    }

                    if (!string.IsNullOrEmpty(loginResult.UserId))
                        claims.Add(new Claim(ClaimTypes.Sid, loginResult.UserId, ClaimValueTypes.String, AcdsAuthenicationDefaults.ClaimsIssuer));

                    if (!string.IsNullOrEmpty(loginResult.UserName))
                        claims.Add(new Claim(ClaimTypes.Name, loginResult.UserName, ClaimValueTypes.String, AcdsAuthenicationDefaults.ClaimsIssuer));

                    if (!string.IsNullOrEmpty(loginResult.FullName))
                        claims.Add(new Claim(ClaimTypes.GivenName, loginResult.FullName, ClaimValueTypes.String, AcdsAuthenicationDefaults.ClaimsIssuer));

                    if (!string.IsNullOrEmpty(loginResult.RoleId))
                        claims.Add(new Claim(ClaimTypes.Role, loginResult.RoleId, ClaimValueTypes.Email, AcdsAuthenicationDefaults.ClaimsIssuer));

                    if (!string.IsNullOrEmpty(loginResult.TellerId))
                        claims.Add(new Claim(ClaimTypes.GroupSid, loginResult.TellerId, ClaimValueTypes.String, AcdsAuthenicationDefaults.ClaimsIssuer));

                    //create principal for the current authentication scheme
                    var userIdentity = new ClaimsIdentity(claims, AcdsAuthenicationDefaults.AuthenticationScheme);
                    var userPrincipal = new ClaimsPrincipal(userIdentity);

                    //set value indicating whether session is persisted and the time at which the authentication was issued
                    var authenticationProperties = new AuthenticationProperties
                    {
                        AllowRefresh = true,
                        IsPersistent = model.RememberMe,
                        IssuedUtc = DateTimeOffset.UtcNow,
                        //ExpiresUtc = DateTimeOffset.UtcNow.AddMilliseconds(_securitySettings.SessionTimeout)

                    };

                    //sign in
                    await _httpContextAccessor.HttpContext.SignInAsync(AcdsAuthenicationDefaults.AuthenticationScheme, userPrincipal, authenticationProperties);
                    //await HttpContext.SignInAsync(AcdsAuthenicationDefaults.AuthenticationScheme, new ClaimsPrincipal(userIdentity));

                    var roleClaims = User.Claims
                          // .Where(c => c.Type == ClaimTypes.Role)
                          .Select(c => c.Value)
                          .ToList();

                    return RedirectToAction("Index", "Home", new { Area = loginResult.AreaName.Trim() });
                }
                else
                {
                    ModelState.AddModelError("error_message", loginResult.StatusMessage);
                }

            }
            //ModelState.AddModelError("error_message", "Provide Login Credentials.");
            return View("Index", model);
        }

        [HttpGet("/logout")]
        public async Task<IActionResult> Logout ()
        {
            await HttpContext.SignOutAsync(AcdsAuthenicationDefaults.AuthenticationScheme);
            //Response.Redirect("/Index", true);
            return Redirect("/");
        }
        [HttpGet("/check")]
        public IActionResult CheckSession ()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized();
            }
            return Ok();
        }
        public IActionResult Privacy ()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error ()
        {
            var model = new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                Message = "An unexpected error has occurred. Please try again later."
            };

            return View(model);

        }


        //activateprofile

        [Route("/activateprofile")]
        public async Task<IActionResult> ActivateProfile ( string requestCode )
        {
            byte[] decodedBytes = WebEncoders.Base64UrlDecode(requestCode);
            string regularBase64 = Convert.ToBase64String(decodedBytes);
            Console.WriteLine($"Converted back to regular Base64: {regularBase64}");

            string decryptedToken = _encryptionService.DecryptText(regularBase64);



            //validate token
            var isValid = await _activationService.ValidateToken(decryptedToken);
            if (isValid)
            {
                var actProf = await _activationService.GetUserActivationProfile(decryptedToken);


                return Redirect("setpassword?userid=" + actProf.UserId.Trim());

            }
            else
            {
                //redirect to invalid token screen
                return RedirectToAction("/profileactivationnotfound");
            }

        }

        //activateuserprofile

        [Route("/activateuserprofile")]
        public async Task<IActionResult> ActivateUserProfile ( [FromBody] ChangePasswordViewModel model )
        {


            if (string.IsNullOrEmpty(model.Password) || string.IsNullOrEmpty(model.ConfirmPassword))
            {
                return Json(new { success = false, message = "Password and Confirm Password are required!" });
            }
            if (!model.Password.Equals(model.ConfirmPassword))
            {
                return Json(new { success = false, message = "Password and Confirm Password do not match!" });
            }

            var user = await _userService.GetUserByIdAsync(model.UserId);
            if (user == null)
            {
                return Json(new { success = false, message = "User not found!" });
            }

            //var passwordHash = _encryptionService.CreatePasswordHash(model.Password, user.Salt, "SHA1");

            //set password
            var result = await _activationService.ActivateUserProfile(user.Id);


            if (result.Status == "Success")
            {
                //activate user
                user.Active = true;
                user.Updated = DateTime.UtcNow;
                user.LastModifiedBy = user.Id;
                user.EmailConfirmed = true;

                await _userService.UpdateUserAsync(user);

                var changePasswordResult = await _userPasswordsService.ChangePassword(user.UserName, model.Password);

                if (changePasswordResult.Status == "Success")
                {
                    return Json(new { success = true, message = "User Profile Activated successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = changePasswordResult.StatusMessage });
                }

            }
            else
            {
                return Json(new { success = false, message = result.StatusMessage });
            }
            //activate password



        }

        [Route("/setpassword")]
        public async Task<IActionResult> SetPassword ( string userid )
        {

            var user = await _userService.GetUserByIdAsync(userid.ToString().Trim());


            var model = new ChangePasswordViewModel
            {
                UserId = userid,
                UserName = user.UserName,

            };

            return View(model); ;
        }

        [Route("/profileactivationnotfound")]
        public IActionResult ActivationNotFound ()
        {
            var originalUrl = HttpContext.Items["OriginalUrl"]?.ToString() ?? "Unknown URL";

            var model = new NotFoundViewModel
            {
                RequestedUrl = originalUrl
            };

            return View(model); ;
        }


        //useractivationsuccess

        [Route("/useractivationsuccess")]
        public IActionResult UserActivationSuccess ()
        {
            var originalUrl = HttpContext.Items["OriginalUrl"]?.ToString() ?? "Unknown URL";

            var model = new NotFoundViewModel
            {
                RequestedUrl = originalUrl
            };

            return View(); ;
        }


        [Route("/notfound")]
        public IActionResult NotFound ()
        {
            var originalUrl = HttpContext.Items["OriginalUrl"]?.ToString() ?? "Unknown URL";

            var model = new NotFoundViewModel
            {
                RequestedUrl = originalUrl
            };

            return View(model); ;
        }
        //useractivationfailed
        [Route("/changepassword")]
        public async Task<IActionResult> ChangePassword ( string requestCode, string email )
        {


            byte[] decodedCodeBytes = WebEncoders.Base64UrlDecode(requestCode);
            string regularBase64 = Convert.ToBase64String(decodedCodeBytes);
            string decryptedToken = _encryptionService.DecryptText(regularBase64);

            byte[] decodedEmailBytes = WebEncoders.Base64UrlDecode(email);
            string emailBase64 = Convert.ToBase64String(decodedEmailBytes);
            string decryptedEmail = _encryptionService.DecryptText(emailBase64);

            //var decEmail = _encryptionService.DecryptText(decryptedEmail);
            var validUser = await _userService.GetUserByEmailAsync(decryptedEmail);

            if (validUser == null)
            {
                validUser = await _userService.GetUserByUsernameAsync(decryptedEmail);
            }

            if (validUser != null)
            {
                //1c464e112bea4cfcb309536a8c33ae3c

                //var decToken = _encryptionService.DecryptText(decryptedToken);
                var validRequest = _userPasswordsService.ValidateToken(validUser.Id, decryptedToken);

                if (validRequest.Status == "Success")
                {
                    var model = new ChangePasswordViewModel
                    {
                        UserName = validUser.UserName,
                        UserId = validUser.Id,
                        Token = requestCode

                    };

                    return View(model);
                }
                else
                {
                    return RedirectPermanent("/changepasswordrequeststatus?status=ERROR&message=" + validRequest.StatusMessage);
                }
            }
            else
            {
                return RedirectPermanent("/changepasswordrequeststatus?status=ERROR&message=INAVLID USER OR CREDENTIALS!");
            }

        }
        [Route("/changepasswordrequest")]
        public IActionResult ChangePasswordRequest ()
        {

            var model = new UserPasswordChangeRequest
            {

            };

            return View(model); ;
        }
        //ChangePasswordSuccess
        [Route("/changepasswordsuccess")]
        public IActionResult ChangePasswordSuccess ( string status, string message )
        {

            var model = new ChangePasswordRequestStatus()
            {
                Message = message,
                Status = status
            };

            return View(model); ;
        }
        //submitchangepasswordrequest
        [HttpPost("/submitchangepasswordrequest")]
        public async Task<IActionResult> SubmitChangePasswordRequest ( UserPasswordChangeRequest model )
        {

            if (ModelState.IsValid)
            {
                var user = await _userService.GetUserByEmailAsync(model.UserNameOrEmail);
                if (user == null)
                {
                    user = await _userService.GetUserByUsernameAsync(model.UserNameOrEmail);
                }
                if (user != null)
                {
                    var request = new Core.AccessManagement.Users.UserPasswordChangeRequest(user.Id);

                    var result = await _userPasswordsService.SubmitPasswordChangeRequest(request);

                    if (result != null)
                    {
                        if (result.Success)
                        {
                            //Send Email
                            _userMgmtFlows.SendUserPasswordRecoveryMessage(user, result.Url, 0);

                            return RedirectPermanent("/changepasswordrequeststatus?status=SUCCESS&message=" + result.StatusMessage);
                        }
                        else
                        {
                            return RedirectPermanent("/changepasswordrequeststatus?status=ERROR&message=" + result.StatusMessage);
                        }
                    }
                    else
                    {
                        return RedirectPermanent("/changepasswordrequeststatus?status=ERROR&message='An error occurred while process'");
                    }
                }
                else
                {
                    ModelState.AddModelError("validation-error", "Username/Email is not found!");
                }

            }
            else
            {
                ModelState.AddModelError("validation-error", "Username/Email is rquired!");
            }

            return View("ChangePasswordRequest", model); ;
        }
        [Route("/changepasswordrequeststatus")]
        public IActionResult ChangePasswordRequestStatus ( string status, string message )
        {

            var model = new ChangePasswordRequestStatus()
            {
                Message = message,
                Status = status
            };

            return View(model); ;
        }//submitChangePassword
        [HttpPost]
        [Route("/submitchangepassword")]
        public async Task<IActionResult> SubmitChangePassword ( ChangePasswordViewModel model )
        {

            var status = await _userPasswordsService.ChangePassword(model.UserName, model.Password);
            if (status.Status == "Success")
            {
                byte[] decodedCodeBytes = WebEncoders.Base64UrlDecode(model.Token);
                string regularBase64 = Convert.ToBase64String(decodedCodeBytes);
                string decryptedToken = _encryptionService.DecryptText(regularBase64);

                _userPasswordsService.InvalidateRequestLink(decryptedToken);
                return RedirectPermanent("/changepasswordsuccess?status=SUCCESS&message=" + status.StatusMessage);
            }
            else
            {
                ModelState.AddModelError("validation", status.StatusMessage);
                return View("ChangePassword", model);
            }


        }
    }
}
