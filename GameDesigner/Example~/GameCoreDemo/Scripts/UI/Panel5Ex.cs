//项目需要用到UTF8编码进行保存, 默认情况下是中文编码(GB2312), 如果更新MVC后发现脚本的中文乱码则需要处理一下
//以下是设置UTF8编码的Url:方法二 安装插件
//url:https://blog.csdn.net/hfy1237/article/details/129858976
using GameCore;

public partial class Panel5
{
    private void Start()
    {
        InitListener();
    }

    public void InitListener()
    {
        btnHome.onClick.AddListener(OnbtnHomeClick);
        btn.onClick.AddListener(OnbtnClick);
        btn1.onClick.AddListener(Onbtn1Click);
    }

    private void OnbtnClick()
    {
        Panel3.Show(null, UIMode.HideCurrUI);
    }
    private void Onbtn1Click()
    {
        Hide();
    }
    private void OnbtnHomeClick()
    {
        Global.UI.CloseFormAll();
        Panel1.Show(null, UIMode.None);
    }
}
