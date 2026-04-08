using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class persona
    {
        private puesto PUESTO;
        private int id;
        private int? dni;
        private string nombre;
        private string apellido;
        private string telefono;
        private string mail;
        private int idPuesto;

        public persona() { }

        public persona(int doc, string nm, string ap, string tel, string correo)
        {
            dni= doc;
            nombre = nm;
            apellido = ap;
            telefono = tel;
            mail = correo;
        }
        public int Id
        {
            get => id;
            set => id = value;
        }
        public int? Dni
        {
            get => dni;
            set => dni = value;
        }
        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }
        public string Apellido
        {
            get => apellido;
            set => apellido = value;
        }
        public string Telefono
        {
            get => telefono;
            set => telefono = value;
        }
        public string Mail
        {
            get => mail;
            set => mail = value;
        }
        public int IdPuesto 
        {
            get => idPuesto; 
            set => idPuesto = value;
        }
        public string NombreCompleto
        {
            get { return Nombre + " " + Apellido; }
        }
    }
}
