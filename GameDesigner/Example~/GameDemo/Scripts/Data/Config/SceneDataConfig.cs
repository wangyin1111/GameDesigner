using System.Data;
using Net.Share;
using Net.Table;

public partial class SceneDataConfig : IEntityDataConfig
{
    public int ID { get; set; }

    /// <summary>场景名称</summary>
    public System.String Name { get; set; }

    /// <summary>场景索引</summary>
    public System.Int32 Index { get; set; }

    /// <summary>场景路径</summary>
    public System.String Path { get; set; }



    public object this[int index]
    {
        get
        {
            switch (index)
            {
                case 0: return Name;
                case 1: return Index;
                case 2: return Path;

                default: return null;
            }
        }
        set
        {
            switch (index)
            {
                case 0: Name = (System.String)value; break;
                case 1: Index = (System.Int32)value; break;
                case 2: Path = (System.String)value; break;

            }
        }
    }

    public object this[string columnName] 
    {
        get
        {
            switch (columnName)
            {
                case "Name": return Name;
                case "Index": return Index;
                case "Path": return Path;

                default: return null;
            }
        }
        set
        {
            switch (columnName)
            {
                case "Name": Name = (System.String)value; break;
                case "Index": Index = (System.Int32)value; break;
                case "Path": Path = (System.String)value; break;

            }
        }
    }

    public void Init(DataRow row)
    {
        ID = ObjectConverter.AsInt(row["ID"]);
        Name = TypeSolver<System.String>.Solver.As(row["Name"]);
        Index = TypeSolver<System.Int32>.Solver.As(row["Index"]);
        Path = TypeSolver<System.String>.Solver.As(row["Path"]);

    }
}