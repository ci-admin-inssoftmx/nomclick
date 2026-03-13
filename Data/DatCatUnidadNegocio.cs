using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatUnidadNegocio 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerUnidadNegocio(int idLuegar,int idEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select unidad.IdCatUnidadNegocio,unidad.DescCatUnidadNegocio from tb_CatUnidadNegocio as unidad " +
                                 "inner join tb_CatLugaresTrabajo as lugar on unidad.IdCatLugarTrabajo = lugar.IdCatLugarTrabajo " +
                                 "where lugar.IdCatLugarTrabajo = " + idLuegar + " and unidad.idEmpresa="+ idEmpresa + " and lugar.idEmpresa="+ idEmpresa + " order by unidad.DescCatUnidadNegocio asc");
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
        public List<EntCatUnidadNegocio> GetListUnidadNegocio(int idLuegar,int idEmpresa)
        {
            try {
                DataTable table = ObtenerUnidadNegocio(idLuegar, idEmpresa);
                List<EntCatUnidadNegocio> lst = new List<EntCatUnidadNegocio>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatUnidadNegocio EntEmp = new EntCatUnidadNegocio();
                    EntEmp.IdCatUnidadNegocio = Convert.ToInt32(dr["IdCatUnidadNegocio"]);
                    EntEmp.DescCatUnidadNegocio = Convert.ToString(dr["DescCatUnidadNegocio"]);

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