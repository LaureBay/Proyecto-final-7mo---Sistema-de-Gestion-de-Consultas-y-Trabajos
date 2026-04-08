using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class consulta
    {
        private persona EMISOR;
        private equipo RECEPTOR;
        private int id;
        private int emisor;
        private int receptor;
        private string via;
        private DateTime fechaHora;
        private string descripcion;
        private string emisorNombre;
        private string receptorNombre;
        public int Id { get => id; set => id = value; }
        public int Emisor { get => emisor; set => emisor = value; }
        public int Receptor { get => receptor; set => receptor = value; }
        public string Via { get => via; set => via = value; }
        public DateTime FechaHora { get => fechaHora; set => fechaHora = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public string EmisorNombre { get => emisorNombre; set => emisorNombre = value; }
        public string ReceptorNombre { get => receptorNombre; set => receptorNombre = value; }
        public override string ToString()
        {
            return $"[{Id}] {EmisorNombre} → {ReceptorNombre} | {Via} | {FechaHora}";
        }
        public consulta() { }
        public consulta(int id, int emisor, int receptor, string via, DateTime fechaHora, string descripcion)
        {
            Id = id;
            Emisor = emisor;
            Receptor = receptor;
            Via = via;
            FechaHora = fechaHora;
            Descripcion = descripcion;
        }
    }
}
