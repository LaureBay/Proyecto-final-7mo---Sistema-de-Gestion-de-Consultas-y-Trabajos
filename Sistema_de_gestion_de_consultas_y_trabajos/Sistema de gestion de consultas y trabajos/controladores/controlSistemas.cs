using Sistema_de_gestion_de_consultas_y_trabajos.modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.controladores
{
    internal class controlSistemas
    {
        modeloSistemas m = new modeloSistemas();
        public List<sistema> listarSistemas()
        {
            return m.listar();
        }
        public bool agregar(string titulo, string descripcion, string tipobd, string lenguaje, string ubicacion, bool activo)
        {
            if (string.IsNullOrEmpty(titulo) || string.IsNullOrEmpty(descripcion) || string.IsNullOrEmpty(tipobd) || string.IsNullOrEmpty(lenguaje) || string.IsNullOrEmpty(ubicacion))
            {
                return false;
            }
            else
            {
                m.agregar(new sistema(titulo, descripcion, tipobd, lenguaje, ubicacion, activo));
                return true;
            }
        }
        public bool editar(int id, string titulo, string descripcion, string tipobd, string lenguaje, string ubicacion, bool activo)
        {
            if (string.IsNullOrEmpty(titulo) || string.IsNullOrEmpty(descripcion) || string.IsNullOrEmpty(tipobd) || string.IsNullOrEmpty(lenguaje) || string.IsNullOrEmpty(ubicacion))
            {
                return false;
            }
            else
            {
                m.editar(new sistema { Id = id, Titulo = titulo, Descripcion = descripcion, TipoBd = tipobd, Lenguaje = lenguaje, Ubicacion = ubicacion, Activo = activo });
                return true;
            }
        }
    }
}
