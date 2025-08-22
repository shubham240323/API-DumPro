using DAL;
using DAL.Dal;
using DAL.Models;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using WebApplication1;

namespace DemoApiProject.Controllers
{
    [RoutePrefix("api/BookIssueFiles")]
    public class BookIssueFilesController : ApiController
    {
        private readonly BookIssueSupportFilesDal bookissueObj;
        

        public BookIssueFilesController()
        {
            var db = DatabaseFactory.CreateDatabase();
            bookissueObj = new BookIssueSupportFilesDal(db);
        }



        [HttpGet, Route("list")]
        public HttpResponseMessage List([FromUri] int bookIssueId)
        {
            HttpResponseMessage response;
            try
            {
                var files = bookissueObj.GetFiles(bookIssueId) ?? new List<BookIssueSupportFileModel>();
                response = Request.CreateResponse(HttpStatusCode.OK, files);
            }
            catch (Exception ex)
            {

                response = Request.CreateResponse(HttpStatusCode.InternalServerError,
                    new { success = false, message = "Error fetching files: " + ex.Message });
            }
            return response;
        }
       
        [HttpGet, Route("download/{fileId:int}")]
        public HttpResponseMessage Download(int fileId)
        {
            HttpResponseMessage response;
            try
            {
                var fileDetails = bookissueObj.GetById(fileId);
                if (fileDetails == null || string.IsNullOrWhiteSpace(fileDetails.FilePath))
                    return Request.CreateResponse(HttpStatusCode.NotFound, "File not found.");

                var full = HttpContext.Current.Server.MapPath(fileDetails.FilePath);
                if (!File.Exists(full))
                    return Request.CreateResponse(HttpStatusCode.NotFound, "File not found.");

                var stream = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.Read);
                var result = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StreamContent(stream)
                };

                result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = SafeDownloadName(fileDetails.FileName)
                };
                result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                return result;
            }
            catch (Exception ex)
            {
                
                response = Request.CreateResponse(HttpStatusCode.InternalServerError,
                    new { success = false, message = "Error downloading file: " + ex.Message });
            }
            return response;
        }

      
        [HttpDelete, Route("{fileId:int}")]
        public HttpResponseMessage Delete(int fileId, int modifiedBy = 0)
        {
            HttpResponseMessage response;
            try
            {
                bookissueObj.SoftDelete(fileId, modifiedBy);
                response = Request.CreateResponse(HttpStatusCode.OK,
                    new { success = true, message = "File deleted successfully!" });
            }
            catch (Exception ex)
            {
                
                response = Request.CreateResponse(HttpStatusCode.InternalServerError,
                    new { success = false, message = "Error deleting file: " + ex.Message });
            }
            return response;
        }

        private static string SafeDownloadName(string original)
        {
            var clean = string.Join("_", (original ?? "download").Split(Path.GetInvalidFileNameChars()));
            return string.IsNullOrWhiteSpace(clean) ? "download" : clean;
        }
    }
}
