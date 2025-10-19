namespace ActorSystem
{
    public class NormalBuffBase : BuffBase<NormalActor>
    {
    }

    public class NormalBuffBase<ACTOR> : BuffBase<ACTOR> where ACTOR : NormalActor
    {
    }
}