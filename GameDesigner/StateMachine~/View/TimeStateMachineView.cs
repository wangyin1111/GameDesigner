namespace GameDesigner
{
    public class TimeStateMachineView : StateMachineView
    {
        public override void Init(params object[] args)
        {
            controller.Init(this, (layer) => new TimeStateMachine(), args);
        }
    }
}