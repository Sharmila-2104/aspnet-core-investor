using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.Practices.EnterpriseLibrary.Data;
using MindReadersPrime.Help;
using MindReadersPrime.Models;
using System.Data.Common;
using System.Data;

namespace MindReadersPrime.Data_Access
{
    public class SubSource_DAO
    {
        MethodHelp MH = new MethodHelp();
        DataSet DS = new DataSet();

        public DataSet SubSourceDB (SubSource S)
        {
            Database Db = new SqlDatabase(MH.Connection());
            DbCommand DbC = Db.GetStoredProcCommand("SpSubSource");
            Db.AddInParameter(DbC, "S_No", DbType.Int32, S.S_No);
            Db.AddInParameter(DbC, "S_Na", DbType.String, S.S_Na);
            Db.AddInParameter(DbC, "S_RT", DbType.Int32, S.S_RT);
            Db.AddInParameter(DbC, "S_CC", DbType.Int32, S.S_CC);
            Db.AddInParameter(DbC, "S_Id", DbType.Int32, S.S_Id);
            DS = Db.ExecuteDataSet(DbC);
            return (DS);
        }
        public List<SubSource> SubList(DataTable Dt)
        {
            List<SubSource> S_List = new List<SubSource>();
            foreach (DataRow dr in Dt.Rows)
            {
                S_List.Add(
                     new SubSource
                     {
                         S_No = Convert.ToInt32(dr["S_No"]),
                         S_Na = Convert.ToString(dr["S_Na"]),
                         S_AT = Convert.ToInt32(dr["S_AT"]),


                     });

            }
            return S_List;

        }
        public List<SubSource> SubEdit(DataTable Dt)
        {
            List<SubSource> S_List = new List<SubSource>();
            foreach (DataRow dr in Dt.Rows)
            {
                S_List.Add(
                    new SubSource
                    {
                        S_No = Convert.ToInt32(dr["S_No"]),
                        S_Na = Convert.ToString(dr["S_Na"]),
                        S_AT = Convert.ToInt32(dr["S_AT"]),
                    });
            }
            return S_List;
        }

    }
}
