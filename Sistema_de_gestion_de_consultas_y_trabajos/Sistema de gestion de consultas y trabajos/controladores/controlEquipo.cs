using Sistema_de_gestion_de_consultas_y_trabajos.modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.controladores
{
    internal class controlEquipo
    {
        modeloEquipo modelo = new modeloEquipo();
        public List<equipo> listar()
        {
            return modelo.listar();
        }
        public bool agregar(equipo e)
        {
            if (string.IsNullOrEmpty(e.Nombre) || string.IsNullOrEmpty(e.Apellido))
            {
                return false;
            }
            return modelo.agregar(e);
        }
        public bool editar(equipo e)
        {
            if (string.IsNullOrEmpty(e.Nombre) || string.IsNullOrEmpty(e.Apellido))
            {
                return false;
            }
            return modelo.editar(e);
        }
    }
}
