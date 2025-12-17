using Microsoft.AspNetCore.Mvc;
using MindReadersprime.Models;
using MindReadersPrime.Data_Access;
using MindReadersPrime.DataAccess;
using MindReadersPrime.Help;
using MindReadersPrime.Models;
using System.Data;

namespace MindReadersPrime.Controllers
{
    public class ProjectController : Controller
    {
        Project_DAO P_DAO = new Project_DAO();
        Project P = new Project();
        DataSet DS = new DataSet();
        List<Project> P_List = new List<Project>();
        MethodHelp MH = new MethodHelp();
        String FilePath = "Project";
        String[] FileExt = { ".jpg", ".png", ".jpeg" };

        //GET: Project Add
        [Route("backoffice/Project/Add")]
        public IActionResult ProAdd()
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [Route("backoffice/Project/Add")]
        [HttpPost]
        public IActionResult ProAdd(Project  P)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                if (P.P_Im != null)
                {
                    string fext;
                    string FileExtension = Path.GetExtension(P.P_Im.FileName);
                    string FileName;
                    fext = FileExtension.ToLower();
                    if (Array.IndexOf(FileExt, FileExtension) >= 0)
                    {
                        Stream Strm =P.P_Im.OpenReadStream();
                        FileName = "project-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                        MH.ImgeUploadWebp(FileName, FilePath, FileExtension, Strm, 600);

                        P.P_Img = "pic/" + FilePath + "/" + FileName + ".webp";

                    }
                }
                else
                {
                    P.P_Img = "";
                }

                P.P_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                P.P_Id = 1;
                P_DAO.ProjectDB(P);
                ModelState.Clear();
                ViewBag.ErMess = "</strong>Success</Strong>Created Successfully";
                ViewBag.ErCode = 1;
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        //GET: Project List
        [Route("backoffice/Project")]
        public IActionResult ProList(Project P)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                P.P_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                P.P_Id = 11;
                DS = P_DAO.ProjectDB(P);
                P_List = P_DAO.ProList(DS.Tables[0]);
                return View(P_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [Route("backoffice/Project")]
        [HttpPost]
        public IActionResult ProList(Project P,String Mode)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                if (Mode == "Delete")
                {

                    P.P_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                    P.P_Id = 14;
                    DS = P_DAO.ProjectDB(P);
                    ViewBag.ErMess = "</strong>Danger</Strong>Deleted Successfully";
                    ViewBag.ErCode = 1;
                }
                else if (Mode == "Disable")
                {
                    P.P_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                    P.P_Id = 13;
                    DS = P_DAO.ProjectDB(P);
                    ViewBag.ErMess = "</strong>Warning</Strong>Disabled Successfully";
                    ViewBag.ErCode = 1;
                }
                else if (Mode == "Active")
                {
                    P.P_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                    P.P_Id = 12;
                    DS = P_DAO.ProjectDB(P);
                    ViewBag.ErMess = "</strong>Success</Strong>Activated Successfully";
                    ViewBag.ErCode = 1;
                }
                P.P_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                P.P_Id = 11;
                DS = P_DAO.ProjectDB(P);
                P_List = P_DAO.ProList(DS.Tables[0]);
                return View(P_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        //GET: Project Edit
        [Route("backoffice/Project/{No}/edit")]
        public IActionResult ProEdit(Int32 No)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                P.P_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                P.P_Id = 21;
                P.P_No = No;
                DS = P_DAO.ProjectDB(P);
                if (DS.Tables[0].Rows.Count > 0)
                {
                    var Pro = P_DAO.ProEdit(DS.Tables[0]).Where(R => P.P_No == No).FirstOrDefault();
                    return View(Pro);

                }
                else
                {
                    return RedirectToAction("ProList");
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [Route("backoffice/Project/{No}/edit")]
        [HttpPost]
        public IActionResult ProEdit(Int32 No ,Project P)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                if (P.P_Im != null)
                {
                    String fext;
                    String FileExtension = Path.GetExtension(P.P_Im.FileName);
                    String FileName;
                    fext = FileExtension.ToLower();
                    if (Array.IndexOf(FileExt, FileExtension) >= 0)
                    {
                        Stream Strm = P.P_Im.OpenReadStream();
                        FileName = "Project-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                        MH.ImgeUploadWebp(FileName, FilePath, FileExtension, Strm, 600);

                        P.P_Img = "pic/" + FilePath + "/" + FileName + ".webp";
                    }
                }
                P.P_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                P.P_Id = 22;
                DS = P_DAO.ProjectDB(P);
                ViewBag.ErMess = "</strong>Success</Strong>Updated Successfully";
                ViewBag.ErCode = 1;
                return RedirectToAction("ProList");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
           
        }
    }
}
