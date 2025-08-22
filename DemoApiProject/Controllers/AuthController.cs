using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DAL;
using DAL.Models;
using DAL.Utils;
using WebApplication1;

namespace DemoApiProject.Controllers
{
    [RoutePrefix("api/Auth")]
    public class AuthController : ApiController
    {
        [HttpPost]
        [AllowAnonymous]
        [Route("Login")]
        public HttpResponseMessage Login(LoginRequest login)
        {
            if (login == null || string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.Password))
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { message = "Invalid input." });

            var dal = new LoginDAL();
            var result = dal.ValidateLogin(login.Email, login.Password);

            if (!result.IsValid)
                return Request.CreateResponse(HttpStatusCode.Unauthorized, new { message = "Invalid credentials." });

            try
            {
                int m;
                var token = JwtHelper.GenerateToken(result.UserId, result.Name);
                return Request.CreateResponse(HttpStatusCode.OK, new LoginResponse { UserId = result.UserId, Name = result.Name, Token = token, Expires = DateTime.UtcNow.AddMinutes(int.TryParse(System.Configuration.ConfigurationManager.AppSettings["JwtExpireMinutes"], out m) ? m : 60).ToString("o") });
            }
            catch (Exception ex)
            {
                // your existing logging
                ExceptionLog.ExceptionInsertion(ex);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = "Failed to generate token." });
            }
        }
    }
}
