namespace EntitiesLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Osvrt")]
    public partial class Osvrt
    {
        [Key]
        public int ID_osvrta { get; set; }

        [StringLength(255)]
        public string Opis { get; set; }

        public int Dogadaj_id { get; set; }

        public virtual Dogadaj Dogadaj { get; set; }
    }
}
