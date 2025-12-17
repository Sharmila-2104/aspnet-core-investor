using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.Practices.EnterpriseLibrary.Data;
using MindReadersPrime.Help;
using System.Data.Common;
using System.Data;
using MindReadersPrime.Models;

namespace MindReadersPrime.Data_Access
{
    public class Source_DAO
    {
        MethodHelp MH = new MethodHelp();
        DataSet DS = new DataSet();

        public DataSet SourceDB(Source S)
        {
            Database Db = new SqlDatabase(MH.Connection());
            DbCommand DbC = Db.GetStoredProcCommand("SpSource");
            Db.AddInParameter(DbC, "S_No", DbType.Int32, S.S_No);
            Db.AddInParameter(DbC, "S_Na", DbType.String, S.S_Na);
            Db.AddInParameter(DbC, "S_RT", DbType.Int32, S.S_RT);
            Db.AddInParameter(DbC, "S_CC", DbType.Int32, S.S_CC);
            Db.AddInParameter(DbC, "S_Id", DbType.Int32, S.S_Id);
            DS = Db.ExecuteDataSet(DbC);
            return (DS);
        }
        public List<Source> SouList(DataTable Dt)
        {
            List<Source> S_List = new List<Source>();
            foreach (DataRow dr in Dt.Rows)
            {
                S_List.Add(
                     new Source
                     {
                         S_No = Convert.ToInt32(dr["S_No"]),
                         S_Na = Convert.ToString(dr["S_Na"]),
                         S_AT = Convert.ToInt32(dr["S_AT"]),


                     });

            }
            return S_List;

        }
        public List<Source> SouEdit(DataTable Dt)
        {
            List<Source> S_List = new List<Source>();
            foreach (DataRow dr in Dt.Rows)
            {
                S_List.Add(
                    new Source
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
