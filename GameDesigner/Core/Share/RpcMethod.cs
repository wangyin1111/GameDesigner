using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Net.Share
{
    /// <summary>
    /// 远程过程调用方法
    /// </summary>
    [Serializable, StructLayout(LayoutKind.Sequential)]
    public struct RpcMethod : IRpcMethod
    {
        /// <summary>
        /// 委托对象
        /// </summary>
        public object target { get; set; }
        /// <summary>
        /// 委托方法
        /// </summary>
        public MethodInfo method { get; set; }
        /// <summary>
        /// 网络命令
        /// </summary>
        public byte cmd { get; set; }

        /// <summary>
        /// 远程过程调用方法
        /// </summary>
        public RpcMethod(Action method)
        {
            cmd = 0;
            target = method.Target;
            this.method = method.Method;
        }

        /// <summary>
        /// 网络委托
        /// </summary>
        public void AddMethodEvent(Delegate method)
        {
            cmd = 0;
            target = method.Target;
            this.method = method.Method;
        }

        /// <summary>
        /// 远程过程调用方法
        /// </summary>
        public RpcMethod(object target, MethodInfo method)
        {
            cmd = 0;
            this.target = target;
            this.method = method;
        }

        /// <summary>
        /// 远程过程调用方法
        /// </summary>
        public RpcMethod(object target, MethodInfo method, byte cmd)
        {
            this.cmd = cmd;
            this.target = target;
            this.method = method;
        }

        public void Invoke()
        {
            method.Invoke(target, null);
        }

        public void Invoke(object[] pars)
        {
            method.Invoke(target, pars);
        }

        public override string ToString()
        {
            return $"{method}";
        }
    }
}