using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace EntitiesLayer
{
    public partial class PlanitModel : DbContext
    {
        public PlanitModel()
            : base("name=PlanitModel")
        {
        }

        public virtual DbSet<Dogadaj> Dogadajs { get; set; }
        public virtual DbSet<Fotografije> Fotografijes { get; set; }
        public virtual DbSet<Organizator> Organizators { get; set; }
        public virtual DbSet<Osvrt> Osvrts { get; set; }
        public virtual DbSet<TODO_lista> TODO_lista { get; set; }
        public virtual DbSet<Zaduzenje> Zaduzenjes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Dogadaj>()
                .Property(e => e.Naziv)
                .IsUnicode(false);

            modelBuilder.Entity<Dogadaj>()
                .Property(e => e.Kategorija)
                .IsUnicode(false);

            modelBuilder.Entity<Dogadaj>()
                .Property(e => e.Lokacija)
                .IsUnicode(false);

            modelBuilder.Entity<Fotografije>()
                .Property(e => e.URL)
                .IsUnicode(false);

            modelBuilder.Entity<Organizator>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<Organizator>()
                .Property(e => e.Korisnicko_ime)
                .IsUnicode(false);

            modelBuilder.Entity<Organizator>()
                .Property(e => e.Lozinka)
                .IsUnicode(false);

            modelBuilder.Entity<Osvrt>()
                .Property(e => e.Opis)
                .IsUnicode(false);

            modelBuilder.Entity<TODO_lista>()
                .Property(e => e.Naziv)
                .IsUnicode(false);

            modelBuilder.Entity<TODO_lista>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<Zaduzenje>()
                .Property(e => e.Opis)
                .IsUnicode(false);

            modelBuilder.Entity<Zaduzenje>()
                .Property(e => e.Odgovorna_osoba)
                .IsUnicode(false);
        }
    }
}
