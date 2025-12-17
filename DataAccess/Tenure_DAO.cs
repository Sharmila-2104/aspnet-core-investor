using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.Practices.EnterpriseLibrary.Data;
using MindReadersPrime.Help;
using MindReadersPrime.Models;
using System.Data.Common;
using System.Data;

namespace MindReadersPrime.Data_Access
{
    public class Tenure_DAO
    {
        MethodHelp MH = new MethodHelp();
        DataSet DS = new DataSet();

        public DataSet TenureDB(Tenure T)
        {
            Database Db = new SqlDatabase(MH.Connection());
            DbCommand DbC = Db.GetStoredProcCommand("SpTenure");
            Db.AddInParameter(DbC, "T_No", DbType.Int32, T.T_No);
            Db.AddInParameter(DbC, "T_Na", DbType.String, T.T_Na);
            Db.AddInParameter(DbC, "T_Tem", DbType.Int32, T.T_Tem);
            Db.AddInParameter(DbC, "T_RT", DbType.Int32, T.T_RT);
            Db.AddInParameter(DbC, "T_CC", DbType.Int32, T.T_CC);
            Db.AddInParameter(DbC, "T_Id", DbType.Int32, T.T_Id);
            DS = Db.ExecuteDataSet(DbC);
            return (DS);
        }
        public List<Tenure> TenList(DataTable Dt)
        {
            List<Tenure> T_List = new List<Tenure>();
            foreach (DataRow dr in Dt.Rows)
            {
                T_List.Add(
                     new Tenure
                     {
                         T_No = Convert.ToInt32(dr["T_No"]),
                         T_Na = Convert.ToString(dr["T_Na"]),
                         T_Tem = Convert.ToInt32(dr["T_Tem"]),
                         T_AT = Convert.ToInt32(dr["T_AT"]),


                     });

            }
            return T_List;

        }
        public List<Tenure> TenEdit(DataTable Dt)
        {
            List<Tenure> T_List = new List<Tenure>();
            foreach (DataRow dr in Dt.Rows)
            {
                T_List.Add(
                    new Tenure
                    {
                        T_No = Convert.ToInt32(dr["T_No"]),
                        T_Na = Convert.ToString(dr["T_Na"]),
                        T_Tem = Convert.ToInt32(dr["T_Tem"]),
                        T_AT = Convert.ToInt32(dr["T_AT"]),
                    });
            }
            return T_List;
        }

    }
}
