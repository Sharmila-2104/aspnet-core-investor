using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MindReadersPrime.Data_Access;
using MindReadersPrime.DataAccess;
using MindReadersPrime.Models;
using System.Data;

namespace MindReadersPrime.Controllers
{
    public class InvestorController : Controller
    {
        Investor I = new Investor();
        Source S = new Source();
        Source_DAO S_DAO = new Source_DAO();
        Investor_DAO I_DAO = new Investor_DAO();
        DataSet DS = new DataSet();
        List<Investor> I_List = new List<Investor>();
        public IActionResult InvesAdd()
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                I.I_Id = 1;
                DS = I_DAO.InvestDB(I);
                ViewData["Mode"] = GetCat(DS.Tables[0]);
                ViewData["Manager"] = GetCat(DS.Tables[1]);
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public IActionResult InvesAdd(Investor I)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                I.I_Id = 2;
                DS = I_DAO.InvestDB(I);
                ModelState.Clear();

                I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                I.I_Id = 5;
                DS = I_DAO.InvestDB(I);
                ViewData["Mode"] = GetCat(DS.Tables[0]);
                ViewData["Manager"] = GetCat(DS.Tables[1]);

                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        public IActionResult InvesList(Investor I)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                I.I_Id = 11;
                DS = I_DAO.InvestDB(I);
                I_List = I_DAO.InvestList(DS.Tables[0]);
                return View(I_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        [HttpPost]
        public IActionResult InvesList(Investor I, String Mode)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {

                if (Mode == "Delete")
                {
                    I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                    I.I_Id = 14;
                    DS = I_DAO.InvestDB(I);
                }
                else if (Mode == "Active")
                {
                    I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                    I.I_Id = 12;
                    DS = I_DAO.InvestDB(I);
                }
                else if (Mode == "Disable")
                {
                    I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                    I.I_Id = 13;
                    DS = I_DAO.InvestDB(I);
                }

                I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                I.I_Id = 11;
                DS = I_DAO.InvestDB(I);
                I_List = I_DAO.InvestList(DS.Tables[0]);
                return View(I_List);
            }

            else
            {
                return RedirectToAction("Index", "Home");
            }

        }

        public IActionResult InvesEdit(Int32 No)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                I.I_Id = 21;
                I.I_No = No;
                DS = I_DAO.InvestDB(I);
                if (DS.Tables[0].Rows.Count > 0)
                {
                    ViewData["Mode"] = GetCat(DS.Tables[1]);
                    ViewData["Manager"] = GetCat(DS.Tables[2]);
                    var Inv = I_DAO.InvesEdit(DS.Tables[0]).Where(R => I.I_No == No).FirstOrDefault();
                    return View(Inv);

                }
                else
                {
                    return RedirectToAction("InvesList");
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }

        [HttpPost]
        public IActionResult InvesEdit(Int32 No, Investor I)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                I.I_Id = 22;
                DS = I_DAO.InvestDB(I);
                return RedirectToAction("InvesList");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }

        List<SelectListItem> GetCat(DataTable Dt)
        {
            List<SelectListItem> Mode = new List<SelectListItem>();
            Mode.Add(new SelectListItem { Text = "", Value = "0" });
            for (int i = 0; i < Dt.Rows.Count; i++)
            {
                Mode.Add(new SelectListItem { Text = Dt.Rows[i][1].ToString(), Value = Dt.Rows[i][0].ToString() });
            }
            return Mode;
        }

        public IActionResult LogEdit()
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                I.I_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public IActionResult LogEdit(Int32 No)
        {
            return View();
        }


    }
}
