using System;
using System.Text.RegularExpressions;
using EjercicioObj.Entidades;
using Negocio;

namespace EJERCICIOSBASICOSDEFABIAN
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion = 0;
            UsuarioBLL bll = new UsuarioBLL();

            do
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("   SISTEMA DE USUARIOS - FABIAN");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Crear usuario");
                Console.WriteLine("2. Listar usuarios");
                Console.WriteLine("3. Actualizar usuario");
                Console.WriteLine("4. Eliminar usuario");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("❌ Opción inválida");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Crear(bll);
                        break;
                    case 2:
                        Listar(bll);
                        break;
                    case 3:
                        Actualizar(bll);
                        break;
                    case 4:
                        Eliminar(bll);
                        break;
                    case 5:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("❌ Opción inválida");
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 5);
        }

        // ================= MÉTODOS CRUD =================

        static void Crear(UsuarioBLL bll)
        {
            Usuario u = new Usuario();

            u.Nombre = LeerSoloLetras("Nombre");
            u.Apellido = LeerSoloLetras("Apellido");
            u.Ciudad = LeerSoloLetras("Ciudad");
            u.Telefono = LeerSoloNumeros("Teléfono");
            u.Correo = LeerCorreo("Correo");
            u.FechaNacimiento = LeerFecha("Fecha de Nacimiento (yyyy-MM-dd)");
            u.Estado = LeerEstado("Estado");

            bll.CrearUsuario(u);
            Console.WriteLine("✅ Usuario creado correctamente");
        }

        static void Listar(UsuarioBLL bll)
        {
            var lista = bll.ListarUsuarios();

            Console.WriteLine("\nID | Nombre | Apellido | Ciudad | Teléfono | Correo | FechaNacimiento | Estado");
            Console.WriteLine("--------------------------------------------------------------------------");

            foreach (var u in lista)
            {
                Console.WriteLine($"{u.Id} | {u.Nombre} | {u.Apellido} | {u.Ciudad} | {u.Telefono} | {u.Correo} | {u.FechaNacimiento:yyyy-MM-dd} | {(u.Estado ? "Activo" : "Inactivo")}");
            }
        }

        static void Actualizar(UsuarioBLL bll)
        {
            Usuario u = new Usuario();

            u.Id = LeerEntero("ID del usuario a actualizar");
            u.Nombre = LeerSoloLetras("Nuevo Nombre");
            u.Apellido = LeerSoloLetras("Nuevo Apellido");
            u.Ciudad = LeerSoloLetras("Nueva Ciudad");
            u.Telefono = LeerSoloNumeros("Nuevo Teléfono");
            u.Correo = LeerCorreo("Nuevo Correo");
            u.FechaNacimiento = LeerFecha("Fecha de Nacimiento (yyyy-MM-dd)");
            u.Estado = LeerEstado("Nuevo Estado");

            bll.ActualizarUsuario(u);
            Console.WriteLine("✏️ Usuario actualizado correctamente");
        }

        static void Eliminar(UsuarioBLL bll)
        {
            int id = LeerEntero("ID del usuario a eliminar");
            bll.EliminarUsuario(id);
            Console.WriteLine("🗑️ Usuario eliminado correctamente");
        }

        // ================= VALIDACIONES =================

        static string LeerSoloLetras(string campo)
        {
            while (true)
            {
                Console.Write($"{campo}: ");
                string valor = Console.ReadLine();

                if (Regex.IsMatch(valor, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
                    return valor;

                Console.WriteLine("❌ Solo se permiten letras");
            }
        }

        static string LeerSoloNumeros(string campo)
        {
            while (true)
            {
                Console.Write($"{campo}: ");
                string valor = Console.ReadLine();

                if (Regex.IsMatch(valor, @"^\d+$"))
                    return valor;

                Console.WriteLine("❌ Solo se permiten números");
            }
        }

        static int LeerEntero(string campo)
        {
            while (true)
            {
                Console.Write($"{campo}: ");
                if (int.TryParse(Console.ReadLine(), out int numero))
                    return numero;

                Console.WriteLine("❌ Ingrese un número válido");
            }
        }

        static string LeerCorreo(string campo)
        {
            while (true)
            {
                Console.Write($"{campo}: ");
                string correo = Console.ReadLine();

                if (Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    return correo;

                Console.WriteLine("❌ Correo no válido");
            }
        }

        static bool LeerEstado(string campo)
        {
            while (true)
            {
                Console.WriteLine($"{campo}:");
                Console.WriteLine("1. Activo");
                Console.WriteLine("2. Inactivo");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                if (opcion == "1") return true;
                if (opcion == "2") return false;

                Console.WriteLine("❌ Solo 1 o 2");
            }
        }

        static DateTime LeerFecha(string campo)
        {
            while (true)
            {
                Console.Write($"{campo}: ");
                string valor = Console.ReadLine();

                if (DateTime.TryParse(valor, out DateTime fecha))
                    return fecha;

                Console.WriteLine("❌ Fecha inválida. Use formato yyyy-MM-dd");
            }
        }
    }
}















