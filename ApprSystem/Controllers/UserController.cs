using ApprSystem_Utility;
using BL_ApprSystem;
using DL_ApprSystem.Abstract;
using DL_ApprSystem.DB_Utility;
using DL_ApprSystem.Model;
using DL_ApprSystem.Model.ViewModel;
using DL_ApprSystem.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SqlServer.Server;
using Newtonsoft.Json;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace ApprSystem.Controllers
{
    public class UserController : Controller
    {
        IUserManagementRepository _repo = new UserManagementRepository();
        UserManagementBusiness _business = new UserManagementBusiness();
        EmailService _emailService = new EmailService();

        string apiBaseUrl = "https://localhost:7256/";

        #region User registration Page

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult SaveUser()
        {
            var roles = _repo.GetAllRoles();
            ViewBag.RoleList = new SelectList(roles, "RoleID", "RoleName");

            return View(new UserDetail());
        }

        [HttpPost]
        public IActionResult SaveUser(UserDetail userDetail)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    userDetail.CreatedDate = DateTime.Now;
                    userDetail.CreatedBy = HttpContext.Session.GetString("UserId");
                    userDetail.IsActive = true;
                    string msg = _business.SaveUserDetailsBL(userDetail);

                    // Send email
                    String Boddy = "Thanks for registering in Appraisal Management System  @" + userDetail.Name;
                    _emailService.SendEmail(userDetail.Email, "WELCOME To ARRIASAL!!!!", Boddy);
                    if (msg == "success")
                    {
                        ViewBag.mesaage = "User registered Successfully and email sent.";
                    }
                    else
                    {
                        ViewBag.mesaage = "Error while creating user, Please try after some time!!";
                    }
                    return RedirectToAction("Login");
                }

                var roles = _repo.GetAllRoles();
                ViewBag.RoleList = new SelectList(roles, "RoleID", "RoleName");
            }
            catch (Exception ex)
            {
                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                ViewBag.Error = "Error: Something went wrong!";
            }
            return View(userDetail);
        }

        #endregion

        #region Login Page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(UserDetail userDetail)
        {
            try
            {
                if (!string.IsNullOrEmpty(userDetail.UserID) && !string.IsNullOrEmpty(userDetail.Password))
                {
                    UserDetail user = _repo.LoginUserDetailCheck(userDetail.UserID, userDetail.Password);

                    if (user != null && user.IsActive == true)
                    {
                        HttpContext.Session.SetString("UserId", user.UserID.ToString());
                        HttpContext.Session.SetString("UserName", user.Name);
                        HttpContext.Session.SetString("UserRole", user.RoleDetail.RoleName);
                        //ViewBag.mesaage = "User Login successfully!!";
                        TempData["UserName"] = user.Name;
                        return RedirectToAction("Index");
                    }
                    else { ViewBag.mesaage = "User details is not available to login or user is InActive!!"; }
                }
                ModelState.AddModelError("Error", "Invalid User credientials.");
            }
            catch (Exception ex)
            {
                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                ViewBag.Error = "Error: Something went wrong!";
            }
            return View();
        }

        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "User");
        }

        #endregion

        #region Change password page
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel changePasswordViewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    UserDetail user = _repo.LoginUserDetailCheck(changePasswordViewModel.UserID, changePasswordViewModel.OldPassword);
                    if (user != null)
                    {
                        changePasswordViewModel.ModifiedDate = DateTime.Now;
                        changePasswordViewModel.ModifiedBy = HttpContext.Session.GetString("UserId");
                        _business.UpdatePasswordForUserBL(changePasswordViewModel);
                        ViewBag.mesaage = "Password changed successfully!";
                        return RedirectToAction("Login");
                    }
                    ModelState.AddModelError("Error", "Old password is incorrect.");
                }
            }
            catch (Exception ex)
            {
                ErrorLogUtility errorLogUtility = ErrorLogUtility.GetInstance();
                errorLogUtility.LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                ViewBag.Error = "Error: Something went wrong!";
            }
            return View(changePasswordViewModel);
        }
        #endregion


        #region API Call
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            string endpoint = string.Empty;
            List<UserDetail> userinfo = null;

            using (HttpClient client = new HttpClient())
            {
                endpoint = apiBaseUrl + "api/User/GetUsers";
                var response = await client.GetAsync(endpoint, HttpCompletionOption.ResponseHeadersRead);
                if (response.IsSuccessStatusCode)
                {
                    var data = response.Content.ReadAsStringAsync().Result;
                    userinfo = JsonConvert.DeserializeObject<List<UserDetail>>(data);
                }
            }
            return View(userinfo);
        }

        [HttpPost]
        public async Task<IActionResult> validateUserbyAPIServer(UserDetail userdetails)
        {
            string endpoint = string.Empty;

            if (string.IsNullOrEmpty(userdetails.UserID) || string.IsNullOrEmpty(userdetails.Password))
            {
                TempData["message"] = "User credentials are required.";
                return RedirectToAction("Login");
            }
            try
            {
                endpoint = apiBaseUrl + "api/User/ValidateUserDetails";

                var user = userdetails;
                var json = JsonConvert.SerializeObject(user);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpClient client = new HttpClient())
                {
                    var response = await client.PostAsync(endpoint, stringContent);

                    if (!response.IsSuccessStatusCode)
                    {
                        TempData["message"] = "Unable to contact authentication server.";
                        return RedirectToAction("Login");
                    }

                    var responseBody = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<LoginApiResponse>(responseBody);

                    if (result == null || new[] { "02", "03" }.Contains(result.responseCode))
                    {
                        TempData["message"] = "Login failed. Please check your credentials.";
                        return RedirectToAction("Login");
                    }

                    // Successful login
                    string roleText = ((UserRoles)result.userRole).ToString();
                    HttpContext.Session.SetString("UserId", userdetails.UserID);
                    HttpContext.Session.SetString("UserName", result.userName);
                    HttpContext.Session.SetString("UserRole", roleText);

                    TempData["message"] = "User login successful!";
                    TempData["UserName"] = result.userName;
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ErrorLogUtility.GetInstance().LogErrorMessage(ex);
                ErrorLogger.LogToDatabase(ex);
                TempData["message"] = "An unexpected error occurred. Please try again.";
                return RedirectToAction("Login");
            }
        }
        #endregion
    }
}

