using Example2;
using Net.Event;
using Net.Helper;
using Net.Share;
using Net.System;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExampleServer
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            button1_Click(null, null);
        }

        private Service server;
        private bool run;

        private void button1_Click(object sender, EventArgs e)
        {
            if (run)
            {
                button1.Text = "启动";
                server?.Close();
                run = false;
                NDebug.RemoveDebug();
                return;
            }
            NDebug.BindDebug(new FormDebug(listBox1));
            int port = int.Parse(textBox2.Text);//设置端口
            server = new Service();//创建服务器对象
            server.Config.OnlineLimit = 24000;//服务器最大运行2500人连接
            server.Config.LineUp = 24000;
            server.Config.MaxThread = 10; //增加并发线程
            server.Config.RTO = 50;
            server.Config.MTU = 1300;
            server.Config.MTPS = 2048;
            server.OnNetworkDataTraffic += (df) => //当统计网络性能,数据传输量
            {
                toolStripStatusLabel1.Text = $"{df.SpecifyFormat(true, $"登录:{server.OnlinePlayers} 未登录:{server.OnlineUnPlayers}")}";
            };
            server.AddAdapter(new Net.Adapter.SerializeAdapter3());
            server.AddAdapter(new Net.Adapter.CallSiteRpcAdapter());
            //server.Scheme = "wss";
            //server.SslProtocols = System.Security.Authentication.SslProtocols.Tls;
            server.Run((ushort)port);//启动
            run = true;
            button1.Text = "关闭";
            Example2DB.I.Config.DataSource = $"{AppDomain.CurrentDomain.BaseDirectory}\\..\\Data\\example2.db";
            Example2DB.I.InitTablesId();
            Example2DB.I.Start();//每秒检查有没有数据需要往mysql数据库更新
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Example2DB.I.WaitBatchWorker();
            Example2DB.I.Stop();
            server?.Close();
            Process.GetCurrentProcess().Kill();
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
                return;
            var item = listBox1.SelectedItem;
            if (item == null)
                return;
            MessageBox.Show(item.ToString());
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 1)
            {
                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("PlayerID", "玩家标识");
                dataGridView1.Columns.Add("Name", "玩家名称");
                dataGridView1.Columns.Add("RemotePoint", "玩家IP");
                dataGridView1.Columns.Add("SceneName", "当前场景");
                dataGridView1.Columns.Add("UserID", "玩家UID");
                dataGridView1.Columns.Add("Login", "是否登录");
                dataGridView1.Columns.Add("isDispose", "是否释放");
                dataGridView1.Columns.Add("Connected", "是否连接");
                dataGridView1.Columns.Add("QueueUpNo", "玩家排队");
                dataGridView1.Columns.Add("ConnectTime", "连接时间");
                dataGridView1.Columns.Add("BytesReceived", "接收总量");
                foreach (var client in server.Clients.Values)
                {
                    dataGridView1.Rows.Add(client.PlayerId, client.Name, client.RemotePoint.ToString(),
                        client.SceneName, client.UserId.ToString(), client.IsLogin.ToString(), client.IsDispose.ToString(),
                        client.Connected.ToString(), client.QueueUpNo.ToString(),
                        client.ConnectTime.ToString("f"), ByteHelper.ToString(client.BytesReceived));
                }
            }
        }
    }
}
