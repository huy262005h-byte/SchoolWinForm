using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace SchoolWinForm.NewFolder1
{
    public partial class SchoolModel : DbContext
    {
        public SchoolModel()
            : base("name=SchoolModel1")
        {
        }

        public virtual DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
