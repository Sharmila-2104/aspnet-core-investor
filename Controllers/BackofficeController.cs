using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using MindReadersPrime.Help;
using MindReadersPrime.Models;
using MindReadersPrime.DataAccess;

namespace MindReadersPrime.Controllers
{
    public class BackofficeController : Controller
    {
        // GET: Backoffice
        Backoffice_DAO B_DAO = new Backoffice_DAO();
        MethodHelp MH = new MethodHelp();
        DataSet DS = new DataSet();

        //[Route("backoffice")]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                return RedirectToAction("Dashboard");
            }
            else
            {
                return View();
            }
        }
        //[Route("backoffice")]
        [HttpPost]
        public IActionResult Index(Login L)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    L.L_Id = 1;
                    DS = B_DAO.Login(L);
                    List<Login> Log = B_DAO.LogList(DS.Tables[0]);
                    if (Log != null)
                    {
                        var use = Log.Where(e => e.L_Log == L.L_Log && MH.Decrypt(e.L_Pas) == L.L_Pas);
                        if (use != null)
                        {
                            foreach (var item in use)
                            {
                                HttpContext.Session.SetString("MRSPCN", item.L_Log);
                                HttpContext.Session.SetInt32("MRSPC", item.L_No);
                                return RedirectToAction("Dashboard");
                            }
                            ModelState.AddModelError("", "Username or Password is wrong.");
                        }
                        else
                        {
                            ModelState.AddModelError("", "Username or Password is wrong.");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Username or Password is wrong.");
                    }
                }
                return View();
                }
                catch
                {
                    return View();
                }
            }

        [Route("backoffice/reset-password")]
        public ActionResult Password()
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Dashboard");
            }
        }
        [Route("backoffice/reset-password")]
        [HttpPost]
        public ActionResult Password(Login L)
        {
            try
            {
                if (HttpContext.Session.GetInt32("MRSPC") != null)
                {
                    String? Pa = L.L_Email;
                    String? PPa = L.L_Pas;
                    String? CPa = L.L_Name;
                    if (PPa == CPa)
                    {
                        L.L_No = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                        L.L_Id = 2;
                        L.L_Uc = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                        DS = B_DAO.Login(L);
                        if (DS.Tables[0].Rows.Count > 0)
                        {
                            if (MH.Decrypt(DS.Tables[0].Rows[0]["L_Pas"].ToString()) == Convert.ToString(Pa))
                            {
                                L.L_No = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                                L.L_Pas = MH.Encrypt(PPa);
                                L.L_Id = 3;
                                L.L_Uc = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                                DS = B_DAO.Login(L);
                                ModelState.Clear();
                                ModelState.AddModelError("", "Password Update Successfully.");
                            }
                            else
                            {
                                ModelState.AddModelError("", "Password Wrong");
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("", "Password Wrong");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Password and Confirm Password Not Same");
                    }
                    return View();
                }
                else
                {
                    return RedirectToAction("Dashboard");
                }
            }
            catch
            {
                return View();
            }
        }

        //[Route("backoffice/dashboard")]
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        public ActionResult SideMenu()
        {
            return PartialView("SideMenu");
        }

        [Route("backoffice/log-out")]
        public ActionResult LogOut()
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index");
            }
            else
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index");
            }
        }
    }
}