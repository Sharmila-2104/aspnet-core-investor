using Microsoft.AspNetCore.Mvc;
using MindReadersPrime.DataAccess;
using MindReadersPrime.Models;
using System;
using System.Data;

namespace MindReadersPrime.Controllers
{
    public class ManagerController : Controller
    {
        Manager_DAO M_DAO = new Manager_DAO();
        Manager M = new Manager();
        DataSet DS = new DataSet();
        List<Manager> M_List = new List<Manager>();


        // GET: Manager Add
        [Route("backoffice/Manager/Add")]
        public IActionResult ManageAdd()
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
        [Route("backoffice/Manager/Add")]
        [HttpPost]
        public IActionResult ManageAdd(Manager M)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                M.M_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                M.M_Id = 1;
                M_DAO.ManageDB(M);
                ModelState.Clear();
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        // GET: Manager List
        [Route("backoffice/Manager")]
        public IActionResult ManageList(Manager M)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                M.M_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                M.M_Id = 11;
                DS = M_DAO.ManageDB(M);
                M_List = M_DAO.ManageList(DS.Tables[0]);
                return View(M_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [Route("backoffice/Manager")]
        [HttpPost]
        public IActionResult ManageList(Manager M, String Mode)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                if (Mode == "Delete")
                {

                    M.M_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                    M.M_Id = 14;
                    DS = M_DAO.ManageDB(M);
                }
                else if (Mode == "Disable")
                {
                    M.M_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                    M.M_Id = 13;
                    DS = M_DAO.ManageDB(M);
                }
                else if (Mode == "Active")
                {
                    M.M_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                    M.M_Id = 12;
                    DS = M_DAO.ManageDB(M);
                }
                M.M_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                M.M_Id = 11;
                DS = M_DAO.ManageDB(M);
                M_List = M_DAO.ManageList(DS.Tables[0]);
                return View(M_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        // GET: Manager Edit
        [Route("backoffice/Manager/{No}/edit")]
        public IActionResult ManageEdit(Int32 No)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                M.M_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                M.M_Id = 21;
                M.M_No = No;
                DS = M_DAO.ManageDB(M);
                if (DS.Tables[0].Rows.Count > 0)
                {
                    var Mana = M_DAO.ManageEdit(DS.Tables[0]).Where(R => M.M_No == No).FirstOrDefault();
                    return View(Mana);

                }
                else
                {
                    return RedirectToAction("ManageList");
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [Route("backoffice/Manager/{No}/edit")]
        [HttpPost]
        public IActionResult ManageEdit(Int32 No, Manager M)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                M.M_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                M.M_Id = 22;
                DS = M_DAO.ManageDB(M);
                return RedirectToAction("ManageList");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
