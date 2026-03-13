using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusAntecedentesFamiliares
    {
        public List<EntCatAntecedentesFamiliares> ListaAntecedentesFamiliares()
        {
            List<EntCatAntecedentesFamiliares> ListaCatAntecedentes = new DatAntecedentesFamiliares().ListaAntecedentesFamiliares();
            return ListaCatAntecedentes;
        }

        public int InsertarAntecedentesFamiliares(List<EntAntecedentesFamiliares> insertFam, int IdStaff)
        {
            try
            {
                int eliminaFamiliar = new DatAntecedentesFamiliares().EliminarAntecedentes(insertFam[0].IdEmpleado);

                int lstFamiliares = new DatAntecedentesFamiliares().InsertarAntFamiliares(insertFam);

                //Metodo para agregar a bitacora en formulario antecedentes
                int lstAntecedente = new DatAntecedentesFamiliares().AltaBitacoraHistoriaClinica(IdStaff, insertFam[0].IdEmpleado);
                return lstFamiliares;
            }
            catch (Exception)
            {

                throw;
            }
          
        }

        public List<EntAntecedentesFamiliares> lstAntecedentes(int IdEmpleado)
        {
            List<EntAntecedentesFamiliares> lstentFam = new DatAntecedentesFamiliares().lstAntec(IdEmpleado);
            return lstentFam;
        }

        public List<EntAntecedentesFamiliares> ListAntecedentesFamiliaresTop9(int IdEmpleado)
        {
            List<EntAntecedentesFamiliares> ListAntecedentesFamiliares = new DatAntecedentesFamiliares().ListAntecedentesFamiliaresTop9(IdEmpleado);
            return ListAntecedentesFamiliares;

        }

        public int udpateAntecedentesFamiliares(List<EntAntecedentesFamiliares> insertFam, int IdEmpleado,int IdStaff)
        {
            try
            {
                int lstFamiliares = new DatAntecedentesFamiliares().udpateAntFamiliares(insertFam, IdEmpleado);

                //Metodo para agregar a bitacora en formulario antecedentes
                int lstAntecedente = new DatAntecedentesFamiliares().AltaBitacoraHistoriaClinica(IdStaff, IdEmpleado);
                return lstFamiliares;
            }
            catch (Exception)
            {

                throw;
            }
          
        }

        public int InsertAntecedentes(List<EntAntecedentesFamiliares> insertFam ,int IdEmpleado)
        {
            try
            {
                int lstFamiliares = new DatAntecedentesFamiliares().InsertarAntecedentes(insertFam, IdEmpleado);
                return lstFamiliares;
            }
            catch (Exception)
            {

                throw;
            }

        }
        public int udpateAntecedentesFamiliaresAntecedentes(List<EntAntecedentesFamiliares> insertFam, int IdEmpleado)
        {
            int lstFamiliares = new DatAntecedentesFamiliares().UpdateAntecedentesAntecedentes(insertFam, IdEmpleado);
            return lstFamiliares;
        }

        #region Antecedentes
        public int AltaBitacorAntecedentes(int IdMedico, int IdEmpleado)
        {
            try
            {
                int lstFamiliares = new DatAntecedentesFamiliares().AltaBitacoraHistoriaClinica(IdMedico, IdEmpleado);
                return lstFamiliares;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public List<EntBitacoraAntecedentes> BitacoraAntecdentes(int IdEmpleado)
        {
            try
            {
                List<EntBitacoraAntecedentes> ListAntecedentesFamiliares = new DatAntecedentesFamiliares().EntBitacoraGrid(IdEmpleado);
                return ListAntecedentesFamiliares;
            }
            catch (Exception)
            {

                throw;
            }
           

        }
        #endregion
    }
}