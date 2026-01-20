namespace EntitiesLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Zaduzenje")]
    public partial class Zaduzenje
    {
        [Key]
        public int Zaduzenje_id { get; set; }

        [StringLength(255)]
        public string Opis { get; set; }

        [StringLength(255)]
        public string Odgovorna_osoba { get; set; }

        public int Dogadaj_id { get; set; }

        public virtual Dogadaj Dogadaj { get; set; }
    }
}
