using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Net.Share;
using Net.Event;
#if SERVER
using Net.System;
using Cysharp.Threading.Tasks;
using System.Data.SQLite;
#endif
using BooleanObs = Net.Common.PropertyObserverAuto<bool>;
using ByteObs = Net.Common.PropertyObserverAuto<byte>;
using SByteObs = Net.Common.PropertyObserverAuto<sbyte>;
using Int16Obs = Net.Common.PropertyObserverAuto<short>;
using UInt16Obs = Net.Common.PropertyObserverAuto<ushort>;
using CharObs = Net.Common.PropertyObserverAuto<char>;
using Int32Obs = Net.Common.PropertyObserverAuto<int>;
using UInt32Obs = Net.Common.PropertyObserverAuto<uint>;
using SingleObs = Net.Common.PropertyObserverAuto<float>;
using Int64Obs = Net.Common.PropertyObserverAuto<long>;
using UInt64Obs = Net.Common.PropertyObserverAuto<ulong>;
using DoubleObs = Net.Common.PropertyObserverAuto<double>;
using DateTimeObs = Net.Common.PropertyObserverAuto<System.DateTime>;
using TimeSpanObs = Net.Common.PropertyObserverAuto<System.TimeSpan>;
using BytesObs = Net.Common.PropertyObserverAuto<byte[]>;
using StringObs = Net.Common.PropertyObserverAuto<string>;

namespace Example2
{
    /// <summary>
    /// 此类由MySqlDataBuild工具生成, 请不要在此类编辑代码! 请新建一个类文件进行分写
    /// <para>MySqlDataBuild工具提供Rpc自动同步到mysql数据库的功能, 提供数据库注释功能</para>
    /// <para><see href="此脚本支持防内存修改器, 需要在uniyt的预编译处添加:ANTICHEAT关键字即可"/> </para>
    /// MySqlDataBuild工具gitee地址:https://gitee.com/leng_yue/my-sql-data-build
    /// </summary>
    public partial class UserinfoData : IDataEntity
    {
        [Net.Serialize.NonSerialized]
        [Newtonsoft_X.Json.JsonIgnore]
        public DataRowState RowState { get; set; }
    #if SERVER
        internal Net.Server.ClientPeerBase client;
        private Example2DB context;
        internal Example2DB Context
        {
            get
            {
                if (context == null && !Example2DB.IsDistributed) //兼容.NET Framework写法
                    context = Example2DB.I; 
                return context;
            }
            set => context = value;
        }
        public void SetContext(object context)
        {
            this.context = context as Example2DB;
        }
    #else
        public void SetContext(object context) { }
    #endif
        private Int64 id;
        /// <summary></summary>
        public Int64 Id { get { return id; } set { this.id = value; } }

     //1
        private readonly StringObs account = new StringObs("UserinfoData_account", false, null);

        /// <summary> --获得属性观察对象</summary>
        internal StringObs AccountObserver => account;

        /// <summary></summary>
        public String Account { get => GetAccountValue(); set => SetPropertyValue(this.account, value, 0, Example2HashProto.USERINFO_ACCOUNT); }

        /// <summary> --同步到数据库</summary>
        internal String SyncAccount { get => GetAccountValue(); set => SetPropertyValue(this.account, value, 1, Example2HashProto.USERINFO_ACCOUNT); }

        /// <summary> --同步带有Key字段的值到服务器Player对象上，需要处理</summary>
        internal String SyncIDAccount { get => GetAccountValue(); set => SetPropertyValue(this.account, value, 2, Example2HashProto.USERINFO_ACCOUNT); }

        private String GetAccountValue() => this.account.Value;

        /// <summary> --同步当前值到服务器Player对象上，需要处理</summary>
        public void AccountCall(bool syncId = false) => PropertyCall(account, Example2HashProto.USERINFO_ACCOUNT, syncId);

        [DataRowField("account", 1)]
        [Rpc(Example2HashProto.USERINFO_ACCOUNT)]
        private void AccountRpc(String value)//重写NetPlayer的OnStart方法来处理客户端自动同步到服务器数据库, 方法内部添加AddRpc(data(UserinfoData));收集Rpc
        {
            Account = value;
        }
     //1
        private readonly StringObs password = new StringObs("UserinfoData_password", false, null);

        /// <summary> --获得属性观察对象</summary>
        internal StringObs PasswordObserver => password;

