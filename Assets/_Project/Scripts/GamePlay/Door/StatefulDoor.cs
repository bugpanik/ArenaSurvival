using System;
using ArenaSurvival.Gameplay.Core;
using ArenaSurvival.Gameplay.Motion;
using UnityEngine;

namespace ArenaSurvival.Gameplay.Door
{
    /// <summary>
    /// Хранит логическое состояние двери.
    /// Перемещением створки занимается отдельный DoorMotionView.
    /// </summary>
    public sealed class StatefulDoor : MonoBehaviour, IStateful
    {
        [Header("State")]
        [SerializeField]
        private DoorState initialState = DoorState.Locked;

        [Header("Motion")]
        [SerializeField] private DoorMotionView doorMotionView;

        private DoorState currentState;
        private bool initialized;

        public event Action<DoorState> StateChanged;

        // До Awake возвращаем настроенное начальное состояние.
        // Это позволяет безопасно читать его из ранних callbacks.
        public DoorState CurrentState =>
            initialized ? currentState : initialState;

        public string CurrentStateName => CurrentState.ToString();

        /// <summary>Дверь в процессе движения (спрашиваем у DoorMotionView).</summary>
        public bool IsMoving =>
            doorMotionView != null && doorMotionView.IsMoving;

        /// <summary>
        /// Занят ли проход. По умолчанию false; может выставляться
        /// извне (например, триггером или DoorMotionView).
        /// </summary>
        public bool IsPassageOccupied { get; set; }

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

        /// <summary>
        /// Переводит дверь в состояние Opening (вызывается извне,
        /// например из DoorMotionView в начале анимации).
        /// </summary>
        public void BeginOpening()
        {
            if (CurrentState == DoorState.Closed)
            {
                ChangeState(DoorState.Opening);
            }
        }

        /// <summary>
        /// Завершает открытие: Opening -> Open.
        /// </summary>
        public void CompleteOpening()
        {
            if (CurrentState == DoorState.Opening)
            {
                ChangeState(DoorState.Open);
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