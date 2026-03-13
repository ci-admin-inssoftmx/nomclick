using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusActividadesDeportivas
    {
        public int AltaActividadesDeportivas(EntActividadesDeportivas ActividadDeportiva) {
            int LineasAfectadas = new DatActividadesDeportivas().AltaActiviadesDeportivas(ActividadDeportiva);
            return LineasAfectadas;
        }

        public List<EntActividadesDeportivas> ListActividadesDeportivas(int IdActividaDeportiva,int IdEmpresa) {
            List<EntActividadesDeportivas> ActividadesDeportivas = new DatActividadesDeportivas().ListActividadesDeportivas(IdActividaDeportiva, IdEmpresa);
            return ActividadesDeportivas;
        }

        public List<EntActividadesDeportivas> ListActividadesDeportivasActivas(int IdActividaDeportiva, int IdEmpresa)
        {
            List<EntActividadesDeportivas> ActividadesDeportivas = new DatActividadesDeportivas().ListActividadesDeportivasActivas(IdActividaDeportiva, IdEmpresa);
            return ActividadesDeportivas;
        }


        public EntActividadesDeportivas GetActividadDeportivaPorId(int IdActividadDeportiva)
        {
            EntActividadesDeportivas ActividadesDeportivas = new DatActividadesDeportivas().GetActividadesDeportivasPorId(IdActividadDeportiva);
            return ActividadesDeportivas;
        }

        public int BajaActividadesDeportivas(int IdActividadDeportiva) {
            int LineasAfectadas = new DatActividadesDeportivas().BajaActividadesDeportivas(IdActividadDeportiva);
            return LineasAfectadas;
        }

        public int ModificacionActividadDeportiva(EntActividadesDeportivas ActividadDeportiva) {
            int LineasAfectadas = new DatActividadesDeportivas().ModificacionActividadDeportiva(ActividadDeportiva);
            return LineasAfectadas;
        }

        public byte[] GetImageActividadesDeportivas(int IdActividadeDeportivas)
        {
            byte[] ImgActividadesDefault = new DatActividadesDeportivas().GetActividadesDeportivasImg(IdActividadeDeportivas);
            return ImgActividadesDefault;
        }

    }
}
