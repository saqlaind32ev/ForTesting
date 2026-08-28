using System;
using System.Collections;
using UnityEngine;

namespace StateMachine
{
    [CreateAssetMenu(fileName = "AppStateMachine", menuName = "ApplicationBase/State Machine/AppStateMachine")]
    public class AppStateMachine : ScriptableObject, IAppState
    {
        [SerializeField]
        protected AppState BootState;

        [NonSerialized]
        protected AppState CurrentState = null;

        [NonSerialized]
        protected AppState NextState = null;

        [NonSerialized]
        protected AppState PrevState = null;

        [NonSerialized]
        private bool _resumePrevState;

        public void ForceChangeState(AppState nextState)
        {
            if (nextState == null) return;
            if (nextState == CurrentState) return;

            Debug.LogWarning("Forcefully changing state is not recommended");
            NextState = nextState;
        }

        void IAppState.ChangeState(AppState currentState, AppState nextState)
        {
            if (currentState == CurrentState)
            {
                NextState = nextState;
            }
        }

        void IAppState.ResumePrevState(AppState currentState)
        {
            if (currentState == CurrentState)
            {
                _resumePrevState = true;
            }
        }

        public IEnumerator Tick()
        {
            while(true)
            {
                if (_resumePrevState && PrevState != null)
                {
                    yield return ResumePreviousState();
                }

                bool shouldStartNextState = false;
                if (CurrentState == null)
                {
                    NextState = BootState;
                    shouldStartNextState = true;
                }

                if (NextState != null)
                {
                    shouldStartNextState = true;
                }

                if (shouldStartNextState)
                {
                    yield return StartNextState();
                }

                yield return CurrentState.Tick();
                yield return null;
            }
        }

        private IEnumerator StartNextState()
        {
            PrevState = CurrentState;
            CurrentState = NextState;
            NextState = null;

            _resumePrevState = false;

            yield return CurrentState.Init(this, PrevState);
            yield return CurrentState.Execute();
        }

        private IEnumerator ResumePreviousState()
        {
            yield return CurrentState.Exit();

            CurrentState = PrevState;
            PrevState = null;
            NextState = null;
            _resumePrevState = false;

            yield return CurrentState.Resume();
        }
    }
}