namespace ActorSystem
{
    /// <summary>
    /// 演员属性基类 --可以继承此类添加各种类型的游戏属性
    /// </summary>
    public abstract class PropertyBase
    {
        /// <summary>
        /// 是否死亡
        /// </summary>
        public virtual bool IsDeath { get; }
    }
}