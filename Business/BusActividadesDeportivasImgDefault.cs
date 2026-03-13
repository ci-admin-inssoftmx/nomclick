using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusActividadesDeportivasImgDefault
    {
        public List<EntActividadesDeportivasImgDefault> GetImageActividadesDeportivasDefault() {
            List<EntActividadesDeportivasImgDefault> ListActividadesDeportivas = new DatActividadesDeportivasImgDefault().GetActividadesDeportivasImgDefault();
            return ListActividadesDeportivas;
        }
    }
}
