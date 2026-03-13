using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;

namespace com.inssoftmx.Business
{
    public class BusAccesos : BusAbstracta
    {
        public List<EntAccesoModulosRol> ObtenerModulosMenu(int IdRol)
        {
            List<EntAccesoModulosRol> LstAccesoModulos = new DatAccesos().GetListModulosMenu(IdRol);
            return LstAccesoModulos;
        }

        public string ObtenerNombreModuloPorId(int IdModulo)
        {
            string NombreModulo = new DatAccesos().GetNombreModuloPorId(IdModulo);
            return NombreModulo;
        }

        public List<EntAccesoSubModulosRol> ObtenerSubModulos(string NombreModulo, int IdRol)
        {
            int IdModulo = ObtenerIdModuloPorNombre(NombreModulo);
            List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = ObtenerSubModulos(IdModulo, IdRol);
            return LstAccesoSubModulosRol;
        }

        public List<EntAccesoSubModulosRol> ObtenerSubModulos(int IdModulo, int IdRol)
        {
            List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = new DatAccesos().GetListAccesoSubModulos(IdModulo, IdRol);
            return LstAccesoSubModulosRol;
        }

        public int ObtenerIdModuloPorNombre(string NombreModulo)
        {
            int IdModulo = new DatAccesos().GetIdModulo(NombreModulo);
            return IdModulo;
        }

        public int ObtenerIdModuloPorIdSubModulo(int IdSubModulo)
        {
            int IdModulo = new DatAccesos().GetIdModuloPorIdSubModulo(IdSubModulo);
            return IdModulo;
        }

        public List<EntAccesoOperacionesRol> ObtenerOperaciones(string NombreSubModulo, int IdRol)
        {
            int IdSubModulo = ObtenerIdSubModuloPorNombre(NombreSubModulo);
            List<EntAccesoOperacionesRol> LstAccesoOperacionesRol = ObtenerOperaciones(IdSubModulo, IdRol);
            return LstAccesoOperacionesRol;
        }

        public List<EntAccesoOperacionesRol> ObtenerOperaciones(int IdSubModulo, int IdRol)
        {
            List<EntAccesoOperacionesRol> LstAccesoOperacionesRol = new DatAccesos().GetListAccesoOperaciones(IdSubModulo, IdRol);
            return LstAccesoOperacionesRol;
        }

        public int ObtenerIdSubModuloPorNombre(string NombreSubModulo)
        {
            int IdSubModulo = new DatAccesos().GetIdSubModulo(NombreSubModulo);
            return IdSubModulo;
        }

        public string ObtenerUrlSubModulo(int IdSubModulo)
        {
            string URL = new DatAccesos().ObtenerUrlSubModulo(IdSubModulo);
            return URL;
        }

        public List<EntAccesoOperacionesEmpresa> ObtenerPrivilegiosPorEmpresa(string IdEmpresa, string IdSubEmpresa)
        {
            List<EntAccesoOperacionesEmpresa> LstAccesoOperacionesEmpresa = new List<EntAccesoOperacionesEmpresa>();
            if (string.IsNullOrEmpty(IdSubEmpresa))
            {
                LstAccesoOperacionesEmpresa = new DatAccesos().GetPrivilegiosPorEmpresa(Convert.ToInt32(IdEmpresa));
            }
            else
            {
                LstAccesoOperacionesEmpresa = new DatAccesos().GetPrivilegiosPorEmpresa(Convert.ToInt32(IdSubEmpresa));
            }
            return LstAccesoOperacionesEmpresa;
        }

        public void AgregarAccesosPorRol(EntRoles Rol, List<EntAccesoModulosRol> LstAccesoModulosRol,
            List<EntAccesoSubModulosRol> LstAccesoSubModulosRol, List<EntAccesoOperacionesRol> LstAccesoOperacionesRol)
        {
            int IdRol = AgregarRol(Rol);
            if (LstAccesoModulosRol.Count > 0)
            {
                AgregarModulosPorRol(LstAccesoModulosRol, IdRol);
            }
            
            if (LstAccesoSubModulosRol.Count > 0)
            {
                AgregarSubModulosPorRol(LstAccesoSubModulosRol, IdRol);
            }
            
            if (LstAccesoOperacionesRol.Count > 0)
            {
                AgregarOperacionesPorRol(LstAccesoOperacionesRol, IdRol);
            }
        }

        private void AgregarModulosPorRol(List<EntAccesoModulosRol> LstAccesoModulosPorRol, int IdRol)
        {
            int LineasAfectadasModulos = new DatAccesos().AgregarAccesosModulosPorRol(LstAccesoModulosPorRol, IdRol);
            if (LineasAfectadasModulos != LstAccesoModulosPorRol.Count)
            {
                throw new ApplicationException("Ocurrió un error al agregar los módulos");
            }
        }

        private void AgregarSubModulosPorRol(List<EntAccesoSubModulosRol> LstAccesoSubModulosPorRol, int IdRol)
        {
            int LineasAfectadasSubModulos = new DatAccesos().AgregarAccesosSubModulosPorRol(LstAccesoSubModulosPorRol, IdRol);
            if (LineasAfectadasSubModulos != LstAccesoSubModulosPorRol.Count)
            {
                throw new ApplicationException("Ocurrió un error al agregar los submódulos");
            }
        }

        private void AgregarOperacionesPorRol(List<EntAccesoOperacionesRol> LstAccesoOperacionesPorRol, int IdRol)
        {
            int LineasAfectadasOperaciones = new DatAccesos().AgregarAccesosOperacionesPorRol(LstAccesoOperacionesPorRol, IdRol);
            if (LineasAfectadasOperaciones != LstAccesoOperacionesPorRol.Count)
            {
                throw new ApplicationException("Ocurrió un error al agregar las operaciones");
            }
        }

