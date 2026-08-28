using System;
using System.Collections;
using UnityEngine;

namespace StateMachine
{
    public class AppState : ScriptableObject
    {
        [NonSerialized]
        protected IAppState _listener;

        [NonSerialized]
        protected AppState _prevState;

        #region Protected Variables

        protected const float MinWaitTime = 0.7f;

        #endregion

        #region Properties

        public virtual bool CanAddMinWaitTime => false;

        #endregion

        //when the state is initialized
        public virtual IEnumerator Init(IAppState listener, AppState prevState)
        {
            _listener = listener;
            _prevState = prevState;
            
            if (_prevState != null)
            {
                yield return _prevState.Exit();
            }
        }

        //when the state starts execution
        public virtual IEnumerator Execute()
        {
            yield break;
        }

        //update the state
        public virtual IEnumerator Tick()
        {
            yield break;
        }

        //state will end
        public virtual IEnumerator Exit()
        {
            yield break;
        }

        public virtual IEnumerator Resume()
        {
            yield break;
        }

        public virtual IEnumerator Pause()
        {
            yield break;
        }

        public virtual IEnumerator Cleanup()
        {
            yield break;
        }
    }
}