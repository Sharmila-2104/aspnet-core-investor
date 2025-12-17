using Microsoft.AspNetCore.Mvc;
using MindReadersPrime.Data_Access;
using MindReadersPrime.Models;
using System.Data;

namespace MindReadersPrime.Controllers
{
    public class SubSourceController : Controller
    {
        SubSource_DAO S_DAO = new SubSource_DAO();
        DataSet DS = new DataSet();
        List<SubSource> S_List = new List<SubSource>();
        SubSource S = new SubSource();



        //GET: SubSource Add
        [Route("backoffice/SubSource/Add")]
        public IActionResult SubAdd()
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

        [Route("backoffice/SubSource/Add")]
        [HttpPost]
        public IActionResult SubAdd(SubSource S)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                S.S_Id = 1;
                S_DAO.SubSourceDB(S);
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
        //GET: SubSource List
        [Route("backoffice/SubSource")]
        public IActionResult SubList(SubSource S)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                S.S_Id = 11;
                DS = S_DAO.SubSourceDB(S);
                S_List = S_DAO.SubList(DS.Tables[0]);
                return View(S_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [Route("backoffice/SubSource")]
        [HttpPost]
        public IActionResult SubList(SubSource S, String Mode)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                if (Mode == "Delete")
                {

                    S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                    S.S_Id = 14;
                    DS = S_DAO.SubSourceDB(S);
                    ViewBag.ErMess = "</strong>Danger</Strong>Deleted Successfully";
                    ViewBag.ErCode = 1;
                }
                else if (Mode == "Disable")
                {
                    S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                    S.S_Id = 13;
                    DS = S_DAO.SubSourceDB(S);
                    ViewBag.ErMess = "</strong>Warning</Strong>Disabled Successfully";
                    ViewBag.ErCode = 1;
                }
                else if (Mode == "Active")
                {
                    S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                    S.S_Id = 12;
                    DS = S_DAO.SubSourceDB(S);
                    ViewBag.ErMess = "</strong>Success</Strong>Activated Successfully";
                    ViewBag.ErCode = 1;
                }
                S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                S.S_Id = 11;
                DS = S_DAO.SubSourceDB(S);
                S_List = S_DAO.SubList(DS.Tables[0]);
                return View(S_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        //GET: SubSource edit
        [Route("backoffice/SubSource/{No}/edit")]
        public IActionResult SubEdit(Int32 No, SubSource S)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                S.S_Id = 21;
                S.S_No = No;
                DS = S_DAO.SubSourceDB(S);
                if (DS.Tables[0].Rows.Count > 0)
                {
                    var Sub = S_DAO.SubEdit(DS.Tables[0]).Where(R => S.S_No == No).FirstOrDefault();
                    return View(Sub);

                }
                else
                {
                    return RedirectToAction("SubList");
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [Route("backoffice/SubSource/{No}/edit")]
        [HttpPost]
        public IActionResult SubEdit(Int32 No)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                S.S_Id = 22;
                DS = S_DAO.SubSourceDB(S);
                ViewBag.ErMess = "</strong>Success</Strong>Updated Successfully";
                ViewBag.ErCode = 1;
                return RedirectToAction("SubList");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }
    }
}