        private int AgregarRol(EntRoles Rol)
        {
            if (!string.IsNullOrEmpty(Rol.DescRol))
            {
                bool Existe = new DatAccesos().VerificarRolExistente(Rol);
                int IdRol = 0;
                if (!Existe)
                {
                    IdRol = new DatAccesos().AgregarRol(Rol);
                }
                else
                {
                    throw new ApplicationException("El rol ya existe, favor de verificar");
                }
                return IdRol;
            }
            else
            {
                throw new ApplicationException("El nombre del rol es obligatorio");
            }
        }

        public List<EntAccesoOperacionesRol> ObtenerPrivilegiosPorRol(int IdRol)
        {
            List<EntAccesoOperacionesRol> LstAccesoOperacionesRol = new DatAccesos().GetPrivilegiosPorRol(IdRol);
            return LstAccesoOperacionesRol;
        }

        public List<EntAccesoModulosRol> ObtenerAccesosModulosPorRol(int IdRol)
        {
            List<EntAccesoModulosRol> LstAccesoModulosRol = new DatAccesos().GetPrivilegiosModulosPorRol(IdRol);
            return LstAccesoModulosRol;
        }

        public List<EntAccesoSubModulosRol> ObtenerAccesosSubModulosPorRol(int IdRol)
        {
            List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = new DatAccesos().GetPrivilegiosSubModulosPorRol(IdRol);
            return LstAccesoSubModulosRol;
        }

        public void ActualizarAccesosPorRol(EntRoles Rol, List<EntAccesoModulosRol> LstAccesosModulosRol, List<EntAccesoSubModulosRol> LstAccesosSubModulosRol, 
            List<EntAccesoOperacionesRol> LstAccesosOperacionesRol)
        {
            ActualizarRol(Rol);

            if (LstAccesosModulosRol.Count > 0)
            {
                int ModulosExistentes = new DatAccesos().VerificarModulosExistentesPorRol(Rol);
                if (ModulosExistentes == LstAccesosModulosRol.Count)
                {
                    ActualizarModulosPorRol(LstAccesosModulosRol, Rol);
                }
                else
                {
                    int LineasEliminadas = new DatAccesos().EliminarModulosExistentesPorRol(Rol);
                    AgregarModulosPorRol(LstAccesosModulosRol, Rol.IdRol);
                }
            }

            if (LstAccesosSubModulosRol.Count > 0)
            {
                int SubModulosExistentes = new DatAccesos().VerificarSubModulosExistentesPorRol(Rol);
                if (SubModulosExistentes == LstAccesosSubModulosRol.Count)
                {
                    ActualizarSubModulosPorRol(LstAccesosSubModulosRol, Rol);
                }
                else
                {
                    int LineasEliminadas = new DatAccesos().EliminarSubModulosExistentesPorRol(Rol);
                    AgregarSubModulosPorRol(LstAccesosSubModulosRol, Rol.IdRol);
                }                
            }

            if (LstAccesosOperacionesRol.Count > 0)
            {
                int OperacionesExistentes = new DatAccesos().VerificarOperacionesExistentesPorRol(Rol);
                if (OperacionesExistentes == LstAccesosOperacionesRol.Count)
                {
                    ActualizarOperacionesPorRol(LstAccesosOperacionesRol, Rol);
                }
                else
                {
                    int LineasEliminadas = new DatAccesos().EliminarOperacionesExistentesPorRol(Rol);
                    AgregarOperacionesPorRol(LstAccesosOperacionesRol, Rol.IdRol);
                }
            }
        }

        public void ActualizarRol(EntRoles Rol)
        {
            int LineasAfectadas = new DatAccesos().ActualizarRol(Rol);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un error al actualizar el rol");
            }
        }


        private void ActualizarModulosPorRol(List<EntAccesoModulosRol> LstAccesoModulosPorRol, EntRoles Rol)
        {
            int LineasAfectadasModulos = new DatAccesos().ActualizarAccesosModulosPorRol(LstAccesoModulosPorRol, Rol);
            if (LineasAfectadasModulos != LstAccesoModulosPorRol.Count)
            {
                throw new ApplicationException("Ocurrió un error al actualizar los módulos");
            }
        }

        private void ActualizarSubModulosPorRol(List<EntAccesoSubModulosRol> LstAccesoSubModulosPorRol, EntRoles Rol)
        {
            int LineasAfectadasSubModulos = new DatAccesos().ActualizarAccesosSubModulosPorRol(LstAccesoSubModulosPorRol, Rol);
            if (LineasAfectadasSubModulos != LstAccesoSubModulosPorRol.Count)
            {
                throw new ApplicationException("Ocurrió un error al actualizar los submódulos");
            }
        }

        private void ActualizarOperacionesPorRol(List<EntAccesoOperacionesRol> LstAccesoOperacionesPorRol, EntRoles Rol)
        {
            int LineasAfectadasOperaciones = new DatAccesos().ActualizarAccesosOperacionesPorRol(LstAccesoOperacionesPorRol, Rol);
            if (LineasAfectadasOperaciones != LstAccesoOperacionesPorRol.Count)
            {
                throw new ApplicationException("Ocurrió un error al actualizar las operaciones");
            }
        }

        public EntSubModulos ObtenerModulosPorUrl(string Url, int idRol, string accion)
        {
            return new DatAccesos().GetModuloPorUrl(Url, idRol, accion);
        }
    }
}
