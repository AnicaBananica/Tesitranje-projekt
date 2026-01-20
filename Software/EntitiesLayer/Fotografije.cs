namespace EntitiesLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Fotografije")]
    public partial class Fotografije
    {
        [Key]
        public int Foto_id { get; set; }

        [Required]
        [StringLength(255)]
        public string URL { get; set; }

        [Column(TypeName = "date")]
        public DateTime Datum_upload { get; set; }

        public int Dogadaj_id { get; set; }

        public virtual Dogadaj Dogadaj { get; set; }
    }
}