        /// <summary></summary>
        public String Password { get => GetPasswordValue(); set => SetPropertyValue(this.password, value, 0, Example2HashProto.USERINFO_PASSWORD); }

        /// <summary> --同步到数据库</summary>
        internal String SyncPassword { get => GetPasswordValue(); set => SetPropertyValue(this.password, value, 1, Example2HashProto.USERINFO_PASSWORD); }

        /// <summary> --同步带有Key字段的值到服务器Player对象上，需要处理</summary>
        internal String SyncIDPassword { get => GetPasswordValue(); set => SetPropertyValue(this.password, value, 2, Example2HashProto.USERINFO_PASSWORD); }

        private String GetPasswordValue() => this.password.Value;

        /// <summary> --同步当前值到服务器Player对象上，需要处理</summary>
        public void PasswordCall(bool syncId = false) => PropertyCall(password, Example2HashProto.USERINFO_PASSWORD, syncId);

        [DataRowField("password", 2)]
        [Rpc(Example2HashProto.USERINFO_PASSWORD)]
        private void PasswordRpc(String value)//重写NetPlayer的OnStart方法来处理客户端自动同步到服务器数据库, 方法内部添加AddRpc(data(UserinfoData));收集Rpc
        {
            Password = value;
        }
     //1
        private readonly DoubleObs moveSpeed = new DoubleObs("UserinfoData_moveSpeed", true, null);

        /// <summary> --获得属性观察对象</summary>
        internal DoubleObs MoveSpeedObserver => moveSpeed;

        /// <summary></summary>
        public Double MoveSpeed { get => GetMoveSpeedValue(); set => SetPropertyValue(this.moveSpeed, value, 0, Example2HashProto.USERINFO_MOVESPEED); }

        /// <summary> --同步到数据库</summary>
        internal Double SyncMoveSpeed { get => GetMoveSpeedValue(); set => SetPropertyValue(this.moveSpeed, value, 1, Example2HashProto.USERINFO_MOVESPEED); }

        /// <summary> --同步带有Key字段的值到服务器Player对象上，需要处理</summary>
        internal Double SyncIDMoveSpeed { get => GetMoveSpeedValue(); set => SetPropertyValue(this.moveSpeed, value, 2, Example2HashProto.USERINFO_MOVESPEED); }

        private Double GetMoveSpeedValue() => this.moveSpeed.Value;

        /// <summary> --同步当前值到服务器Player对象上，需要处理</summary>
        public void MoveSpeedCall(bool syncId = false) => PropertyCall(moveSpeed, Example2HashProto.USERINFO_MOVESPEED, syncId);

        [DataRowField("moveSpeed", 3)]
        [Rpc(Example2HashProto.USERINFO_MOVESPEED)]
        private void MoveSpeedRpc(Double value)//重写NetPlayer的OnStart方法来处理客户端自动同步到服务器数据库, 方法内部添加AddRpc(data(UserinfoData));收集Rpc
        {
            MoveSpeed = value;
        }
     //1
        private readonly StringObs position = new StringObs("UserinfoData_position", false, null);

        /// <summary> --获得属性观察对象</summary>
        internal StringObs PositionObserver => position;

        /// <summary></summary>
        public String Position { get => GetPositionValue(); set => SetPropertyValue(this.position, value, 0, Example2HashProto.USERINFO_POSITION); }

        /// <summary> --同步到数据库</summary>
        internal String SyncPosition { get => GetPositionValue(); set => SetPropertyValue(this.position, value, 1, Example2HashProto.USERINFO_POSITION); }

        /// <summary> --同步带有Key字段的值到服务器Player对象上，需要处理</summary>
        internal String SyncIDPosition { get => GetPositionValue(); set => SetPropertyValue(this.position, value, 2, Example2HashProto.USERINFO_POSITION); }

        private String GetPositionValue() => this.position.Value;

        /// <summary> --同步当前值到服务器Player对象上，需要处理</summary>
        public void PositionCall(bool syncId = false) => PropertyCall(position, Example2HashProto.USERINFO_POSITION, syncId);

        [DataRowField("position", 4)]
        [Rpc(Example2HashProto.USERINFO_POSITION)]
        private void PositionRpc(String value)//重写NetPlayer的OnStart方法来处理客户端自动同步到服务器数据库, 方法内部添加AddRpc(data(UserinfoData));收集Rpc
        {
            Position = value;
        }
     //1
        private readonly StringObs rotation = new StringObs("UserinfoData_rotation", false, null);

