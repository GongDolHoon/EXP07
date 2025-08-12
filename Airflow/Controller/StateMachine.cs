using System.Collections.Generic;
using SeungHoon.Util;
using UnityEditor.Rendering;
using UnityEngine;

namespace SeungHoon.Controller
{
    class StateMachine
    {
        private AState m_currentState;
        public AState CurrentState { get { return m_currentState; } private set { m_currentState = value; } }

        private Dictionary<EState, AState> states = new Dictionary<EState, AState>();

        public StateMachine(EState stateName, AState state)
        {
            AddState(stateName, state);
            CurrentState = GetState(stateName);
            CurrentState?.OnEnterState();
        }

        public void AddState(EState stateName, AState state)
        {
            if (states.ContainsKey(stateName) == false)
            {
                states.Add(stateName, state);
            }
        }

        public void ChangeState(EState stateName)
        {
            CurrentState?.OnExitState();

            if (states.TryGetValue(stateName, out AState state))
            {
                CurrentState = state;
            }

            CurrentState?.OnEnterState();
        }

        public void DeleteState(EState stateName)
        {
            if (states.ContainsKey(stateName))
            {
                states.Remove(stateName);
            }
        }

        public AState GetState(EState stateName)
        {
            if (states.TryGetValue(stateName, out AState state))
            {
                return state;
            }

            return null;
        }

        public void UpdateState()
        {
            CurrentState?.OnUpdateState();
        }
    }
}
