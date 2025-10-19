using System;
using UnityEngine;
using UnityEngine.Serialization;
#if LOCK_STEP
using FLOAT = SoftFloat.sfloat;
using Time = NonLockStep.NTime;
#else
using FLOAT = System.Single;
using Time = UnityEngine.Time;
#endif

namespace GameDesigner
{
    /// <summary>
    /// 状态连接组件 2017年12月6日
    /// 版本修改2019.8.27
    /// </summary>
    [Serializable]
    public sealed class Transition : StateBase
    {
#if STATE_MACHINE_OLD
        [FormerlySerializedAs("nextStateID")]
        public int oldNextId = -1;
#endif
        [SerializeField] private RefIdentity _nextId;
        public RefIdentity NextId { get => _nextId ??= new(); set => _nextId = value; }
        /// <summary>
        /// 当前状态
        /// </summary>
		public State CurrState => stateMachine.States[Id];
        /// <summary>
        /// 下一个状态
        /// </summary>
		public State NextState => stateMachine.States[NextId];
        /// <summary>
        /// 连接控制模式
        /// </summary>
		public TransitionMode mode = TransitionMode.ScriptControl;
        /// <summary>
        /// 当前时间
        /// </summary>
		public FLOAT time;
        /// <summary>
        /// 结束时间
        /// </summary>
		public FLOAT exitTime = 1f;
        /// <summary>
        /// 是否进入下一个状态?
        /// </summary>
		public bool isEnterNextState;
        /// <summary>
        /// 进入下一个状态的动作索引
        /// </summary>
        public int actionId;

        public Transition() { }

        public Transition(State state, int stateId, params TransitionBehaviour[] behaviours)
        {
            this.behaviours = new BehaviourBase[0];
            Id = state.Id;
            NextId = stateId;
            stateMachine = state.stateMachine;
            AddComponent(behaviours);
            ArrayHelper.Add(ref state.transitions, this);
        }

        /// <summary>
        /// 创建连接实例
        /// </summary>
        /// <param name="state">连接的开始状态</param>
        /// <param name="nextState">连接的结束状态</param>
        /// <param name="transitionName">连接名称</param>
        /// <returns></returns>
		public static Transition CreateTransitionInstance(State state, State nextState, string transitionName = "New Transition")
        {
            var transition = new Transition
            {
                name = transitionName,
                Id = state.Id,
                NextId = nextState.Id,
                stateMachine = state.stateMachine,
                behaviours = new BehaviourBase[0],
            };
            ArrayHelper.Add(ref state.transitions, transition);
            return transition;
        }

        internal void Init(IStateMachine stateMachine, params object[] args)
        {
            this.stateMachine = stateMachine;
            for (int i = 0; i < behaviours.Length; i++)
            {
                var behaviour = (TransitionBehaviour)behaviours[i].InitBehaviour(stateMachine);
                behaviour.Transition = this;
                behaviours[i] = behaviour;
                behaviour.OnInit(args);
            }
        }

        internal void Update(StateMachineUpdateMode currMode)
        {
            for (int i = 0; i < behaviours.Length; i++)
            {
                var behaviour = behaviours[i] as TransitionBehaviour;
                if (behaviour.Active)
                {
                    switch (currMode)
                    {
                        case StateMachineUpdateMode.Update:
                            behaviour.OnUpdate(ref isEnterNextState);
                            break;
                        case StateMachineUpdateMode.LateUpdate:
                            behaviour.OnLateUpdate(ref isEnterNextState);
                            break;
                        case StateMachineUpdateMode.FixedUpdate:
                            behaviour.OnFixedUpdate(ref isEnterNextState);
                            break;
                    }
                }
            }
            if (mode == TransitionMode.ExitTime)
            {
                time += Time.deltaTime;
                if (time > exitTime)
                    isEnterNextState = true;
            }
            if (isEnterNextState)
            {
                time = 0;
                isEnterNextState = false;
                stateMachine.ChangeState(NextId, actionId, true);
                actionId = 0;
            }
        }
    }
}