        /// <summary> --获得属性观察对象</summary>
        internal StringObs RotationObserver => rotation;

        /// <summary></summary>
        public String Rotation { get => GetRotationValue(); set => SetPropertyValue(this.rotation, value, 0, Example2HashProto.USERINFO_ROTATION); }

        /// <summary> --同步到数据库</summary>
        internal String SyncRotation { get => GetRotationValue(); set => SetPropertyValue(this.rotation, value, 1, Example2HashProto.USERINFO_ROTATION); }

        /// <summary> --同步带有Key字段的值到服务器Player对象上，需要处理</summary>
        internal String SyncIDRotation { get => GetRotationValue(); set => SetPropertyValue(this.rotation, value, 2, Example2HashProto.USERINFO_ROTATION); }

        private String GetRotationValue() => this.rotation.Value;

        /// <summary> --同步当前值到服务器Player对象上，需要处理</summary>
        public void RotationCall(bool syncId = false) => PropertyCall(rotation, Example2HashProto.USERINFO_ROTATION, syncId);

        [DataRowField("rotation", 5)]
        [Rpc(Example2HashProto.USERINFO_ROTATION)]
        private void RotationRpc(String value)//重写NetPlayer的OnStart方法来处理客户端自动同步到服务器数据库, 方法内部添加AddRpc(data(UserinfoData));收集Rpc
        {
            Rotation = value;
        }
     //1
        private readonly Int64Obs health = new Int64Obs("UserinfoData_health", true, null);

        /// <summary> --获得属性观察对象</summary>
        internal Int64Obs HealthObserver => health;

        /// <summary></summary>
        public Int64 Health { get => GetHealthValue(); set => SetPropertyValue(this.health, value, 0, Example2HashProto.USERINFO_HEALTH); }

        /// <summary> --同步到数据库</summary>
        internal Int64 SyncHealth { get => GetHealthValue(); set => SetPropertyValue(this.health, value, 1, Example2HashProto.USERINFO_HEALTH); }

        /// <summary> --同步带有Key字段的值到服务器Player对象上，需要处理</summary>
        internal Int64 SyncIDHealth { get => GetHealthValue(); set => SetPropertyValue(this.health, value, 2, Example2HashProto.USERINFO_HEALTH); }

        private Int64 GetHealthValue() => this.health.Value;

        /// <summary> --同步当前值到服务器Player对象上，需要处理</summary>
        public void HealthCall(bool syncId = false) => PropertyCall(health, Example2HashProto.USERINFO_HEALTH, syncId);

        [DataRowField("health", 6)]
        [Rpc(Example2HashProto.USERINFO_HEALTH)]
        private void HealthRpc(Int64 value)//重写NetPlayer的OnStart方法来处理客户端自动同步到服务器数据库, 方法内部添加AddRpc(data(UserinfoData));收集Rpc
        {
            Health = value;
        }
     //1
        private readonly Int64Obs healthMax = new Int64Obs("UserinfoData_healthMax", true, null);

        /// <summary> --获得属性观察对象</summary>
        internal Int64Obs HealthMaxObserver => healthMax;

        /// <summary></summary>
        public Int64 HealthMax { get => GetHealthMaxValue(); set => SetPropertyValue(this.healthMax, value, 0, Example2HashProto.USERINFO_HEALTHMAX); }

        /// <summary> --同步到数据库</summary>
        internal Int64 SyncHealthMax { get => GetHealthMaxValue(); set => SetPropertyValue(this.healthMax, value, 1, Example2HashProto.USERINFO_HEALTHMAX); }

        /// <summary> --同步带有Key字段的值到服务器Player对象上，需要处理</summary>
        internal Int64 SyncIDHealthMax { get => GetHealthMaxValue(); set => SetPropertyValue(this.healthMax, value, 2, Example2HashProto.USERINFO_HEALTHMAX); }

        private Int64 GetHealthMaxValue() => this.healthMax.Value;

        /// <summary> --同步当前值到服务器Player对象上，需要处理</summary>
        public void HealthMaxCall(bool syncId = false) => PropertyCall(healthMax, Example2HashProto.USERINFO_HEALTHMAX, syncId);

