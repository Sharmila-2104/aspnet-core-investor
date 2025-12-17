using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.Practices.EnterpriseLibrary.Data;
using MindReadersPrime.Help;
using System.Data.Common;
using System.Data;
using MindReadersprime.Models;

namespace MindReadersPrime.Data_Access
{
    public class Project_DAO
    {
        MethodHelp MH = new MethodHelp();
        DataSet DS = new DataSet();
        public DataSet ProjectDB(Project P)
        {
            Database Db = new SqlDatabase(MH.Connection());
            DbCommand DbC = Db.GetStoredProcCommand("SpProject");
            Db.AddInParameter(DbC, "@P_No", DbType.Int32, P.P_No);
            Db.AddInParameter(DbC, "@P_Na", DbType.String, P.P_Na);
            Db.AddInParameter(DbC, "@P_Loc", DbType.String, P.P_Loc);
            Db.AddInParameter(DbC, "@P_Typ", DbType.String, P.P_Typ);
            Db.AddInParameter(DbC, "@P_BAre", DbType.String, P.P_BAre);
            Db.AddInParameter(DbC, "@P_PAre", DbType.String, P.P_PAre);
            Db.AddInParameter(DbC, "@P_Unit", DbType.String, P.P_Unit);
            Db.AddInParameter(DbC, "@P_Fa", DbType.String, P.P_Fa);
            Db.AddInParameter(DbC, "@P_LDa", DbType.String, P.P_LDa);
            Db.AddInParameter(DbC, "@P_IFu", DbType.String, P.P_IFu);
            Db.AddInParameter(DbC, "@P_Img", DbType.String, P.P_Img);
            Db.AddInParameter(DbC, "@P_RT", DbType.Int32, P.P_RT);
            Db.AddInParameter(DbC, "@P_CC", DbType.Int32, P.P_CC);
            Db.AddInParameter(DbC, "@P_Id", DbType.Int32, P.P_Id);
            DS = Db.ExecuteDataSet(DbC);
            return DS;

        }
        public List<Project> ProList(DataTable Dt)
        {
            List<Project> P_List = new List<Project>();
            foreach (DataRow dr in Dt.Rows)
            {
                P_List.Add(new Project()
                {
                    P_No = Convert.ToInt32(dr["P_No"]),
                    P_Na = Convert.ToString(dr["P_Na"]),
                    P_Loc = Convert.ToString(dr["P_Loc"]),
                    P_Typ = Convert.ToString(dr["P_Typ"]),
                    P_BAre = Convert.ToString(dr["P_BAre"]),
                    P_PAre = Convert.ToString(dr["P_PAre"]),
                    P_Unit = Convert.ToString(dr["P_Unit"]),
                    P_Fa = Convert.ToString(dr["P_Fa"]),
                    P_LDa = Convert.ToString(dr["P_LDa"]),
                    P_IFu = Convert.ToString(dr["P_IFu"]),
                    P_Img = Convert.ToString(dr["P_Img"]),
                    P_AT = Convert.ToInt32(dr["P_AT"]),
                });
            }
            return P_List;
        }
        public List<Project> ProEdit(DataTable Dt)
        {
            List<Project> P_List = new List<Project>();
            foreach (DataRow dr in Dt.Rows)
            {
                P_List.Add(new Project()
                {
                    P_No = Convert.ToInt32(dr["P_No"]),
                    P_Na = Convert.ToString(dr["P_Na"]),
                    P_Loc = Convert.ToString(dr["P_Loc"]),
                    P_Typ = Convert.ToString(dr["P_Typ"]),
                    P_BAre = Convert.ToString(dr["P_BAre"]),
                    P_PAre = Convert.ToString(dr["P_PAre"]),
                    P_Unit = Convert.ToString(dr["P_Unit"]),
                    P_Fa = Convert.ToString(dr["P_Fa"]),
                    P_LDa = Convert.ToString(dr["P_LDa"]),
                    P_IFu = Convert.ToString(dr["P_IFu"]),
                    P_Img = Convert.ToString(dr["P_Img"]),
                    P_AT = Convert.ToInt32(dr["P_AT"]),
                });
            }
            return P_List;
        }
    }
}
