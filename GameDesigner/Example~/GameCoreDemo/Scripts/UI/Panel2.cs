public partial class Panel2 : GameCore.UIBase<Panel2>
{
    public MVC.View.FieldCollection collect;
    
    public UnityEngine.UI.Button btn { get => collect.Get<UnityEngine.UI.Button>(0); set => collect.Set(0, value); }
    
    public UnityEngine.UI.Button btn1 { get => collect.Get<UnityEngine.UI.Button>(1); set => collect.Set(1, value); }
    
    public UnityEngine.UI.Button btnHome { get => collect.Get<UnityEngine.UI.Button>(2); set => collect.Set(2, value); }

    public void Init(MVC.View.FieldCollection collect)
    {
        this.collect = collect;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        var getComponentMethod = GetType().GetMethod("GetComponent", new System.Type[] { typeof(System.Type) }); //当处于热更新脚本, 不继承MonoBehaviour时处理
        if (getComponentMethod != null)
            collect = getComponentMethod.Invoke(this, new object[] { typeof(MVC.View.FieldCollection) }) as MVC.View.FieldCollection;
    }
#endif
}