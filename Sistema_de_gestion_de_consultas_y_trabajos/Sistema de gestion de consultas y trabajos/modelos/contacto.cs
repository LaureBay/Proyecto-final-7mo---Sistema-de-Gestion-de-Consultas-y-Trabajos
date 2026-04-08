using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class contacto : persona
    {
        private bool activo;
        private string tituloPuesto;
        public contacto() { }
        public contacto(bool act)
        {
            activo = act;
        }
        public bool Activo
        {
            get => activo;
            set => activo = value;
        }
        public string TituloPuesto
        {
            get => tituloPuesto;
            set => tituloPuesto = value;
        }

        public override string ToString()
        {
            return Nombre + " " + Apellido + " - DNI: " + (Dni.HasValue ? Dni.ToString() : "Sin DNI") + " - Tel: " + Telefono + " - Mail: " + Mail + " - Puesto: " + TituloPuesto;
        }
    }
}
