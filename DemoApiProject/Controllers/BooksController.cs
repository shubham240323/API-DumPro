using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DAL;
using WebApplication1;
using DAL.Models;
using DemoApiProject.Filters;

namespace DemoApiProject.Controllers
{
    //[JwtAuthorize]
    public class BooksController : ApiController
    {
        BooksController()
        {
            Departments d1 = new Departments();
            Publications p1 = new Publications();
            List<DepartmentModel> departments = d1.GetList();
            List<PublicationModel> publications = p1.GetList();
        }
        [JwtAuthorize]
        [HttpPost]
        public HttpResponseMessage GetCompleteBookIssueDetails(int bookIssueId)
        {
            try
            {
                BookIssue dal = new BookIssue();
                var model = dal.GetCompleteBookIssueDetails(bookIssueId);

                if (model == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new
                    {
                        success = false,
                        message = "Book issue details not found."
                    });
                }

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    success = true,
                    data = model
                });
            }
            catch (Exception ex)
            {
                ExceptionLog.ExceptionInsertion(ex);

                return Request.CreateResponse(HttpStatusCode.InternalServerError, new
                {
                    success = false,
                    message = "An error occurred while processing your request."
                });
            }
        }
        [JwtAuthorize]
        [HttpPost]
        public HttpResponseMessage Bookgetlist(BooksModel model)
        {
            Books bookObj = new Books();
            HttpResponseMessage result = null;
            try
            {
                BooksModel m1 = new BooksModel();
                List<BooksModel> books = bookObj.GetBooksList(model);
                m1.BooksList = books;
                m1.TotalRecords = model.TotalRecords;
                //Console.Write(model.TotalPages);
                result = Request.CreateResponse(HttpStatusCode.OK, m1);

            }
            catch (Exception ex)
            {
                ExceptionLog.ExceptionInsertion(ex);
                result = Request.CreateResponse(HttpStatusCode.BadRequest);

            }
            return result;

        }
        [JwtAuthorize]
        [HttpGet]
        public HttpResponseMessage DepartmentGetList()
        {
            Departments d1 = new Departments();
            List<DepartmentModel> departments = d1.GetList();

            HttpResponseMessage result = null;
            return result = Request.CreateResponse(HttpStatusCode.OK, departments);

        }
        [JwtAuthorize]
        [HttpGet]
        public HttpResponseMessage PublicationsGetList()
        {
            Publications p1 = new Publications();
            List<PublicationModel> publications = p1.GetList();

            HttpResponseMessage result = null;
            return result = Request.CreateResponse(HttpStatusCode.OK, publications);
        }
        [JwtAuthorize]
        [HttpGet]
        public HttpResponseMessage GetBookById(int id)
        {
            try
            {
                Books bookObj = new Books();

                BooksModel book = bookObj.GetBookById(id);

                return Request.CreateResponse(HttpStatusCode.OK, book);
            }
            catch (Exception ex)
            {
                return null;
               
            }
        }
        [JwtAuthorize]
        [HttpGet]
        public HttpResponseMessage DeleteBook(int id)
        {
            
                Books bookObj = new Books();
                bool result = bookObj.DeleteBook(id);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            
        }
        [JwtAuthorize]
        [HttpPost]
        public HttpResponseMessage SaveBook(BooksModel model)
        {
            try
            {

                Books book = new Books
                {
                    BookID = model.BookID,
                    BookName = model.BookName,
                    PublicationId = model.PublicationId,
                    DepartmentId = model.DepartmentId,
                    IsActive = model.IsActive,
                    CreatedById = 6,
                    ModifiedById = 6
                };

                bool result = book.SaveBook(model.BookID);

                if (result)
                {
                    string message = model.BookID > 0 ? "Book updated successfully." : "Book added successfully.";
                    return Request.CreateResponse(HttpStatusCode.OK, message);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Failed to save book.");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.ExceptionInsertion(ex);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred.");
            }
        }

    }
}
