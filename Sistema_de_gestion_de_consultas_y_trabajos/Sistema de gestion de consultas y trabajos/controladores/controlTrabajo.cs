using Sistema_de_gestion_de_consultas_y_trabajos.modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.controladores
{
    internal class controlTrabajo
    {
        modeloTrabajo modelo = new modeloTrabajo();

        public List<trabajo> listar()
            => modelo.listar();

        public int agregar(trabajo t, List<int> responsables)
            => modelo.agregar(t, responsables);

        public bool editar(trabajo t, List<int> responsables)
            => modelo.editar(t, responsables);

        public List<int> listarResponsables(int idTrabajo)
        => modelo.listarResponsables(idTrabajo);

        public List<consulta> listarConsultasParaTrabajo()
        {
            return modelo.listarConsultasParaTrabajo();
        }
    }
}
