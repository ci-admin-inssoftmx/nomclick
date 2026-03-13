using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusPiramideOrganizacional : BusAbstracta
    {
        public DataTable ObtenerNivelEmpresa(int IdEmpresa, int IndicePadre)
        {
            dt = new DatPiramideOrganizacional().ObtenerNivelEmpresa(IdEmpresa, IndicePadre);
            return dt;
        }

        public DataTable ObtenerCatNivelEmpresa(int IndicePadre)
        {
            dt = new DatPiramideOrganizacional().ObtenerCatNivelEmpresa(IndicePadre);
            return dt;
        }

        public DataTable ObtenerCatNivelRelacionEmpresa(int IndicePadre)
        {
            dt = new DatPiramideOrganizacional().ObtenerCatNivelRelacionEmpresa(IndicePadre);
            return dt;
        }

        public int InsertNivelEmpresa(EntNivelesEmpresa entNivelesEmpresa)
        {
            int regreso = new DatPiramideOrganizacional().InsertaNivelEmpresa(entNivelesEmpresa);
            return regreso;
        }


        public int InsertaCatNivelEmpresa(EntCatNivelesEmpresa entCatNivelesEmpresa)
        {
            int regreso = new DatPiramideOrganizacional().InsertaCatNivelEmpresa(entCatNivelesEmpresa);
            return regreso;
        }

        public int ActualizaCatNivelEmpresa(EntCatNivelesEmpresa entCatNivelesEmpresa)
        {
            int regreso = new DatPiramideOrganizacional().ActualizaCatNivelEmpresa(entCatNivelesEmpresa);
            return regreso;
        }

        public int EliminaCatNivelEmpresa(int IdCatNivelEmpresa)
        {
            int regreso = new DatPiramideOrganizacional().EliminaCatNivelEmpresa(IdCatNivelEmpresa);
            return regreso;
        }

        public List<EntNivelesEmpresa> ObtenerNivelesEmpresaPorEmpresa(int IdEmpresa)
        {
            List<EntNivelesEmpresa> LstNivelesempresa = new DatPiramideOrganizacional().GetNivelesEmpresaPorEmpresa(IdEmpresa);
            return LstNivelesempresa;
        }

        public List<EntCatNivelesEmpresa> ObtenerCatalogoNivelesPorNivel(int IdNivel)
        {
            List<EntCatNivelesEmpresa> LstCatnivelesEmpresa = new DatPiramideOrganizacional().GetCatalogoNivelesporNivel(IdNivel);
            return LstCatnivelesEmpresa;
        }

        public int ObtenerIdNivelPadre(int idNivel)
        {
            int IdNivelPadre = 0;
            dt = new DatPiramideOrganizacional().ObtenerIdNivelPadre(idNivel);

            IdNivelPadre = int.Parse(dt.Rows[0][0].ToString());

            return IdNivelPadre;
        }
    }
        
}
