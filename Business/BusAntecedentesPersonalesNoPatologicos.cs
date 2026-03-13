using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;

namespace com.inssoftmx.Business
{
    public class BusAntecedentesPersonalesNoPatologicos
    {

        public List<EntCatTabaquismoFrecuencia> lstCatTabaquismo()
        {
            List<EntCatTabaquismoFrecuencia> lstTabaquismo = new DatAntecedentesPersonalesNoPatologicos().lstCatTabaquismo();
            return lstTabaquismo;
        }
        public List<EntCatTabaquismoAnosHabito> lstCatTabaquismoAnos()
        {
            List<EntCatTabaquismoAnosHabito> lstAnos = new DatAntecedentesPersonalesNoPatologicos().lstCatTabaquismoAnos();
            return lstAnos;
        }
        public List<EntCatTabaquismoExfumador> lstCatTabaquismoEx()
        {
            List<EntCatTabaquismoExfumador> lstEx = new DatAntecedentesPersonalesNoPatologicos().lstCatTabaquismoExfumador();
            return lstEx;
        }
        public int InserTipoSanguineo(EntAntecedentesPersonalesNoPatologicos AnteNoPat)
        {
            try
            {
                int InsertnoPat = new DatAntecedentesPersonalesNoPatologicos().InsertTipoSanguineo(AnteNoPat);
                return InsertnoPat;
            }
            catch (Exception)
            {

                throw;
            }
          
        }
        public int InsertTabaquismo(EntTabaquismo Tab)
        {
            try
            {
                int InsertTab = new DatAntecedentesPersonalesNoPatologicos().InsertTabaquismo(Tab);
                return InsertTab;
            }
            catch (Exception)
            {

                throw;
            }
          
        }
        public int InsertAlcoholismo(EntAlcoholismo Alco)
        {
            try
            {
                int InsertAlco = new DatAntecedentesPersonalesNoPatologicos().InsertarAlcoholismo(Alco);
                return InsertAlco;
            }
            catch (Exception)
            {

                throw;
            }
          
        }
        public int InsertDrogas(EntDrogasFarmacos Drogas)
        {
            try
            {
                int InsertDrogas = new DatAntecedentesPersonalesNoPatologicos().InsertarDrogas(Drogas);
                return InsertDrogas;
            }
            catch (Exception)
            {

                throw;
            }
           
        }
        public int insertEjercicios(EntHabitosEjercicio Habitos)
        {
            try
            {
                int InsertHabitos = new DatAntecedentesPersonalesNoPatologicos().InsertarEjercicio(Habitos);
                return InsertHabitos;
            }
            catch (Exception)
            {

                throw;
            }
          
        }
        public int InsertCatLesiones(EntCatLesionesMusculoEsqueleticas CatLes)
        {
            try
            {
                int InsertCat = new DatAntecedentesPersonalesNoPatologicos().InsertarCatLesiones(CatLes);
                return InsertCat;
            }
            catch (Exception)
            {

                throw;
            }
           
        }
        public int InsertLesiones(EntLesionesMusculoEsqueleticas Lesiones)
        {
            try
            {
                int InsertLes = new DatAntecedentesPersonalesNoPatologicos().InsertarLesiones(Lesiones);
                return InsertLes;
            }
            catch (Exception)
            {

                throw;
            }
            
        }
        public EntCatLesionesMusculoEsqueleticas BuscarcatLes(int IdEmpleadio)
        {
            EntCatLesionesMusculoEsqueleticas catLes = new DatAntecedentesPersonalesNoPatologicos().BuscarCatLesionesPorId(IdEmpleadio);
            return catLes;
        }
        public int InsertGine(EntAntecedentesGinecoObstetricos Gine)
        {
            try
            {
                int InsertGine = new DatAntecedentesPersonalesNoPatologicos().InsertarGine(Gine);
                return InsertGine;
            }
            catch (Exception)
            {

                throw;
            }
           

        }
        public EntAntecedentesPersonalesNoPatologicos EntNoPatologicos(int IdEmpleado, string Fecha)
        {
            EntAntecedentesPersonalesNoPatologicos entNo = new DatAntecedentesPersonalesNoPatologicos().EntNoPatologicos(IdEmpleado, Fecha);
            return entNo;
        }
        public EntTabaquismo EntTabaco(int IdEmpleado, string Fecha)
        {
            EntTabaquismo entT = new DatAntecedentesPersonalesNoPatologicos().EntTabaco(IdEmpleado, Fecha);
            return entT;
        }
        public EntAlcoholismo EntAlcoholismo(int IdEmpleado, string Fecha)
        {
            EntAlcoholismo entT = new DatAntecedentesPersonalesNoPatologicos().EntAlcoho(IdEmpleado, Fecha);
            return entT;
        }
        public EntDrogasFarmacos EntDatosDrogas(int IdEmpleado, string Fecha)
        {
            EntDrogasFarmacos entD = new DatAntecedentesPersonalesNoPatologicos().EntDrogas(IdEmpleado, Fecha);
            return entD;
        }
        public EntHabitosEjercicio EntEjercicios(int IdEmpleado, string Fecha)
        {
            EntHabitosEjercicio entH = new DatAntecedentesPersonalesNoPatologicos().EntHabitos(IdEmpleado, Fecha);
            return entH;
        }
        public EntCatLesionesMusculoEsqueleticas EntEsqueleticas(int IdEmpleado, string Fecha)
        {
            EntCatLesionesMusculoEsqueleticas entM = new DatAntecedentesPersonalesNoPatologicos().EntCatLesiones(IdEmpleado, Fecha);
            return entM;
        }
        public EntLesionesMusculoEsqueleticas EntLesionesMusculo(int IdEmpleado, string Fecha)
        {
            EntLesionesMusculoEsqueleticas entL = new DatAntecedentesPersonalesNoPatologicos().EntLesiones(IdEmpleado, Fecha);
            return entL;
        }
        public EntAntecedentesGinecoObstetricos EntGinecoObstetricos(int IdEmpleado, string Fecha)
        {
            EntAntecedentesGinecoObstetricos entG = new DatAntecedentesPersonalesNoPatologicos().EntGineco(IdEmpleado, Fecha);
            return entG;
        }
        public int updateTipoSanguineo(EntAntecedentesPersonalesNoPatologicos AnteNoPat)
        {
            int InsertnoPat = new DatAntecedentesPersonalesNoPatologicos().updateTipoSanguineo(AnteNoPat);
            return InsertnoPat;
        }
        public int updateTabaquismo(EntTabaquismo Tab)
        {
            int InsertTab = new DatAntecedentesPersonalesNoPatologicos().updateTabaquismo(Tab);
            return InsertTab;
        }
        public int updateAlcoholismo(EntAlcoholismo Alco)
        {
            int InsertAlco = new DatAntecedentesPersonalesNoPatologicos().UdpateAlcoholismo(Alco);
            return InsertAlco;
        }

