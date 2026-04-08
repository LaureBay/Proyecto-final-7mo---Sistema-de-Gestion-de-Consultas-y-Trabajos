using Sistema_de_gestion_de_consultas_y_trabajos.modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.controladores
{
    internal class controlPuesto
    {
        modeloPuesto m = new modeloPuesto();

        public List<puesto> listarPuestos()
        {
            return m.listar();
        }

        public bool agregar(string titulo)
        {
            if (string.IsNullOrEmpty(titulo))
            {
                return false;
            }
            else
            {
                m.agregar(new puesto(titulo));
                return true;
            }
        }
        public bool editar(int id, string titulo)
        {
            if (string.IsNullOrEmpty(titulo))
            {
                return false;
            }
            else
            {
                m.editar(new puesto { Id = id, Titulo = titulo });
                return true;
            }
        }
        public void eliminar(int id)
        {
            m.eliminar(id);
        }
    }
}
