using CollegePool.Models;
using System;
using System.Web.Mvc;

namespace CollegePool.Controllers
{
    public class RideController : Controller
    {
        public ActionResult RiderIndex()
        {
            if (Session["UserName"] == null)
            {
                return RedirectToAction("LoginIndex", "Login");
            }

            var model = new StudenRegistrationModel();
            var response = model.GetRiderAndPoolerData(
                Session["UserName"].ToString(),
                Session["Password"].ToString()
            );

            ViewBag.IsRider = response.CurrentUser?.IsRider ?? false;
            ViewBag.VehicleNumber = response.CurrentUser?.VechicalNo ?? "N/A";
            ViewBag.UserName = response.CurrentUser?.StudenName ?? "User";
            ViewBag.UserId = response.CurrentUser?.StudentId.ToString() ?? "0";

            return View();  
        }
        public ActionResult RideIndex()
        {
            if (Session["UserName"] == null)
            {
                return RedirectToAction("LoginIndex", "Login");
            }

            var model = new StudenRegistrationModel();
            var response = model.GetRiderAndPoolerData(
                Session["UserName"].ToString(),
                Session["Password"].ToString()
            );

            ViewBag.IsRider = response.CurrentUser?.IsRider ?? false;
            ViewBag.VehicleNumber = response.CurrentUser?.VechicalNo ?? "N/A";
            ViewBag.UserName = response.CurrentUser?.StudenName ?? "User";
            ViewBag.UserId = response.CurrentUser?.StudentId.ToString() ?? "0";

            return View();
        }

        [HttpGet]
        public JsonResult GetRiderAndPoolerData()
        {
            try
            {
                var model = new StudenRegistrationModel();
                var response = model.GetRiderAndPoolerData(
                    Session["UserName"].ToString(),
                    Session["Password"].ToString()
                );
                return Json(new { success = true, data = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetRiderAndPoolerRideRequestData()
        {
            try
            {
                var model = new StudenRegistrationModel();
                var response = model.GetRiderAndPoolerRideRequestData(
                    Session["UserName"].ToString(),
                    Session["Password"].ToString()
                );
                return Json(new { success = true, data = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult UpdateRiderStatus(bool isOnline, int availableSeats = 0)
        {
            try
            {
                var userId = int.Parse(Session["StudentId"].ToString());
                var model = new StudenRegistrationModel();
                var result = model.UpdateRiderStatus(userId, isOnline, availableSeats);
                return Json(new { success = true, message = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult RequestRide(int riderId, double pickupLat, double pickupLng, double destLat, double destLng)
        {
            try
            {
                var studentId = int.Parse(Session["StudentId"].ToString());
                var model = new StudenRegistrationModel();
                var result = model.CreateRideRequest(studentId, riderId, pickupLat, pickupLng, destLat, destLng);
                return Json(new { success = true, message = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult RespondToRideRequest(int requestId, bool isAccepted)
        {
            try
            {
                var model = new StudenRegistrationModel();
                var status = isAccepted ? "Accepted" : "Rejected";
                var result = model.UpdateRideRequestStatus(requestId, status);
                return Json(new { success = true, message = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}