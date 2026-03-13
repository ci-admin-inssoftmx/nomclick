using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
   public class BusCatAntecedentesPersonalesPatologicos
    {
        public List<EntCatAntecedentesPersonalesPatologicos> ObtenerListaTablaPersonal()
        {
            List<EntCatAntecedentesPersonalesPatologicos> ListaTablaPersonal = new DatCatAntecedentesPersonalesPatologicos().ListaTablaHistoriaPersonalmenor6();
            return ListaTablaPersonal;
        }

        public List<EntCatAntecedentesPersonalesPatologicos> ObtenerListaTablaPersonalMayor7()
        {
            List<EntCatAntecedentesPersonalesPatologicos> ListaTablaPersonal = new DatCatAntecedentesPersonalesPatologicos().ListaTablaHistoriaPersonalMayor7();
            return ListaTablaPersonal;
        }

        public int InsertarAntecedentesPatologicosMenor6(List<EntAntecedentesPersonalesPatologicos> insertPatologicos)
        {
            try
            {
                int eliminaAntecedentes = new DatCatAntecedentesPersonalesPatologicos().EliminaAntecedentesPerPat(insertPatologicos);

                int InsertarAntecdentes = new DatCatAntecedentesPersonalesPatologicos().InertarAntecedentesPerPat(insertPatologicos);
                return InsertarAntecdentes;
            }
            catch (Exception)
            {

                throw;
            }
          
        }

        public int InsertarAntecedentesPatologicosMayor7(List<EntAntecedentesPersonalesPatologicos> insertPatologicos)
        {
            int insertPat = new DatCatAntecedentesPersonalesPatologicos().InertarAntecedentesPerPatMayor7(insertPatologicos);
            return insertPat;
        }

        public List<EntAntecedentesPersonalesPatologicos> lstAntecednetesPa(int IdEmpleado)
        {
            List<EntAntecedentesPersonalesPatologicos> lst = new DatCatAntecedentesPersonalesPatologicos().lstAntePatolo(IdEmpleado);
            return lst;
        }

        public int UpdateAntecedentesPatologicosMenor6(List<EntAntecedentesPersonalesPatologicos> insertPatologicos,int IdEmpelado)
        {
            int InsertarAntecdentes = new DatCatAntecedentesPersonalesPatologicos().updateAntecedentesPerPat(insertPatologicos, IdEmpelado);
            return InsertarAntecdentes;
        }

        public int InsertarAntecedentesPersonales(List<EntAntecedentesPersonalesPatologicos> insertPatologicos,int IdEmpleado)
        {
            try
            {
                int InsertarAntecdentes = new DatCatAntecedentesPersonalesPatologicos().InertarAntecedentesPersonales(insertPatologicos , IdEmpleado);
                return InsertarAntecdentes;
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}
