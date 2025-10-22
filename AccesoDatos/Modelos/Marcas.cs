using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccesoDatos.Modelos
{
    [Table("marcas")]
    public partial class Marcas
    {
        public Marcas()
        {
            Modelos = new HashSet<Modelos>();
        }

        [Key]
        [Column("id_marca")]
        public short IdMarca { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; }

        public virtual ICollection<Modelos> Modelos { get; set; }
    }
}
