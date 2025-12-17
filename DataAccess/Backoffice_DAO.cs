using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using MindReadersPrime.Models;
using MindReadersPrime.Help;

namespace MindReadersPrime.DataAccess
{
    public class Backoffice_DAO
    {

        MethodHelp MH = new MethodHelp();
        DataSet DS = new DataSet();

        public DataSet Login(Login L)
        {
            Database Db = new SqlDatabase(MH.Connection());
            DbCommand dbc = Db.GetStoredProcCommand("SpLogin");
            Db.AddInParameter(dbc, "@L_No", DbType.Int32, L.L_No);
            Db.AddInParameter(dbc, "@L_Name", DbType.String, L.L_Name);
            Db.AddInParameter(dbc, "@L_Email", DbType.String, L.L_Email);
            Db.AddInParameter(dbc, "@L_Log", DbType.String, L.L_Log);
            Db.AddInParameter(dbc, "@L_Pas", DbType.String, L.L_Pas);
            Db.AddInParameter(dbc, "@L_Ri1", DbType.Int32, L.L_Ri1);
            Db.AddInParameter(dbc, "@L_Ri2", DbType.Int32, L.L_Ri2);
            Db.AddInParameter(dbc, "@L_Ri3", DbType.Int32, L.L_Ri3);
            Db.AddInParameter(dbc, "@L_Ri4", DbType.Int32, L.L_Ri4);
            Db.AddInParameter(dbc, "@L_Ri5", DbType.Int32, L.L_Ri5);
            Db.AddInParameter(dbc, "@L_Ri6", DbType.Int32, L.L_Ri6);
            Db.AddInParameter(dbc, "@L_Ri7", DbType.Int32, L.L_Ri7);
            Db.AddInParameter(dbc, "@L_Ri8", DbType.Int32, L.L_Ri8);
            Db.AddInParameter(dbc, "@L_Ri9", DbType.Int32, L.L_Ri9);
            Db.AddInParameter(dbc, "@L_Uc", DbType.Int32, L.L_Uc);
            Db.AddInParameter(dbc, "@L_Id", DbType.Int32, L.L_Id);
            DS = Db.ExecuteDataSet(dbc);
            return DS;
        }

        public List<Login> LogList(DataTable Dt)
        {
            List<Login> LogList = new List<Login>();
            if (DS.Tables.Count > 0)
            {
                foreach (DataRow dr in Dt.Rows)
                {
                    LogList.Add(
                        new Login
                        {
                            L_No = Convert.ToInt32(dr["L_No"]),
                            L_Log = Convert.ToString(dr["L_Log"]),
                            L_Pas = Convert.ToString(dr["L_Pas"]),
                        });
                }
            }
            return LogList;
        }



    }
}
