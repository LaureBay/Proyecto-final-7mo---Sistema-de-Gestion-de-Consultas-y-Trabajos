using Sistema_de_gestion_de_consultas_y_trabajos.modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.controladores
{
    internal class controlConsulta
    {
        modeloConsulta modelo = new modeloConsulta();

        public List<consulta> listar()
            => modelo.listar();

        public int agregar(consulta c)
            => modelo.agregar(c);

        public bool editar(consulta c)
            => modelo.editar(c);
    }
}
