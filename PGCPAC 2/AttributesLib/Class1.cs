namespace AttributesLib
{
    public class Table: Attribute
    {
        public string Name { get; set; }
    }

    public class Column: Attribute
    {
        public string ColumnName { get; set; }
        public string ColumnType { get; set; }
    }
}
