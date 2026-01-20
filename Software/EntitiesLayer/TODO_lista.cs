namespace EntitiesLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TODO_lista
    {
        [Key]
        public int todo_ID { get; set; }

        [Required]
        [StringLength(255)]
        public string Naziv { get; set; }

        [Column(TypeName = "date")]
        public DateTime Rok { get; set; }

        [StringLength(255)]
        public string Status { get; set; }

        public int Dogadaj_id { get; set; }

        public virtual Dogadaj Dogadaj { get; set; }
    }
}
