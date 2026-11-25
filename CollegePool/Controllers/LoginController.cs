using CollegePool.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace CollegePool.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult LoginIndex()
        {
            return View();
        }
        public ActionResult RegisterIndex()
        {
            return View();
        }
        public ActionResult ForgotPasswordIndex()
        {
            return View();
        }

        public ActionResult AddStudent(StudenRiderModel model)
        {
            try
            {
                return Json(new { Message = (new StudenRegistrationModel().AddStudent(model)) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetUserAccess(string UserName, string Password , bool IsRider, double? Latitude, double? Longitude)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
                {
                    return Json(new { success = false, message = "Username and password are required." }, JsonRequestBehavior.AllowGet);
                }

                var userModel = new StudenRegistrationModel();
                var isAuthenticated = userModel.GetLoginAccess(UserName, Password, IsRider, Latitude, Longitude);

                if (isAuthenticated != null)
                {
                    // Create authentication ticket
                    FormsAuthentication.SetAuthCookie(UserName, false);

                    // Store user information in session
                    Session["UserName"] = UserName;
                    Session["Password"] = Password;
                    Session["StudentId"] = isAuthenticated.StudentId;
                    Session["LoginTime"] = DateTime.Now;

                    return Json(new { success = isAuthenticated, message = isAuthenticated }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, message = "Invalid username or password." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                // Log exception
                return Json(new { success = false, message = "An unexpected error occurred: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Logout()
        {
            // Store the URL of the current page
            string returnUrl = Request.UrlReferrer?.AbsolutePath;

            // Clear the authentication cookie
            FormsAuthentication.SignOut();

            // Redirect the user to the previous page or a default page if returnUrl is null
            return Redirect(returnUrl ?? Url.Action("LoginIndex", "Login"));
            //  return RedirectToAction("LoginIndex", "Login"); // Assuming "Login" is the name of your login controller
        }
    }
}