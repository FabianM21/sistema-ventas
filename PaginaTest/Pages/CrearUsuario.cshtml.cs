using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Negocio;
using EjercicioObj.Entidades;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;

namespace PAGINA_TEST.Pages
{
    public class CrearUsuarioModel : PageModel
    {
        UsuarioBLL bll = new UsuarioBLL();

        [BindProperty]
        public Usuario Usuario { get; set; }

        [BindProperty]
        public IFormFile Foto { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // 📸 SUBIR FOTO
            if (Foto != null)
            {
                string carpeta = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images"
                );

                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                string nombreArchivo = Guid.NewGuid().ToString()
                                     + Path.GetExtension(Foto.FileName);

                string ruta = Path.Combine(carpeta, nombreArchivo);

                using (var stream = new FileStream(ruta, FileMode.Create))
                {
                    Foto.CopyTo(stream);
                }

                Usuario.Foto = nombreArchivo;
            }

            // 💾 GUARDAR USUARIO
            bll.CrearUsuario(Usuario);

            // ✅ MENSAJE
            TempData["Mensaje"] = "✅ Usuario registrado satisfactoriamente";

            // 🔁 REDIRECCIÓN (ESTO ES CLAVE)
            return RedirectToPage();
        }
    }
}
