namespace ActorSystem
{
    public class NormalDamageBuff : NormalBuffBase
    {
        public int Damage = 20;

        public override void OnTrigger()
        {
            Target.Property.Health -= Damage;
        }
    }
}