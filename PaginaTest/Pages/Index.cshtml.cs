using Microsoft.AspNetCore.Mvc.RazorPages;
using Negocio;
using EjercicioObj.Entidades;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace PAGINA_TEST.Pages
{
    public class IndexModel : PageModel
    {
        public List<Usuario> Usuarios { get; set; }

        UsuarioBLL bll = new UsuarioBLL();

        //public void OnGet()
        //{
        //    Usuarios = bll.ListarUsuarios();
        //}
        public IActionResult OnGet()
        {
            return RedirectToPage("/CrearUsuario");
        }
    }
}
