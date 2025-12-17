using Microsoft.AspNetCore.Mvc;
using MindReadersPrime.Data_Access;
using MindReadersPrime.Models;
using System.Data;

namespace MindReadersPrime.Controllers
{
    public class MasterController : Controller
    {
        Source_DAO S_DAO = new Source_DAO();
        DataSet DS = new DataSet();
        List<Source> S_List = new List<Source>();
        Source S = new Source();

        Tenure_DAO T_DAO = new Tenure_DAO();
        List<Tenure> T_List = new List<Tenure>();
        Tenure T = new Tenure();


        // GET: Source Add
        [Route("backoffice/Master Source/Add")]
        public IActionResult SouAdd()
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
        [Route("backoffice/Master Source/Add")]
        [HttpPost]
        public IActionResult SouAdd(Source S)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("MRSPC"));
                S.S_Id = 1;
                S_DAO.SourceDB(S);
                return View();

            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        //GET: Source List
        [Route("backoffice/Master Source")]
        public IActionResult SouList(Source S)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                S.S_Id = 11;
                DS = S_DAO.SourceDB(S);
                S_List = S_DAO.SouList(DS.Tables[0]);
                return View(S_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }
        [Route("backoffice/Master Source")]
        [HttpPost]
        public IActionResult SouList(Source S, String Mode)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                if (Mode == "Delete")
                {

                    S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                    S.S_Id = 14;
                    DS = S_DAO.SourceDB(S);
                }
                else if (Mode == "Disable")
                {
                    S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                    S.S_Id = 13;
                    DS = S_DAO.SourceDB(S);
                }
                else if (Mode == "Active")
                {
                    S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                    S.S_Id = 12;
                    DS = S_DAO.SourceDB(S);
                }
                S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                S.S_Id = 11;
                DS = S_DAO.SourceDB(S);
                S_List = S_DAO.SouList(DS.Tables[0]);
                return View(S_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        //GET: Source Edit
        [Route("backoffice/Master Source/{No}/edit")]
        public IActionResult SouEdit(Int32 No)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                S.S_Id = 21;
                S.S_No = No;
                DS = S_DAO.SourceDB(S);
                if (DS.Tables[0].Rows.Count > 0)
                {
                    var Src = S_DAO.SouEdit(DS.Tables[0]).Where(R => S.S_No == No).FirstOrDefault();
                    return View(Src);

                }
                else
                {
                    return RedirectToAction("SouList");
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }
        [Route("backoffice/Master Source/{No}/edit")]
        [HttpPost]
        public IActionResult SouEdit(Int32 No, Source S)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                S.S_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                S.S_Id = 22;
                DS = S_DAO.SourceDB(S);
                return RedirectToAction("SouList");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }


        //GET: Tenure Add
        [Route("backoffice/Master Tenure/Add")]
        public IActionResult TenAdd()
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
        [Route("backoffice/Master Tenure/Add")]
        [HttpPost]
        public IActionResult TenAdd(Tenure T)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                T.T_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                T.T_Id = 1;
                T_DAO.TenureDB(T);
                return View();

            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        //GET: Tenure List
        [Route("backoffice/Master Tenure")]
        public IActionResult TenList(Tenure T)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                T.T_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                T.T_Id = 11;
                DS = T_DAO.TenureDB(T);
                T_List = T_DAO.TenList(DS.Tables[0]);
                return View(T_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [Route("backoffice/Master Tenure")]
        [HttpPost]
        public IActionResult TenList(Tenure T, String Mode)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                if (Mode == "Delete")
                {

                    T.T_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                    T.T_Id = 14;
                    DS = T_DAO.TenureDB(T);
                }
                else if (Mode == "Disable")
                {
                    T.T_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                    T.T_Id = 13;
                    DS = T_DAO.TenureDB(T);
                }
                else if (Mode == "Active")
                {
                    T.T_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                    T.T_Id = 12;
                    DS = T_DAO.TenureDB(T);
                }
                T.T_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                T.T_Id = 11;
                DS = T_DAO.TenureDB(T);
                T_List = T_DAO.TenList(DS.Tables[0]);
                return View(T_List);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        //GET: Tenure Edit
        [Route("backoffice/Master Tenure/{No}/edit")]
        public IActionResult TenEdit(Int32 No)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                T.T_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                T.T_Id = 21;
                T.T_No = No;
                DS = T_DAO.TenureDB(T);
                if (DS.Tables[0].Rows.Count > 0)
                {
                    var Ten = T_DAO.TenEdit(DS.Tables[0]).Where(R => T.T_No == No).FirstOrDefault();
                    return View(Ten);

                }
                else
                {
                    return RedirectToAction("TenList");
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }
        [Route("backoffice/Master Tenure/{No}/edit")]
        [HttpPost]
        public IActionResult TenEdit(Int32 No, Tenure T)
        {
            if (HttpContext.Session.GetInt32("MRSPC") != null)
            {
                T.T_CC = Convert.ToInt32(HttpContext.Session.GetInt32("THAC"));
                T.T_Id = 22;
                DS = T_DAO.TenureDB(T);
                return RedirectToAction("TenList");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }
    }
}
