using System.Collections.Generic;
using Datos;
using EjercicioObj.Entidades;

namespace Negocio
{
    public class UsuarioBLL
    {
        private UsuarioDal dal = new UsuarioDal();

        public void CrearUsuario(Usuario u)
        {
            dal.CrearUsuario(u);
        }

        public List<Usuario> ListarUsuarios()
        {
            return dal.ListarUsuarios();
        }

        public void ActualizarUsuario(Usuario u)
        {
            dal.ActualizarUsuario(u);
        }

        public void EliminarUsuario(int id)
        {
            dal.EliminarUsuario(id);
        }
    }
}



