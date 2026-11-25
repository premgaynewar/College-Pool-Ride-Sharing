using CollegePool.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;

namespace CollegePool.Models
{
    public class StudenRiderModel
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public bool IsRider { get; set; }
        public DateTime RiderDate { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string StudenName { get; set; }
        public string MobileNo { get; set; }
        public string VechicalNo { get; set; }
        public string Password { get; set; }
        public int AvailableSeats { get; set; }
        public bool IsOnline { get; set; }
    }

    public class RideRequest
    {
        public int RequestId { get; set; }
        public int StudentId { get; set; }
        public int RiderId { get; set; }
        public DateTime RequestTime { get; set; }
        public string Status { get; set; } // "Pending", "Accepted", "Rejected", "Completed"
        public double PickupLat { get; set; }
        public double PickupLng { get; set; }
        public double DestLat { get; set; }
        public double DestLng { get; set; }
    }

    public class RiderPoolerResponse
    {
        public List<StudenRiderModel> Riders { get; set; }
        public List<StudenRiderModel> Poolers { get; set; }
        public StudenRiderModel CurrentUser { get; set; }
        public List<RideRequest> RideRequests { get; set; }
    }

    public class StudenRegistrationModel
    {

        public int StudentId { get; set; }
        public string StudenName { get; set; }
        public string MobileNo { get; set; }
        public string VechicalNo { get; set; }

        private CollagePoolEntities db = new CollagePoolEntities();

        public string AddStudent(StudenRiderModel model)
        {
            var studata = new tblStudenRegsitration()
            {
                StudenName = model.StudenName,
                MobileNo = model.MobileNo,
                VechicalNo = model.VechicalNo,
                Password = model.Password,
                CreatedDate = DateTime.Now.ToString(),
            };
            db.tblStudenRegsitrations.Add(studata);
            db.SaveChanges();
            return "Registered Successfully";
        }

        public StudenRegistrationModel GetLoginAccess(string userName, string password, bool isRider, double? latitude, double? longitude)
        {
            var login = db.tblStudenRegsitrations.FirstOrDefault(p => p.MobileNo == userName && p.Password == password);

            if (login != null)
            {
                // Update or create rider status
                var riderStatus = db.tblStudenRiders.FirstOrDefault(r => r.StudentId == login.StudentId && DbFunctions.TruncateTime(r.RiderDate) == DateTime.Today);

                if (riderStatus == null)
                {
                    riderStatus = new tblStudenRider()
                    {
                        StudentId = login.StudentId,
                        IsRider = isRider,
                        RiderDate = DateTime.Now,
                        Latitude = latitude,
                        Longitude = longitude
                    };
                    db.tblStudenRiders.Add(riderStatus);
                }
                else
                {
                    riderStatus.IsRider = isRider;
                    riderStatus.Latitude = latitude;
                    riderStatus.Longitude = longitude;
                }
                db.SaveChanges();

                return new StudenRegistrationModel
                {

                    StudentId = login.StudentId,
                    StudenName = login.StudenName,
                    MobileNo = login.MobileNo,
                    VechicalNo = login.VechicalNo
                };
            }
            return null;
        }

