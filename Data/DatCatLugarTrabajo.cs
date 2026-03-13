using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatLugarTrabajo
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        //Obtiene datos para llenar DropDownList LugaresTrabajo
        public DataTable ObtenerCatLugaresTrabajo(int idRegion,int idEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select lugar.IdCatLugarTrabajo,lugar.DescCatLugarTrabajo from tb_CatLugaresTrabajo as lugar " +
                                 "inner join tb_CatRegionPlanta as region on region.IdCatRegionPlanta = lugar.IdCatRegionPlanta " +
                                 "where region.IdCatRegionPlanta = " + idRegion + " and lugar.idEmpresa="+ idEmpresa + " and region.idEmpresa="+ idEmpresa + " order by lugar.DescCatLugarTrabajo asc");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        //Dll LugaresTrabajo
        public List<EntCatLugaresTrabajo> GetListLugaresTrabajo(int idRegion,int idEmpresa)
        {
            try {
                DataTable table = ObtenerCatLugaresTrabajo(idRegion, idEmpresa);
                List<EntCatLugaresTrabajo> lst = new List<EntCatLugaresTrabajo>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatLugaresTrabajo EntEmp = new EntCatLugaresTrabajo();
                    EntEmp.IdCatLugarTrabajo = Convert.ToInt32(dr["IdCatLugarTrabajo"]);
                    EntEmp.DescCatLugarTrabajo = Convert.ToString(dr["DescCatLugarTrabajo"]);

                    lst.Add(EntEmp);
                }

                return lst;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}