        public int updateDrogas(EntDrogasFarmacos Drogas)
        {
            int InsertDrogas = new DatAntecedentesPersonalesNoPatologicos().UdpateDrogas(Drogas);
            return InsertDrogas;
        }

        public int updateEjercicios(EntHabitosEjercicio Habitos)
        {
            int InsertHabitos = new DatAntecedentesPersonalesNoPatologicos().udpateEjercicio(Habitos);
            return InsertHabitos;
        }

        public int updateCatLesiones(EntCatLesionesMusculoEsqueleticas CatLes)
        {
            int InsertCat = new DatAntecedentesPersonalesNoPatologicos().updateCatLesiones(CatLes);
            return InsertCat;
        }

        public int updateLesiones(EntLesionesMusculoEsqueleticas Lesiones)
        {
            int InsertLes = new DatAntecedentesPersonalesNoPatologicos().UpdateLesiones(Lesiones);
            return InsertLes;
        }
        public int UpdateGine(EntAntecedentesGinecoObstetricos Gine)
        {
            int InsertGine = new DatAntecedentesPersonalesNoPatologicos().UpdateGine(Gine);
            return InsertGine;

        }

        public EntAntecedentesGinecoObstetricos DatosGineco(int IdEmpleado) 
        {
            EntAntecedentesGinecoObstetricos entDatos =new DatAntecedentesPersonalesNoPatologicos().EntDAtosGineco(IdEmpleado);
            return entDatos;
        }
    }
}
