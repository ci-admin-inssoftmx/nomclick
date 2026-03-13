using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
   public class BusExploracionFisica
    {
        public List<EntCatExploracionFisicas> ListaFisico()
        {
            List<EntCatExploracionFisicas> lista = new DatExploracionFisica().ListaCatExplaracion();
            return lista;
        }
        public List<EntCatExploracionFisicaOjos> ListaFisicoOjos()
        {
            List<EntCatExploracionFisicaOjos> lista = new DatExploracionFisica().ListaCatExplaracionOjos();
            return lista;
        }

        public int InsertExploracionA(EntExploracionFisicaA ExploA)
        {
            try
            {
                int InsertExplaracionA = new DatExploracionFisica().InsertExplaracionA(ExploA);
                new BusPonderacionEmpleado().PonderacionEmpleadoHistoriaClinica(ExploA.IdEmpleado, ExploA.IMC, ExploA.Peso,ExploA.Talla);
                return InsertExplaracionA;
            }
            catch (Exception)
            {

                throw;
            }
           
        }
        public int InsertExploracionB(List<EntExploracionFisicaB> ExploB)
        {
            try
            {
                int InsertExplaracionB = new DatExploracionFisica().InsertExplaracionB(ExploB);
                return InsertExplaracionB;
            }
            catch (Exception)
            {

                throw;
            }
          
        }
        public int InsertEmpOjos(List<EntExploracionFisicaOjos> ExpOjos)
        {
            try
            {
                int InsertOjos = new DatExploracionFisica().InsertExploOjos(ExpOjos);
                return InsertOjos;
            }
            catch (Exception)
            {

                throw;
            }
          
        }

        public EntExploracionFisicaA ListaFisicoA(int IdEmpleado,string Fecha)
        {
            EntExploracionFisicaA lista = new DatExploracionFisica().ListaExplaracionaA(IdEmpleado,Fecha);
            return lista;
        }
        public List<EntExploracionFisicaB> ListaFisicoB(int IdEmpleado, string Fecha)
        {
            List<EntExploracionFisicaB> lista = new DatExploracionFisica().ListaExplaracionaB(IdEmpleado, Fecha);
            return lista;
        }
        public List<EntExploracionFisicaOjos> ListaFisicoOjos(int IdEmpleado, string Fecha)
        {
            List<EntExploracionFisicaOjos> lista = new DatExploracionFisica().ListaExplaracionaOjos(IdEmpleado, Fecha);
            return lista;
        }

        public int UpdatetExploracionA(EntExploracionFisicaA ExploA)
        {
            int UpdateExplaracionA = new DatExploracionFisica().UpdateExplaracionA(ExploA);
            new BusPonderacionEmpleado().PonderacionEmpleadoHistoriaClinica(ExploA.IdEmpleado, ExploA.IMC, ExploA.Peso, ExploA.Talla);
            return UpdateExplaracionA;
        }
        public int UpdateExploracionB(List<EntExploracionFisicaB> ExploB)
        {
            int UpdateExplaracionB = new DatExploracionFisica().UpdateExplaracionB(ExploB);
            return UpdateExplaracionB;
        }
        public int UpdateEmpOjos(List<EntExploracionFisicaOjos> ExpOjos)
        {
            int UpdateOjos = new DatExploracionFisica().updateExploOjos(ExpOjos);
            return UpdateOjos;
        }



        #region Consulta Nutricional
        public int InsertarConsultaMedica(EntExploracionFisicaA consultaNutricional, EntPlicometria insertPlicometria)
        {
            int lstFamiliares = new DatExploracionFisica().InsertarConsultaNutricional(consultaNutricional, insertPlicometria);
            return lstFamiliares;
        }
        public int UpdateConsultaMedica(EntExploracionFisicaA consultaNutricional, EntPlicometria insertPlicometria, string IdEmpleado, string Fecha, string Consulta)
        {
            int lstFamiliares = new DatExploracionFisica().UpdateConsultaNutricional(consultaNutricional, insertPlicometria, IdEmpleado, Fecha, Consulta);
            return lstFamiliares;
        }

        public List<EntExploracionFisicaA> lstConsultaNutricional(int IdEmpleado)
        {
            List<EntExploracionFisicaA> lstConsultaHistorica = new DatExploracionFisica().ListaConsultaNutricional(IdEmpleado);
            return lstConsultaHistorica;
        }

         public EntPlicometria DatosConsultaNutricional(int IdEmpleado, string Fecha)
        {
            EntPlicometria Datos = new DatExploracionFisica().DatosPlicometria(IdEmpleado, Fecha);
            return Datos;
        }

        public EntExploracionFisicaA DatosConsultaNutricionalExpo(int IdConsulta)
        {
            EntExploracionFisicaA Datos = new DatExploracionFisica().DatosExposicion(IdConsulta);
            return Datos;
        }

        public EntExploracionFisicaA DatosFecha(int IdEmpleado)
        {
            EntExploracionFisicaA Datos = new DatExploracionFisica().EntFecha(IdEmpleado);
            return Datos;
        }


        //public int InsertarPlicometria(EntPlicometria insertPlicometria)
        //{
        //    try
        //    {
        //        int lstFamiliares = new DatExploracionFisica().InsertarPlicometria(insertPlicometria);
        //        return lstFamiliares;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //}   
        //public int UpdatePlicometria(EntPlicometria insertPlicometria, int IdEmpleado, string Fecha)
        //{
        //    try
        //    {
        //        int lstFamiliares = new DatExploracionFisica().UpdatePlicometria(insertPlicometria, IdEmpleado, Fecha);
        //        return lstFamiliares;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //}

        #endregion


        #region Modulo Mediciones
        public EntExploracionFisicaA cargarPesoTallaSiExiste(EntEmpleado Empleado) {
            return new DatExploracionFisica().cargarPesoTallaSiExiste(Empleado);
        }
        public bool existeRegistroEnExploracionFisicaA(int idEmpleado)
        {
            return new DatExploracionFisica().existeRegistroEnExploracionFisicaA(idEmpleado);
        }
        public EntExploracionFisicaA getPesoTalla(int idEmpleado)
        {
            return new DatExploracionFisica().getPesoTalla(idEmpleado);
        }
        public int insertarTallaPeso(string cintura, string imc, string peso, string talla, int idEmpleado)
        {
            return new DatExploracionFisica().insertarTallaPeso(cintura, imc, peso, talla, idEmpleado);
        }

        public int actualizarTallaPeso(string cintura, string imc, string peso, string talla, int idExploracionFisica)
        {
            return new DatExploracionFisica().actualizarTallaPeso(cintura, imc, peso, talla, idExploracionFisica);
        }
        #endregion

    }
}
