using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using DAL;
using DAL.Models;
using Newtonsoft.Json;
using WebApplication1;
using DemoApiProject.Filters;

namespace DemoApiProject.Controllers
{
    [JwtAuthorize]
    [RoutePrefix("api/BookIssue")]
    public class BookIssueController : ApiController
    {
        
        [HttpGet, Route("GetAllBookIssueIds")]
        public HttpResponseMessage GetAllBookIssueIds()
        {
            HttpResponseMessage response;
            try
            {
                var dal = new DAL.BookIssue();
                var ids = dal.GetAllBookIssueIds() ?? new List<BookIssueModel>();
                response = Request.CreateResponse(HttpStatusCode.OK, ids);
            }
            catch (Exception ex)
            {
                ExceptionLog.ExceptionInsertion(ex);
                response = Request.CreateResponse(HttpStatusCode.InternalServerError, "Failed to fetch issue ids.");
            }
            return response;
        }

       
        [HttpGet, Route("GetUsersList")]
        public HttpResponseMessage GetUsersList()
        {
            HttpResponseMessage response;
            try
            {
                var dal = new DAL.BookIssue();
                var users = dal.GetUsersList() ?? new List<UserModel>();
                response = Request.CreateResponse(HttpStatusCode.OK, users);
            }
            catch (Exception ex)
            {
                ExceptionLog.ExceptionInsertion(ex);
                response = Request.CreateResponse(HttpStatusCode.InternalServerError, "Failed to fetch users.");
            }
            return response;
        }

        
        [HttpGet, Route("GetBooksList")]
        public HttpResponseMessage GetBooksList()
        {
            HttpResponseMessage response;
            try
            {
                var dal = new DAL.BookIssue();
                var books = dal.GetBooksList() ?? new List<BooksModel>();
                var slim = books.Select(b => new { b.BookID, b.BookName }).ToList();
                response = Request.CreateResponse(HttpStatusCode.OK, slim);
            }
            catch (Exception ex)
            {
                ExceptionLog.ExceptionInsertion(ex);
                response = Request.CreateResponse(HttpStatusCode.InternalServerError, "Failed to fetch books.");
            }
            return response;
        }

       
        [HttpGet, Route("GetBookIssueDetails")]
        public HttpResponseMessage GetBookIssueDetails([FromUri] int bookIssueId)
        {
            HttpResponseMessage response;
            try
            {
                var dal = new DAL.BookIssue();
                var model = dal.GetCompleteBookIssueDetails(bookIssueId);
                if (model == null)
                    response = Request.CreateResponse(HttpStatusCode.NotFound, "Issue not found.");
                else
                    response = Request.CreateResponse(HttpStatusCode.OK, model);
            }
            catch (Exception ex)
            {
                ExceptionLog.ExceptionInsertion(ex);
                response = Request.CreateResponse(HttpStatusCode.InternalServerError, "Failed to fetch issue details.");
            }
            return response;
        }



        [HttpPost]
        [Route("Save")]
        public HttpResponseMessage Save()
        {
            try
            {
               
                var req = HttpContext.Current.Request;

                
                var modelJson = req.Form["model"] ?? "{}";
                var model = JsonConvert.DeserializeObject<DAL.BookIssueModel>(modelJson) ?? new DAL.BookIssueModel();

                
                var dal = new DAL.BookIssue();
                var wasNew = model.BookIssueID <= 0;
                var newId = dal.SaveNewBookIssue(model);
                if (newId <= 0)
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Failed to save issue." });

                model.BookIssueID = newId;

                BookIssue b1 = new BookIssue();
                BookIssueModel b2 = new BookIssueModel();
                b2.DeletedDetailIds = model.DeletedDetailIds;
                b1.DeleteBookIssueDetail(b2);
                var folderPath = HttpContext.Current.Server.MapPath($"~/App_Data/BookIssueFiles/{newId}");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                var saved = new List<object>();
                for (int i = 0; i < req.Files.Count; i++)
                {
                    var file = req.Files[i];
                    if (file == null || file.ContentLength <= 0) continue;

                    var original = Path.GetFileName(file.FileName);
                    var unique = MakeUniqueName(original);             
                    var final = Path.Combine(folderPath, unique);

                    file.SaveAs(final);                                

                    var relPath = $"/App_Data/BookIssueFiles/{newId}/{unique}";
                    var uploadedBy = model.ModifiedBy ?? model.CreatedBy ?? 0;

                   
                    dal.SaveFile(newId, original, relPath, uploadedBy);

                    saved.Add(new { original, stored = unique, path = relPath });
                }

                var message = wasNew ? "Book issue created successfully!" : "Book issue saved successfully!";
                return Request.CreateResponse(HttpStatusCode.OK, new {success = true, message, BookIssueID = newId, files = saved });

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { success = false, message = "Error: " + ex.Message });
            }
        }


        private static string MakeUniqueName(string original)
        {
            var ext = Path.GetExtension(original);
            var core = Path.GetFileNameWithoutExtension(original);
            var safeCore = string.Join("_", (core ?? "file").Split(Path.GetInvalidFileNameChars()));
            return $"{safeCore}_{Guid.NewGuid():N}{ext}";
        }

    }
}
