using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sistema_de_gestion_de_consultas_y_trabajos.modelos;

namespace Sistema_de_gestion_de_consultas_y_trabajos.controladores
{
    internal class controlContacto
    {
        modeloContacto modelo = new modeloContacto();

        public List<contacto> listar()
        {
            return modelo.listar();
        }

        public bool agregar(contacto c)
        {
            if (string.IsNullOrWhiteSpace(c.Nombre) || string.IsNullOrWhiteSpace(c.Apellido))
                return false;

            return modelo.agregar(c);
        }

        public bool editar(contacto c)
        {
            if (string.IsNullOrWhiteSpace(c.Nombre) || string.IsNullOrWhiteSpace(c.Apellido))
                return false;

            return modelo.editar(c);
        }
    }
}