        public RiderPoolerResponse GetRiderAndPoolerData(string userName, string password)
        {
            var response = new RiderPoolerResponse
            {
                Riders = new List<StudenRiderModel>(),
                Poolers = new List<StudenRiderModel>(),
                RideRequests = new List<RideRequest>()
            };

            var today = DateTime.Today;

            // Get current user
            var currentUser = (from r in db.tblStudenRegsitrations
                               join s in db.tblStudenRiders on r.StudentId equals s.StudentId
                               where r.MobileNo == userName && r.Password == password
                                     && DbFunctions.TruncateTime(s.RiderDate) == today
                               select new StudenRiderModel
                               {
                                   StudentId = r.StudentId,
                                   StudenName = r.StudenName,
                                   MobileNo = r.MobileNo,
                                   VechicalNo = r.VechicalNo,
                                   IsRider = (bool)s.IsRider,
                                   Latitude = s.Latitude ?? 0,
                                   Longitude = s.Longitude ?? 0,
                                   RiderDate = s.RiderDate ?? DateTime.Now
                               }).FirstOrDefault();

            if (currentUser == null) return response;

            response.CurrentUser = currentUser;

            // Get all active riders (excluding current user)
            response.Riders = (from r in db.tblStudenRegsitrations
                               join s in db.tblStudenRiders on r.StudentId equals s.StudentId
                               where s.IsRider == true
                                     && DbFunctions.TruncateTime(s.RiderDate) == today
                                     && r.StudentId != currentUser.StudentId
                               select new StudenRiderModel
                               {
                                   StudentId = r.StudentId,
                                   StudenName = r.StudenName,
                                   MobileNo = r.MobileNo,
                                   VechicalNo = r.VechicalNo,
                                   IsRider = (bool)s.IsRider,
                                   Latitude = s.Latitude ?? 0,
                                   Longitude = s.Longitude ?? 0,
                                   RiderDate = s.RiderDate ?? DateTime.Now
                               }).ToList();

            // Get all poolers (excluding current user)
            response.Poolers = (from r in db.tblStudenRegsitrations
                                join s in db.tblStudenRiders on r.StudentId equals s.StudentId
                                where s.IsRider == false
                                      && DbFunctions.TruncateTime(s.RiderDate) == today
                                      && r.StudentId != currentUser.StudentId
                                select new StudenRiderModel
                                {
                                    StudentId = r.StudentId,
                                    StudenName = r.StudenName,
                                    MobileNo = r.MobileNo,
                                    VechicalNo = r.VechicalNo,
                                    IsRider = (bool)s.IsRider,
                                    Latitude = s.Latitude ?? 0,
                                    Longitude = s.Longitude ?? 0,
                                    RiderDate = s.RiderDate ?? DateTime.Now
                                }).ToList();

            // Get ride requests if user is a rider
            if (currentUser.IsRider)
            {
                response.RideRequests = (from rr in db.tblRideRequests
                                         where rr.RiderId == currentUser.StudentId
                                               && rr.Status == "Pending"
                                         select new RideRequest
                                         {
                                             RequestId = rr.RequestId,
                                             StudentId = (int)rr.StudentId,
                                             RiderId = (int)rr.RiderId,
                                             RequestTime = rr.RequestTime ?? DateTime.Now,
                                             Status = rr.Status,
                                             PickupLat = rr.PickupLat ?? 0,
                                             PickupLng = rr.PickupLng ?? 0,
                                             DestLat = rr.DestLat ?? 0,
                                             DestLng = rr.DestLng ?? 0
                                         }).ToList();
            }

            return response;
        }

        public string UpdateRiderStatus(int studentId, bool isOnline, int availableSeats = 0)
        {
            var rider = db.tblStudenRiders.FirstOrDefault(r => r.StudentId == studentId && DbFunctions.TruncateTime(r.RiderDate) == DateTime.Today);
            if (rider != null)
            {
                rider.IsOnline = isOnline;
                rider.AvailableSeats = availableSeats;
                db.SaveChanges();
                return "Status updated successfully";
            }
            return "Rider not found";
        }

        public string CreateRideRequest(int studentId, int riderId, double pickupLat, double pickupLng, double destLat, double destLng)
        {
            var request = new tblRideRequest()
            {
                StudentId = studentId,
                RiderId = riderId,
                RequestTime = DateTime.Now,
                Status = "Pending",
                PickupLat = pickupLat,
                PickupLng = pickupLng,
                DestLat = destLat,
                DestLng = destLng
            };
            db.tblRideRequests.Add(request);
            db.SaveChanges();
            return "Ride request sent successfully";
        }

        public string UpdateRideRequestStatus(int requestId, string status)
        {
            var request = db.tblRideRequests.Find(requestId);
            if (request != null)
            {
                request.Status = status;
                db.SaveChanges();
                return "Ride request updated";
            }
            return "Request not found";
        }


