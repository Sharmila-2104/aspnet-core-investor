using MindReadersPrime.Help;
using System.Data.Common;
using System.Data;
using MindReadersPrime.Models;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace MindReadersPrime.DataAccess
{
    public class Investor_DAO
    {

        MethodHelp MH = new MethodHelp();
        DataSet DS = new DataSet();

        public DataSet InvestDB(Investor I)
        {
            Database Db = new SqlDatabase(MH.Connection());
            DbCommand DbC = Db.GetStoredProcCommand("SpInvestor");
            Db.AddInParameter(DbC, "@I_No", DbType.Int32, I.I_No);
            Db.AddInParameter(DbC, "@I_Na", DbType.String, I.I_Na);
            Db.AddInParameter(DbC, "@I_Ema", DbType.String, I.I_Ema);
            Db.AddInParameter(DbC, "@I_Mob", DbType.String, I.I_Mob);
            Db.AddInParameter(DbC, "@I_Co", DbType.String, I.I_Co);
            Db.AddInParameter(DbC, "@I_Adh", DbType.Int32, I.I_Adh);
            Db.AddInParameter(DbC, "@I_Pan", DbType.String, I.I_Pan);
            Db.AddInParameter(DbC, "@I_Occ", DbType.String, I.I_Occ);
            Db.AddInParameter(DbC, "@I_CNa", DbType.String, I.I_CNa);
            Db.AddInParameter(DbC, "@I_Sal", DbType.String, I.I_Sal);
            Db.AddInParameter(DbC, "@I_Enr", DbType.String, I.I_Enr);
            Db.AddInParameter(DbC, "@I_S_No", DbType.Int32, I.I_S_No);
            Db.AddInParameter(DbC, "@I_M_No", DbType.Int32, I.I_M_No);
            Db.AddInParameter(DbC, "@L_User", DbType.String, I.I_User);
            Db.AddInParameter(DbC, "@L_Pass", DbType.String, I.I_Pass);
            Db.AddInParameter(DbC, "@I_RT", DbType.Int32, I.I_RT);
            Db.AddInParameter(DbC, "@I_CC", DbType.Int32, I.I_CC);
            Db.AddInParameter(DbC, "@I_Id", DbType.Int32, I.I_Id);
            DS = Db.ExecuteDataSet(DbC);
            return DS;
        }

        public List<Investor> InvestList(DataTable Dt)
        {
            List<Investor> I_List = new List<Investor>();
            foreach (DataRow dr in Dt.Rows)
            {
                I_List.Add(new Investor()
                {
                    I_No = Convert.ToInt32(dr["I_No"]),
                    I_Na = Convert.ToString(dr["I_Na"]),
                    I_Co = Convert.ToString(dr["I_Co"]),
                    I_Mob = Convert.ToString(dr["I_Mob"]),
                    I_Ema = Convert.ToString(dr["I_Ema"]),
                    I_Adh = Convert.ToInt32(dr["I_Adh"]),
                    I_AT = Convert.ToInt32(dr["I_AT"]),
                });
            }
            return I_List;
        }


        public List<Investor> InvesEdit(DataTable Dt)
        {
            List<Investor> I_List = new List<Investor>();
            foreach (DataRow dr in Dt.Rows)
            {
                I_List.Add(new Investor()
                {
                    I_No = Convert.ToInt32(dr["I_No"]),
                    I_Na = Convert.ToString(dr["I_Na"]),
                    I_Ema = Convert.ToString(dr["I_Ema"]),
                    I_Mob = Convert.ToString(dr["I_Mob"]),
                    I_Co = Convert.ToString(dr["I_Co"]),
                    I_Adh = Convert.ToInt32(dr["I_Adh"]),
                    I_Pan = Convert.ToString(dr["I_Adh"]),
                    I_Occ = Convert.ToString(dr["I_Occ"]),
                    I_CNa = Convert.ToString(dr["I_CNa"]),
                    I_Sal = Convert.ToString(dr["I_Sal"]),
                    I_Enr = Convert.ToString(dr["I_Enr"]),
                    I_S_No = Convert.ToInt32(dr["I_S_No"]),
                    I_M_No = Convert.ToInt32(dr["I_M_No"]),
                    I_AT = Convert.ToInt32(dr["I_AT"]),
                });
            }
            return I_List;
        }

        public List<Investor> LogEdit(DataTable Dt)
        {
            List<Investor> L_List = new List<Investor>();
            foreach (DataRow dr in Dt.Rows)
            {
                L_List.Add(new Investor()
                {
                    I_No = Convert.ToInt32(dr["I_No"]),
                    I_User = Convert.ToString(dr["L_User"]),
                });
            }
            return L_List;
        }


    }
}
