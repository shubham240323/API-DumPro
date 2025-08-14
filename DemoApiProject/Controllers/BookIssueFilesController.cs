using DAL.Dal;
using DAL.Models;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;

namespace DemoApiProject.Controllers
{
    public class BookIssueFilesController : ApiController
    {


        private readonly BookIssueSupportFilesDal _dal;

        public BookIssueFilesController()
        {
            // resolve Database via your DI or factory
            var db = DatabaseFactory.CreateDatabase();
            _dal = new BookIssueSupportFilesDal(db);
        }

        // GET api/BookIssueFiles/list?bookIssueId=123
        [HttpGet]
        [Route("list")]
        public HttpResponseMessage GetList(int bookIssueId)
        {
            try
            {
                var files = _dal.GetFiles(bookIssueId);
                return Request.CreateResponse(HttpStatusCode.OK, files);
            }
            catch (Exception ex)
            {
                //ExceptionLog.ExceptionInsertion(ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // POST api/BookIssueFiles/upload?bookIssueId=123&uploadedBy=6
        // multipart/form-data, field name "files" (can be multiple)
        [HttpPost]
        [Route("upload")]
        public HttpResponseMessage Upload([FromUri] int bookIssueId, [FromUri] int uploadedBy = 0)
        {
            if (!Request.Content.IsMimeMultipartContent())
                return Request.CreateErrorResponse(HttpStatusCode.UnsupportedMediaType, "Content must be multipart/form-data.");

            try
            {
                var httpContext = HttpContext.Current;
                var root = httpContext.Server.MapPath("~/App_Data/BookIssueFiles/" + bookIssueId);
                Directory.CreateDirectory(root);

                var provider = new MultipartFormDataStreamProvider(root);
                var task = Request.Content.ReadAsMultipartAsync(provider);
                task.Wait(); // sync since controller returns HttpResponseMessage

                var saved = new List<BookIssueSupportFileModel>();

                foreach (var file in provider.FileData)
                {
                    var originalName = GetOriginalFileName(file.Headers);
                    var uniqueName = MakeSafeUniqueFileName(originalName);
                    var finalPath = Path.Combine(root, uniqueName);

                    File.Move(file.LocalFileName, finalPath);

                    // Store relative path to serve/download later
                    var relativePath = $"/App_Data/BookIssueFiles/{bookIssueId}/{uniqueName}";

                    _dal.SaveFile(bookIssueId, originalName, relativePath, uploadedBy);

                    saved.Add(new BookIssueSupportFileModel
                    {
                        BookIssueID = bookIssueId,
                        FileName = originalName,
                        FilePath = relativePath
                    });
                }

                return Request.CreateResponse(HttpStatusCode.OK, saved);
            }
            catch (Exception ex)
            {
                //ExceptionLog.ExceptionInsertion(ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET api/BookIssueFiles/download/45
        [HttpGet]
        [Route("download/{fileId:int}")]
        public HttpResponseMessage Download(int fileId)
        {
            try
            {
                var meta = _dal.GetById(fileId);
                if (meta == null || string.IsNullOrEmpty(meta.FilePath) || !meta.IsActive)
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "File not found.");

                var fullPath = HttpContext.Current.Server.MapPath(meta.FilePath);
                if (!File.Exists(fullPath))
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "File missing on server.");

                var result = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StreamContent(new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                };
                result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = SanitizeAttachmentName(meta.FileName)
                };
                result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                return result;
            }
            catch (Exception ex)
            {
                //ExceptionLog.ExceptionInsertion(ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // DELETE api/BookIssueFiles/45?modifiedBy=6
        [HttpDelete]
        [Route("{fileId:int}")]
        public HttpResponseMessage Delete(int fileId, int modifiedBy = 0)
        {
            try
            {
                _dal.SoftDelete(fileId, modifiedBy);
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                //ExceptionLog.ExceptionInsertion(ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        private static string GetOriginalFileName(HttpContentHeaders headers)
        {
            var name = headers?.ContentDisposition?.FileName?.Trim('\"') ?? "file";
            // some browsers send full path
            return Path.GetFileName(name);
        }

        private static string MakeSafeUniqueFileName(string original)
        {
            var ext = Path.GetExtension(original);
            var core = Path.GetFileNameWithoutExtension(original);
            var safeCore = string.Join("_", core.Split(Path.GetInvalidFileNameChars()));
            return $"{safeCore}_{Guid.NewGuid():N}{ext}";
        }

        private static string SanitizeAttachmentName(string original)
        {
            var clean = string.Join("_", (original ?? "download").Split(Path.GetInvalidFileNameChars()));
            return string.IsNullOrWhiteSpace(clean) ? "download" : clean;
        }

    }
}

