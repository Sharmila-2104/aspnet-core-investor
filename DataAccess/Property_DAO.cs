using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.Practices.EnterpriseLibrary.Data;
using MindReadersPrime.Help;
using MindReadersPrime.Models;
using System.Data;
using System.Data.Common;

namespace MindReadersPrime.DataAccess
{
    public class Property_DAO
    {
        MethodHelp MH = new MethodHelp();
        DataSet DS = new DataSet();
        public DataSet PropertyDB(Property P)
        {
            Database Db = new SqlDatabase(MH.Connection());
            DbCommand DbC = Db.GetStoredProcCommand("SpProperty");
            Db.AddInParameter(DbC, "@P_No", DbType.Int32, P.P_No);
            Db.AddInParameter(DbC, "@P_I_No", DbType.Int32, P.P_I_No);
            Db.AddInParameter(DbC, "@P_P_No", DbType.Int32, P.P_P_No);
            Db.AddInParameter(DbC, "@P_T_No", DbType.Int32, P.P_T_No);
            Db.AddInParameter(DbC, "@P_DaI", DbType.String, P.P_DaI);
            Db.AddInParameter(DbC, "@P_AmI", DbType.Double, P.P_AmI);
            Db.AddInParameter(DbC, "@P_Ins", DbType.Double, P.P_Ins);
            Db.AddInParameter(DbC, "@P_Amo", DbType.Double, P.P_Amo);
            Db.AddInParameter(DbC, "@P_Tds", DbType.Int32, P.P_Tds);
            Db.AddInParameter(DbC, "@P_Tot", DbType.Double, P.P_Tot);
            Db.AddInParameter(DbC, "@P_RT ", DbType.Int32, P.P_RT);
            Db.AddInParameter(DbC, "@P_CC ", DbType.Int32, P.P_CC);
            Db.AddInParameter(DbC, "@P_Id ", DbType.Int32, P.P_Id);
            DS = Db.ExecuteDataSet(DbC);
            return DS;
        }

        public List<Property> ProList(DataTable Dt)
        {
            List<Property> P_List = new List<Property>();
            foreach (DataRow dr in Dt.Rows)
            {
                P_List.Add(new Property()
                {
                    P_No = Convert.ToInt32(dr["P_No"]),
                    P_I_No = Convert.ToInt32(dr["P_I_No"]),
                    P_P_No = Convert.ToInt32(dr["P_P_No"]),
                    P_T_No = Convert.ToInt32(dr["P_T_No"]),
                    P_DaI = Convert.ToString(dr["P_DaI"]),
                    P_AmI = Convert.ToDouble(dr["P_AmI"]),
                    P_Ins = Convert.ToDouble(dr["P_Ins"]),
                    P_Amo = Convert.ToDouble(dr["P_Amo"]),
                    P_Tds = Convert.ToInt32(dr["P_Tds"]),
                    P_Tot = Convert.ToDouble(dr["P_Tot"]),
                    P_AT = Convert.ToInt32(dr["P_AT"]),

                });
            }
            return P_List;
        }

        public List<Property> ProEdit(DataTable Dt)
        {
            List<Property> P_List = new List<Property>();
            foreach (DataRow dr in Dt.Rows)
            {
                P_List.Add(new Property()
                {
                    P_No = Convert.ToInt32(dr["P_No"]),
                    P_I_No = Convert.ToInt32(dr["P_I_No"]),
                    P_P_No = Convert.ToInt32(dr["P_P_No"]),
                    P_T_No = Convert.ToInt32(dr["P_T_No"]),
                    P_DaI = Convert.ToString(dr["P_DaI"]),
                    P_AmI = Convert.ToDouble(dr["P_AmI"]),
                    P_Ins = Convert.ToDouble(dr["P_Ins"]),
                    P_Amo = Convert.ToDouble(dr["P_Amo"]),
                    P_Tds = Convert.ToInt32(dr["P_Tds"]),
                    P_Tot = Convert.ToDouble(dr["P_Tot"]),
                });
            }
            return P_List;
        }


    }
}
