using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace _03DemoEF
{
    [Table("Employee")]
    public class Emp
    {
        [Column("No")]
        [Key]
        public int No { get; set; }

        [Column("Name")]
        [StringLength(50)]
        public string Name { get; set; }

        [Column("Address")]
        [StringLength(100)]
        public string Address { get; set; }
    }


    [Table("Trainer")]
    public class Trainer
    {
        [Key]
        [Column("TrainerID")]
        public int TrainerID { get; set; }

        [Column("TrainerName")]
        [StringLength(50)]
        public string TrainerName { get; set; }

        public List<Subject> Subjects { get; set; }
    }

    [Table("Subject")]
    public class Subject
    {
        [Key]
        [Column("SubjectID")]
        public int SubjectID { get; set; }

        [Column("SubjectName")]
        [StringLength(50)]
        public string SubjectName { get; set; }

        public List<Trainer> Trainers { get; set; }

    }

    public class SBDBContext: DbContext
    {

      //  public DbSet<Emp> emps { get; set; }

        public DbSet<Trainer> Trainers { get; set; }

        public DbSet<Subject> Subjects { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=SBDB;Integrated Security=True");
        }
    }
}




