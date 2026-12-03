using AttributesLib;

namespace POCO
{
    [Table(Name="Employee")]
    public class Emp
    {
        [Column(ColumnName ="No", ColumnType="int")]
        public int No { get; set; }

        [Column(ColumnName = "Name", ColumnType = "varchar(50)")]
        public string Name { get; set; }

        [Column(ColumnName = "Address", ColumnType = "varchar(50)")]
        public string Address { get; set; }
    }


    [Table(Name = "Department")]
    public class Dept
    {
        [Column(ColumnName = "DNo", ColumnType = "int")]
        public int DNo { get; set; }

        [Column(ColumnName = "DName", ColumnType = "varchar(50)")]
        public string DName { get; set; }
    }
}
