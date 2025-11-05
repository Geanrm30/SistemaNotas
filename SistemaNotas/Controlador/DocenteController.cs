using SistemaNotas.Modelos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SistemaNotas.Controlador
{
    public class DocenteController
    {
        private List<Docente> listado = new List<Docente>();

        // 🔹 Ruta del archivo JSON (se guarda en Mis Documentos)
        private readonly string rutaArchivo = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "docentes.json");

        // 🔹 Constructor: carga los datos al iniciar
        public DocenteController()
        {
            CargarDesdeArchivo();
        }

        // 🔹 Agregar un nuevo docente y guardar en JSON
        public bool Agregar(string cif, string nombres, string apellidos, DateTime fechaNac, string titulo)
        {
            bool resultado = false;
            try
            {
                Docente docente = new Docente
                {
                    Cif = cif,
                    Nombres = nombres,
                    Apellidos = apellidos,
                    FechaNac = fechaNac,
                    Titulo = titulo
                };

                listado.Add(docente);
                GuardarEnArchivo(); // ✅ Guarda en JSON
                resultado = true;
            }
            catch (Exception)
            {
                resultado = false;
            }
            return resultado;
        }

        // 🔹 Retorna todos los docentes
        public List<Docente> GetDocentes()
        {
            return listado;
        }

        // 🔹 Guarda los datos de la lista en un archivo JSON
        private void GuardarEnArchivo()
        {
            try
            {
                string json = JsonSerializer.Serialize(listado, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(rutaArchivo, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar el archivo: {ex.Message}");
            }
        }

        // 🔹 Carga los datos del archivo JSON (si existe)
        private void CargarDesdeArchivo()
        {
            try
            {
                if (File.Exists(rutaArchivo))
                {
                    string json = File.ReadAllText(rutaArchivo);
                    listado = JsonSerializer.Deserialize<List<Docente>>(json) ?? new List<Docente>();
                }
                else
                {
                    listado = new List<Docente>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar el archivo: {ex.Message}");
                listado = new List<Docente>();
            }
        }
    }
}
