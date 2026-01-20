namespace EntitiesLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Dogadaj")]
    public partial class Dogadaj
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Dogadaj()
        {
            Fotografijes = new HashSet<Fotografije>();
            Osvrts = new HashSet<Osvrt>();
            TODO_lista = new HashSet<TODO_lista>();
            Zaduzenjes = new HashSet<Zaduzenje>();
        }

        [Key]
        public int Dogadaj_id { get; set; }

        [Required]
        [StringLength(255)]
        public string Naziv { get; set; }

        [Column(TypeName = "date")]
        public DateTime Datum { get; set; }

        public DateTime Vrijeme { get; set; }

        [StringLength(255)]
        public string Kategorija { get; set; }

        [StringLength(255)]
        public string Lokacija { get; set; }

        public int Organizator_id { get; set; }

        public virtual Organizator Organizator { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Fotografije> Fotografijes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Osvrt> Osvrts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TODO_lista> TODO_lista { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Zaduzenje> Zaduzenjes { get; set; }
    }
}