        [DataRowField("healthMax", 7)]
        [Rpc(Example2HashProto.USERINFO_HEALTHMAX)]
        private void HealthMaxRpc(Int64 value)//重写NetPlayer的OnStart方法来处理客户端自动同步到服务器数据库, 方法内部添加AddRpc(data(UserinfoData));收集Rpc
        {
            HealthMax = value;
        }
     //1
        private readonly StringObs buffer = new StringObs("UserinfoData_buffer", false, null);

        /// <summary> --获得属性观察对象</summary>
        internal StringObs BufferObserver => buffer;

        /// <summary></summary>
        public String Buffer { get => GetBufferValue(); set => SetPropertyValue(this.buffer, value, 0, Example2HashProto.USERINFO_BUFFER); }

        /// <summary> --同步到数据库</summary>
        internal String SyncBuffer { get => GetBufferValue(); set => SetPropertyValue(this.buffer, value, 1, Example2HashProto.USERINFO_BUFFER); }

        /// <summary> --同步带有Key字段的值到服务器Player对象上，需要处理</summary>
        internal String SyncIDBuffer { get => GetBufferValue(); set => SetPropertyValue(this.buffer, value, 2, Example2HashProto.USERINFO_BUFFER); }

        private String GetBufferValue() => this.buffer.Value;

        /// <summary> --同步当前值到服务器Player对象上，需要处理</summary>
        public void BufferCall(bool syncId = false) => PropertyCall(buffer, Example2HashProto.USERINFO_BUFFER, syncId);

        [DataRowField("buffer", 8)]
        [Rpc(Example2HashProto.USERINFO_BUFFER)]
        private void BufferRpc(String value)//重写NetPlayer的OnStart方法来处理客户端自动同步到服务器数据库, 方法内部添加AddRpc(data(UserinfoData));收集Rpc
        {
            Buffer = value;
        }
     //2

        public UserinfoData() { }

    #if SERVER
        public UserinfoData(params object[] parms) : base()
        {
            NewTableRow(parms);
        }
        public void NewTableRow(params object[] parms)
        {
            if (parms == null)
                return;
            if (parms.Length == 0)
                return;
            for (int i = 0; i < parms.Length; i++)
            {
                if (parms[i] == null)
                    continue;
                this[i] = parms[i];
            }
            NewTableRow();
        }
        public void NewTableRow()
        {
            if (id == default)
                id = (Int64)Context.GetUniqueId(Example2UniqueIdType.Userinfo);
            RowState = DataRowState.Added;
            Context.Update(this);
        }
        public async UniTask<int> NewRowAsync()
        {
            if (id == default)
                id = (Int64)Context.GetUniqueId(Example2UniqueIdType.Userinfo);
            RowState = DataRowState.Added;
            return await Context.UpdateAsync(this);
        }
        public string GetCellNameAndTextLength(int index, out uint length)
        {
            switch (index)
            {
     //3
                case 0: length = 0; return "id";
     //3
                case 1: length = 1073741823; return "account";
     //3
                case 2: length = 1073741823; return "password";
     //3
                case 3: length = 0; return "moveSpeed";
     //3
                case 4: length = 1073741823; return "position";
     //3
                case 5: length = 1073741823; return "rotation";
     //3
                case 6: length = 0; return "health";
     //3
                case 7: length = 0; return "healthMax";
     //3
                case 8: length = 1024; return "buffer";
     //4
            }
            throw new Exception("错误");
        }
    #endif

