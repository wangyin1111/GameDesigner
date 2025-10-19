namespace GameCore 
{
    public interface IProcedure
    {
        void OnEnter();
        void OnUpdate();
        void OnExit();
    }
}