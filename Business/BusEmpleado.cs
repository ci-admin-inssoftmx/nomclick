using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusEmpleado : BusAbstracta
    {
        public EntEmpleado ObtenerEmpleado(int IdEmpleado)
        {
            EntEmpleado Empleado = new DatEmpleado().GetEmpleado(IdEmpleado);
            return Empleado;
        }

        public EntEmpleado BusquedaEmpleado(int IdEmpleado)
        {
            EntEmpleado Colaborador = new DatEmpleado().GetBusquedaEmpleado(IdEmpleado);
            return Colaborador;
        }

        public EntEmpleado BusquedaEmpleado(int IdEmpresa,string IdSocio, string  nombre, string apPaterno, string apMaterno)
        {
            EntEmpleado Colaborador = new DatEmpleado().GetBusquedaEmpleado(IdEmpresa, IdSocio, nombre, apPaterno, apMaterno);
            return Colaborador;
        }

        public List<EntEmpleado> BusquedaEmpleadoNombre(int IdEmpresa, int IdEmpleado, string valorBusquedaNo, int valor, int idCentroDeTrabajo)
        {
            List<EntEmpleado> Colaborador = new DatEmpleado().GetBusquedaEmpleadoNombre( IdEmpresa,  IdEmpleado,  valorBusquedaNo,  valor, idCentroDeTrabajo);
            return Colaborador;
        }


        public List<EntEmpleado> BusquedaEmpleadoAmpliadaNombre(int IdEmpresa, string valorBusquedaName, string valorBusquedaNo, int valor)
        {
            List<EntEmpleado> Colaborador = new DatEmpleado().GetBusquedaEmpleadoAmpliadaNombre(IdEmpresa, valorBusquedaName, valorBusquedaNo, valor);
            return Colaborador;
        }

        public string ObtenerCorreoEmpleado(int IdEmpleado)
        {
            string Correo = new DatEmpleado().ObtenerCorreoEmpleado(IdEmpleado);
            return Correo;
        }
        public EntEmpleado ObtenerImagenEmpleado(int IdEmpleado)
        {
           EntEmpleado ImagenEmpleado = new DatEmpleado().GetFotografiaEmpleado(IdEmpleado);
            return ImagenEmpleado;
        }
        public byte[] ObtenerImagenEmpleadoBYte(int IdEmpleado)
        {
            byte[] ImagenEmpleado = new DatEmpleado().GetFotografiaEmpleadoByte(IdEmpleado);
            return ImagenEmpleado;
        }
    }
}