        public object this[int index]
        {
            get
            {
                switch (index)
                {
     //5
                    case 0: return this.id;
     //5
                    case 1: return this.account.Value;
     //5
                    case 2: return this.password.Value;
     //5
                    case 3: return this.moveSpeed.Value;
     //5
                    case 4: return this.position.Value;
     //5
                    case 5: return this.rotation.Value;
     //5
                    case 6: return this.health.Value;
     //5
                    case 7: return this.healthMax.Value;
     //5
                    case 8: return this.buffer.Value;
     //6
                }
                throw new Exception("错误");
            }
            set
            {
                switch (index)
                {
     //7
                    case 0:
                        this.id = (Int64)value;
                        break;
     //7
                    case 1:
                        SetPropertyValue(this.account, (String)Convert.ChangeType(value, typeof(String)), -1, Example2HashProto.USERINFO_ACCOUNT);
                        break;
     //7
                    case 2:
                        SetPropertyValue(this.password, (String)Convert.ChangeType(value, typeof(String)), -1, Example2HashProto.USERINFO_PASSWORD);
                        break;
     //7
                    case 3:
                        SetPropertyValue(this.moveSpeed, (Double)Convert.ChangeType(value, typeof(Double)), -1, Example2HashProto.USERINFO_MOVESPEED);
                        break;
     //7
                    case 4:
                        SetPropertyValue(this.position, (String)Convert.ChangeType(value, typeof(String)), -1, Example2HashProto.USERINFO_POSITION);
                        break;
     //7
                    case 5:
                        SetPropertyValue(this.rotation, (String)Convert.ChangeType(value, typeof(String)), -1, Example2HashProto.USERINFO_ROTATION);
                        break;
     //7
                    case 6:
                        SetPropertyValue(this.health, (Int64)Convert.ChangeType(value, typeof(Int64)), -1, Example2HashProto.USERINFO_HEALTH);
                        break;
     //7
                    case 7:
                        SetPropertyValue(this.healthMax, (Int64)Convert.ChangeType(value, typeof(Int64)), -1, Example2HashProto.USERINFO_HEALTHMAX);
                        break;
     //7
                    case 8:
                        SetPropertyValue(this.buffer, (String)Convert.ChangeType(value, typeof(String)), -1, Example2HashProto.USERINFO_BUFFER);
                        break;
     //8
                }
            }
        }

        public object this[string name]
        {
            get
            {
                switch (name)
                {
     //9
                    case "id": return this.id;
     //9
                    case "account": return this.account.Value;
     //9
                    case "password": return this.password.Value;
     //9
                    case "moveSpeed": return this.moveSpeed.Value;
     //9
                    case "position": return this.position.Value;
     //9
                    case "rotation": return this.rotation.Value;
     //9
                    case "health": return this.health.Value;
     //9
                    case "healthMax": return this.healthMax.Value;
     //9
                    case "buffer": return this.buffer.Value;
     //10
                }
                throw new Exception("错误");
            }
            set
            {
                switch (name)
                {
     //11
                    case "id":
                        this.id = (Int64)value;
                        break;
     //11
                    case "account":
                        SetPropertyValue(this.account, (String)Convert.ChangeType(value, typeof(String)), -1, Example2HashProto.USERINFO_ACCOUNT);
                        break;
     //11
                    case "password":
                        SetPropertyValue(this.password, (String)Convert.ChangeType(value, typeof(String)), -1, Example2HashProto.USERINFO_PASSWORD);
                        break;
     //11
                    case "moveSpeed":
                        SetPropertyValue(this.moveSpeed, (Double)Convert.ChangeType(value, typeof(Double)), -1, Example2HashProto.USERINFO_MOVESPEED);
                        break;
     //11
                    case "position":
                        SetPropertyValue(this.position, (String)Convert.ChangeType(value, typeof(String)), -1, Example2HashProto.USERINFO_POSITION);
                        break;
     //11
                    case "rotation":
                        SetPropertyValue(this.rotation, (String)Convert.ChangeType(value, typeof(String)), -1, Example2HashProto.USERINFO_ROTATION);
                        break;
     //11
                    case "health":
                        SetPropertyValue(this.health, (Int64)Convert.ChangeType(value, typeof(Int64)), -1, Example2HashProto.USERINFO_HEALTH);
                        break;
     //11
                    case "healthMax":
                        SetPropertyValue(this.healthMax, (Int64)Convert.ChangeType(value, typeof(Int64)), -1, Example2HashProto.USERINFO_HEALTHMAX);
                        break;
     //11
                    case "buffer":
                        SetPropertyValue(this.buffer, (String)Convert.ChangeType(value, typeof(String)), -1, Example2HashProto.USERINFO_BUFFER);
                        break;
     //12
                }
            }
        }

    #if SERVER
        public void Delete()
        {
            RowState = DataRowState.Detached;
            Context.Update(this);
        }

        public async UniTask<int> DeleteAsync()
        {
            RowState = DataRowState.Detached;
            return await Context.UpdateAsync(this);
        }

