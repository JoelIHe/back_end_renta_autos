using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class Clientes
    {
        public Clientes()
        {
            Reservas = new HashSet<Reservas>();
        }

        [Key]
        public long IdCliente { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string DocumentoTipo { get; set; }
        public string DocumentoNumero { get; set; }
        public DateTime FechaRegistro { get; set; }

        public virtual ICollection<Reservas> Reservas { get; set; }
    }
}
