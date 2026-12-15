using System;
using ArenaSurvival.Gameplay.Core;
using UnityEngine;

namespace ArenaSurvival.Gameplay.Door
{
    /// <summary>
    /// Хранит только логическое состояние двери.
    /// Перемещением створки занимается отдельный DoorMotionView.
    /// </summary>
    public sealed class StatefulDoor : MonoBehaviour, IStateful
    {
        [Header("State")]
        [SerializeField]
        private DoorState initialState = DoorState.Locked;

        private DoorState currentState;
        private bool initialized;

        public event Action<DoorState> StateChanged;

        // До Awake возвращаем настроенное начальное состояние.
        // Это позволяет безопасно читать его из ранних callbacks.
        public DoorState CurrentState =>
            initialized ? currentState : initialState;

        public string CurrentStateName => CurrentState.ToString();

        private void Awake()
        {
            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }

            currentState = initialState;
            initialized = true;
        }

        public void Lock()
        {
            // Открытую дверь нельзя сразу запереть.
            if (CurrentState != DoorState.Closed)
            {
                return;
            }

            ChangeState(DoorState.Locked);
        }

        public void Unlock()
        {
            if (CurrentState == DoorState.Locked)
            {
                ChangeState(DoorState.Closed);
            }
        }

        public void Open()
        {
            if (CurrentState == DoorState.Closed)
            {
                ChangeState(DoorState.Open);
            }
        }

        public void Close()
        {
            if (CurrentState == DoorState.Open)
            {
                ChangeState(DoorState.Closed);
            }
        }

        public void ToggleOpenClosed()
        {
            if (CurrentState == DoorState.Open)
            {
                Close();
            }
            else if (CurrentState == DoorState.Closed)
            {
                Open();
            }
        }

        private void ChangeState(DoorState newState)
        {
            EnsureInitialized();

            if (currentState == newState)
            {
                return;
            }

            currentState = newState;
            StateChanged?.Invoke(currentState);
        }
    }
}