        /// <summary>
        /// 查询1: Query("`id`=1");
        /// <para></para>
        /// 查询2: Query("`id`=1 and `index`=1");
        /// <para></para>
        /// 查询3: Query("`id`=1 or `index`=1");
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns></returns>
        public static UserinfoData Query(string filterExpression)
        {
            if (Example2DB.IsDistributed)
            {
                NDebug.LogError("分布式无法使用单例, 因为有多个DB实例!");
                return null;
            }
            var cmdText = $"select * from `userinfo` where {filterExpression}; ";
            var data = Example2DB.I.ExecuteQuery<UserinfoData>(cmdText);
            return data;
        }
        /// <summary>
        /// 查询1: Query("`id`=1");
        /// <para></para>
        /// 查询2: Query("`id`=1 and `index`=1");
        /// <para></para>
        /// 查询3: Query("`id`=1 or `index`=1");
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns></returns>
        public static async UniTask<UserinfoData> QueryAsync(string filterExpression)
        {
            if (Example2DB.IsDistributed)
            {
                NDebug.LogError("分布式无法使用单例, 因为有多个DB实例!");
                return null;
            }
            return await Example2DB.I.QueryAsync<UserinfoData>(filterExpression);
        }
        public static async UniTask<UserinfoData[]> QueryListAsync(string filterExpression)
        {
            if (Example2DB.IsDistributed)
            {
                NDebug.LogError("分布式无法使用单例, 因为有多个DB实例!");
                return null;
            }
            return await Example2DB.I.QueryListAsync<UserinfoData>(filterExpression);
        }
        public void Update()
        {
            if (RowState == DataRowState.Deleted | RowState == DataRowState.Detached | RowState == DataRowState.Added | RowState == 0) return;
            RowState = DataRowState.Modified;
            Context.Update(this);
        }
        public async UniTask<int> UpdateAsync()
        {
            if (RowState == DataRowState.Deleted | RowState == DataRowState.Detached | RowState == DataRowState.Added | RowState == 0) return -1;
            RowState = DataRowState.Modified;
            return await Context.UpdateAsync(this);
        }
    #endif

        public void Init(DataRow row)
        {
            RowState = DataRowState.Unchanged;
     //13
            if (row[0] is Int64 id)
                this.id = id;
     //13
            if (row[1] is String account)
                SetPropertyValue(this.account, account, -1, Example2HashProto.USERINFO_ACCOUNT);
     //13
            if (row[2] is String password)
                SetPropertyValue(this.password, password, -1, Example2HashProto.USERINFO_PASSWORD);
     //13
            if (row[3] is Double moveSpeed)
                SetPropertyValue(this.moveSpeed, moveSpeed, -1, Example2HashProto.USERINFO_MOVESPEED);
     //13
            if (row[4] is String position)
                SetPropertyValue(this.position, position, -1, Example2HashProto.USERINFO_POSITION);
     //13
            if (row[5] is String rotation)
                SetPropertyValue(this.rotation, rotation, -1, Example2HashProto.USERINFO_ROTATION);
     //13
            if (row[6] is Int64 health)
                SetPropertyValue(this.health, health, -1, Example2HashProto.USERINFO_HEALTH);
     //13
            if (row[7] is Int64 healthMax)
                SetPropertyValue(this.healthMax, healthMax, -1, Example2HashProto.USERINFO_HEALTHMAX);
     //13
            if (row[8] is String buffer)
                SetPropertyValue(this.buffer, buffer, -1, Example2HashProto.USERINFO_BUFFER);
     //14
        }

        public void AddedSql(StringBuilder sb)
        {
    #if SERVER
            BulkLoaderBuilder(sb);
            RowState = DataRowState.Unchanged;
    #endif
        }

        public void ModifiedSql(StringBuilder sb)
        {
    #if SERVER
            if (RowState == DataRowState.Detached | RowState == DataRowState.Deleted | RowState == DataRowState.Added | RowState == 0)
                return;
            BulkLoaderBuilder(sb);
            RowState = DataRowState.Unchanged;
    #endif
        }

        public void DeletedSql(StringBuilder sb)
        {
    #if SERVER
            if (RowState == DataRowState.Deleted)
                return;
            BulkDeleteBuilder(sb, true);
            RowState = DataRowState.Deleted;
    #endif
        }

    #if SERVER
        public void BulkDeleteBuilder(StringBuilder sb, bool isBulk = false)
        {
            if (!isBulk)
                sb.Append($"DELETE FROM `user` {CheckSqlKey(0, id)}");
            else
                sb.Append($"{(sb.Length == 0 ? "" : ", ")}{id}");
        }