        public RiderPoolerResponse GetRiderAndPoolerRideRequestData(string userName, string password)
        {
            var response = new RiderPoolerResponse
            {
                Riders = new List<StudenRiderModel>(),
                Poolers = new List<StudenRiderModel>(),
                RideRequests = new List<RideRequest>(),
                CurrentUser = null,
                //Success = false,
                //Message = ""
            };

            try
            {
                var today = DateTime.Today;

                // Get current user with proper null checks
                var currentUser = db.tblStudenRegsitrations
                    .Where(r => r.MobileNo == userName && r.Password == password)
                    .Join(db.tblStudenRiders.Where(s => DbFunctions.TruncateTime(s.RiderDate) == today),
                        r => r.StudentId,
                        s => s.StudentId,
                        (r, s) => new StudenRiderModel
                        {
                            StudentId = r.StudentId,
                            StudenName = r.StudenName,
                            MobileNo = r.MobileNo,
                            VechicalNo = r.VechicalNo,
                            IsRider = s.IsRider ?? false,
                            Latitude = s.Latitude ?? 0,
                            Longitude = s.Longitude ?? 0,
                            RiderDate = s.RiderDate ?? DateTime.Now,
                            AvailableSeats = s.AvailableSeats ?? 1
                        })
                    .FirstOrDefault();

                //if (currentUser == null)
                //{
                //    response.Message = "User not found or inactive.";
                //    return response;
                //}

                response.CurrentUser = currentUser;
               // response.Success = true;

                // Get active riders (optimized query)
                response.Riders = db.tblStudenRegsitrations
                    .Join(db.tblStudenRiders
                        .Where(s => s.IsRider == true &&
                                   DbFunctions.TruncateTime(s.RiderDate) == today &&
                                   s.StudentId != currentUser.StudentId),
                        r => r.StudentId,
                        s => s.StudentId,
                        (r, s) => new StudenRiderModel
                        {
                            StudentId = r.StudentId,
                            StudenName = r.StudenName,
                            MobileNo = r.MobileNo,
                            VechicalNo = r.VechicalNo,
                            IsRider = s.IsRider ?? false,
                            Latitude = s.Latitude ?? 0,
                            Longitude = s.Longitude ?? 0,
                            RiderDate = s.RiderDate ?? DateTime.Now,
                            AvailableSeats = s.AvailableSeats ?? 1
                        })
                    .ToList();

                // Get poolers (optimized query)
                response.Poolers = db.tblStudenRegsitrations
                    .Join(db.tblStudenRiders
                        .Where(s => s.IsRider == false &&
                                  DbFunctions.TruncateTime(s.RiderDate) == today &&
                                  s.StudentId != currentUser.StudentId),
                        r => r.StudentId,
                        s => s.StudentId,
                        (r, s) => new StudenRiderModel
                        {
                            StudentId = r.StudentId,
                            StudenName = r.StudenName,
                            MobileNo = r.MobileNo,
                            VechicalNo = r.VechicalNo,
                            IsRider = s.IsRider ?? false,
                            Latitude = s.Latitude ?? 0,
                            Longitude = s.Longitude ?? 0,
                            RiderDate = s.RiderDate ?? DateTime.Now
                        })
                    .ToList();

                // Get ride requests for rider
                if (currentUser.IsRider)
                {
                    response.RideRequests = db.tblRideRequests
                        .Where(rr => rr.RiderId == currentUser.StudentId)
                        .Select(rr => new RideRequest
                        {
                            RequestId = rr.RequestId,
                            StudentId = rr.StudentId ?? 0,
                            RiderId = rr.RiderId ?? 0,
                            RequestTime = rr.RequestTime ?? DateTime.Now,
                            Status = rr.Status,
                            PickupLat = rr.PickupLat ?? 0,
                            PickupLng = rr.PickupLng ?? 0,
                            DestLat = rr.DestLat ?? 0,
                            DestLng = rr.DestLng ?? 0
                        })
                        .ToList();
                }

                return response;
            }
            catch (Exception ex)
            {
                // Log the error
                System.Diagnostics.Debug.WriteLine($"Error in GetRiderAndPoolerData: {ex}");

               // response.Message = "An error occurred while processing your request.";
                return response;
            }
        }
    }
}