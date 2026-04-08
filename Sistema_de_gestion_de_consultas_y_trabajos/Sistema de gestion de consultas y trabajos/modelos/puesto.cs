using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class puesto
    {
        private int id;
        private string titulo;

        public puesto() { }

        public puesto(string tit)
        {
            Titulo = tit;
        }

        public int Id
        {
            get => id;
            set => id = value;
        }

        public string Titulo
        {
            get => titulo;
            set => titulo = value;
        }
    }
}