        public void BulkLoaderBuilder(StringBuilder sb, bool isBulk = false)
        {
 //15
            if (!isBulk)
                sb.Append("REPLACE INTO `userinfo` VALUES (");
            for (int i = 0; i < 9; i++)
            {
                var name = GetCellNameAndTextLength(i, out var length);
                var value = this[i];
                if (value == null) //空的值会导致sql语句错误
                {
                    if (isBulk) sb.Append(@"\N|");
                    else sb.Append($"NULL,");
                    continue;
                }
                if (value is string text)
                {
                    Context.CheckStringValue(ref text, length);
                    if (isBulk) sb.Append(text + "|");
                    else sb.Append($"'{text}',");
                }
                else if (value is DateTime dateTime)
                {
                    if (isBulk) sb.Append(dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "|");
                    else sb.Append($"'{dateTime.ToString("yyyy-MM-dd HH:mm:ss")}',");
                }
                else if (value is bool boolVal)
                {
                    if (isBulk) sb.Append(boolVal ? "1|" : "0|");
                    else sb.Append($"{(boolVal ? "1" : "0")},");
                }
                else if (value is byte[] buffer)
                {
                    var base64Str = Convert.ToBase64String(buffer, Base64FormattingOptions.None);
                    if (buffer.Length >= length)
                    {
                        NDebug.LogError($"userinfo表{name}列长度溢出!");
                        if (isBulk) sb.Append(@"\N|");
                        else sb.Append($"NULL,");
                        continue;
                    }
                    if (isBulk) sb.Append(base64Str + "|");
                    else sb.Append($"'{base64Str}',");
                }
                else 
                {
                    if (isBulk) sb.Append(value + "|");
                    else sb.Append($"{value},");
                }
            }
            if (isBulk)
                sb.AppendLine();
            else
            {
                sb[sb.Length - 1] = ' ';
                sb.Append(");");
            }
        }
    #endif

    #if SERVER
        private string CheckSqlKey(int column, object value)
        {
            var name = GetCellNameAndTextLength(column, out var length);
            if (value == null) //空的值会导致sql语句错误
                return "";
            if (value is string text)
            {
                Context.CheckStringValue(ref text, length);
                return $" WHERE `{name}`='{text}'; ";
            }
            else if (value is DateTime)
                return $" WHERE `{name}`='{value}'; ";
            else if (value is byte[])
                return "";
            return $" WHERE `{name}`={value}; ";
        }
    #endif

        private void CheckUpdate()
        {
#if SERVER
            if (RowState == DataRowState.Deleted | RowState == DataRowState.Detached | id <= 0 | Context == null) return; //如果id=-1或者0表示这个对象还没有完成赋值
            if (RowState != DataRowState.Added & RowState != 0)//如果还没初始化或者创建新行,只能修改值不能更新状态
                RowState = DataRowState.Modified;
            Context.Update(this);
#endif
        }

        private void SetPropertyValue<T>(Net.Common.PropertyObserverAuto<T> property, T value, int type, Example2HashProto hashProto)
        {
            if (property.Equals(value))
                return;
            property.Value = value;
            if (type == 0)
                CheckUpdate();
            else if (type == 1)
                PropertyCall(property, hashProto, false);
            else if (type == 2)
                PropertyCall(property, hashProto, true);
            if (RowState != 0) //初始化完成才能通知
                Example2DBEvent.OnValueChanged?.Invoke(this, hashProto, id, value);
        }
        private void PropertyCall<T>(Net.Common.PropertyObserverAuto<T> property, Example2HashProto hashProto, bool syncId = false)
        {
            object[] objects;
            if (syncId)
                objects = new object[] { this[Example2DBEvent.UserinfoData_SyncID], property.Value };
            else 
                objects = new object[] { property.Value };
#if SERVER
            CheckUpdate();
            Example2DBEvent.OnSyncProperty?.Invoke(client, NetCmd.SyncPropertyData, (uint)hashProto, objects);
#else
            Example2DBEvent.Client.Call(NetCmd.SyncPropertyData, (uint)hashProto, objects);
#endif
        }

        public override int GetHashCode()
        {
            return (int)id; //解决hash碰撞不判断对象是否同一地址问题
        }

        public override string ToString()
        {
            return $"Id:{Id} Account:{Account} Password:{Password} MoveSpeed:{MoveSpeed} Position:{Position} Rotation:{Rotation} Health:{Health} HealthMax:{HealthMax} Buffer:{Buffer} ";
        }
    }
}