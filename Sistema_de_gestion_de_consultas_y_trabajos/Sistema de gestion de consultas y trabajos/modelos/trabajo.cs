using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class trabajo
    {
        private consulta IDCONSULTA;
        private sistema IDSISTEMA;
        private equipo RESPONSABLES;
        private int id;
        private int? consulta;
        private int? sistema;
        private string descripcion;
        private string prioridad;
        private string estado;
        private DateTime? fechaInicio;
        private DateTime? fechaFin;
        private DateTime? fechaLimite;

        public int Id { get => id; set => id = value; }
        public int? Consulta { get => consulta; set => consulta = value; }
        public int? Sistema { get => sistema; set => sistema = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public string Prioridad { get => prioridad; set => prioridad = value; }
        public string Estado { get => estado; set => estado = value; }
        public DateTime? FechaInicio { get => fechaInicio; set => fechaInicio = value; }
        public DateTime? FechaFin { get => fechaFin; set => fechaFin = value; }
        public DateTime? FechaLimite { get => fechaLimite; set => fechaLimite = value; }
        public List<int> Responsables { get; set; } = new List<int>();

        public trabajo() { }
        public trabajo(int id, int? consulta, int? sistema, string descripcion, string prioridad, string estado, DateTime? fechaInicio, DateTime? fechaFin, DateTime? fechaLimite)
        {
            Id = id;
            Consulta = consulta;
            Sistema = sistema;
            Descripcion = descripcion;
            Prioridad = prioridad;
            Estado = estado;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
            FechaLimite = fechaLimite;
        }

        public override string ToString()
        {
            return $"[{Id}] Consulta:{Consulta?.ToString() ?? "-"} | {Prioridad} | {Estado}";
        }
    }
}
