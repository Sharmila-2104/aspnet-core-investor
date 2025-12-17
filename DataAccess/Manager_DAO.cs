using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using MindReadersPrime.Help;
using MindReadersPrime.Models;

namespace MindReadersPrime.DataAccess
{
    public class Manager_DAO
    {
        Manager M = new Manager();
        MethodHelp MH = new MethodHelp();
        DataSet DS = new DataSet();
        public DataSet ManageDB(Manager M)
        {
            Database Db = new SqlDatabase(MH.Connection());
            DbCommand DbC = Db.GetStoredProcCommand("SpManager");
            Db.AddInParameter(DbC, "@M_No", DbType.Int32, M.M_No);
            Db.AddInParameter(DbC, "@M_Na", DbType.String, M.M_Na);
            Db.AddInParameter(DbC, "@M_Ema", DbType.String, M.M_Ema);
            Db.AddInParameter(DbC, "@M_Mob", DbType.String, M.M_Mob);
            Db.AddInParameter(DbC, "@M_Add", DbType.String, M.M_Add);
            Db.AddInParameter(DbC, "@M_RT", DbType.Int32, M.M_RT);
            Db.AddInParameter(DbC, "@M_CC", DbType.Int32, M.M_CC);
            Db.AddInParameter(DbC, "@M_Id", DbType.Int32, M.M_Id);
            DS = Db.ExecuteDataSet(DbC);
            return DS;
        }


        public List<Manager> ManageList(DataTable Dt)
        {
            List<Manager> M_List = new List<Manager>();
            foreach (DataRow dr in Dt.Rows)
            {
                M_List.Add(new Manager()
                {
                    M_No = Convert.ToInt32(dr["M_No"]),
                    M_Na = Convert.ToString(dr["M_Na"]),
                    M_Mob = Convert.ToString(dr["M_Mob"]),
                    M_Ema = Convert.ToString(dr["M_Ema"]),
                    M_AT = Convert.ToInt32(dr["M_AT"]),
                });
            }
            return M_List;
        }
        public List<Manager> ManageEdit(DataTable Dt)
        {
            List<Manager> M_List = new List<Manager>();
            foreach (DataRow dr in Dt.Rows)
            {
                M_List.Add(new Manager()
                {
                    M_No = Convert.ToInt32(dr["M_No"]),
                    M_Na = Convert.ToString(dr["M_Na"]),
                    M_Mob = Convert.ToString(dr["M_Mob"]),
                    M_Ema = Convert.ToString(dr["M_Ema"]),
                    M_Add = Convert.ToString(dr["M_Add"]),
                    M_AT = Convert.ToInt32(dr["M_AT"]),
                });
            }
            return M_List;
        }
    }


}
