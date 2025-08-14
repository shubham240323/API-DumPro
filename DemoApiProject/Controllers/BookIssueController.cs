
using DAL;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace DemoApiProject.Controllers
{
    public class BookIssueController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage GetBookIssueDetails(int bookIssueId)
        {
            try
            {
                var dal = new BookIssue();
                var data = dal.GetCompleteBookIssueDetails(bookIssueId);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error occurred.");
            }
        }

        [HttpGet]
        public HttpResponseMessage GetAllBookIssueIds()
        {
            try
            {
                var dal = new BookIssue();
                var data = dal.GetAllBookIssueIds();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error occurred.");
            }
        }

        [HttpGet]
        public HttpResponseMessage GetUsersList()
        {
            try
            {
                var dal = new BookIssue();
                var data = dal.GetUsersList();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error occurred.");
            }
        }

        [HttpGet]
        public HttpResponseMessage GetBooksList()
        {
            try
            {
                var dal = new BookIssue();
                var data = dal.GetBooksList();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error occurred.");
            }
        }

        [HttpPost]
        public HttpResponseMessage Save(BookIssueModel model)
        {
            try
            {
                var dal = new BookIssue();
                if (model.BookIssueID > 0 && model.DeletedDetailIds != null)
                {
                    foreach (var did in model.DeletedDetailIds.Distinct())
                        dal.DeleteBookIssueDetail(did);
                }
                var id = dal.SaveNewBookIssue(model);
                return Request.CreateResponse(HttpStatusCode.OK, new { BookIssueID = id });
            }
            catch (Exception)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error occurred.");
            }
        }


    }
}


