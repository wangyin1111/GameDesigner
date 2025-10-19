using System.Data;
using Net.Share;
using Net.Table;

public partial class UIDataConfig : IEntityDataConfig
{
    public int ID { get; set; }

    /// <summary>UI名称</summary>
    public System.String Name { get; set; }

    /// <summary>是否导航</summary>
    public System.Boolean Navigation { get; set; }

    /// <summary>UI层级</summary>
    public System.Int32 Level { get; set; }

    /// <summary>资源路径</summary>
    public System.String Path { get; set; }



    public object this[int index]
    {
        get
        {
            switch (index)
            {
                case 0: return Name;
                case 1: return Navigation;
                case 2: return Level;
                case 3: return Path;

                default: return null;
            }
        }
        set
        {
            switch (index)
            {
                case 0: Name = (System.String)value; break;
                case 1: Navigation = (System.Boolean)value; break;
                case 2: Level = (System.Int32)value; break;
                case 3: Path = (System.String)value; break;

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
                case "Navigation": return Navigation;
                case "Level": return Level;
                case "Path": return Path;

                default: return null;
            }
        }
        set
        {
            switch (columnName)
            {
                case "Name": Name = (System.String)value; break;
                case "Navigation": Navigation = (System.Boolean)value; break;
                case "Level": Level = (System.Int32)value; break;
                case "Path": Path = (System.String)value; break;

            }
        }
    }

    public void Init(DataRow row)
    {
        ID = ObjectConverter.AsInt(row["ID"]);
        Name = TypeSolver<System.String>.Solver.As(row["Name"]);
        Navigation = TypeSolver<System.Boolean>.Solver.As(row["Navigation"]);
        Level = TypeSolver<System.Int32>.Solver.As(row["Level"]);
        Path = TypeSolver<System.String>.Solver.As(row["Path"]);

    }
}