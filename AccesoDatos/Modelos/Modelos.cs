using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccesoDatos.Modelos
{
    [Table("modelos")]
    public partial class Modelos
    {
        public Modelos()
        {
            Vehiculos = new HashSet<Vehiculos>();
        }

        [Key]
        [Column("id_modelo")]
        public short IdModelo { get; set; }

        [Column("id_marca")]
        public short IdMarca { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; }

        [ForeignKey("IdMarca")]
        public virtual Marcas IdMarcaNavigation { get; set; }

        public virtual ICollection<Vehiculos> Vehiculos { get; set; }
    }
}
