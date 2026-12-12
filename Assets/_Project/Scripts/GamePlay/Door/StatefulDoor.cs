using System;
using ArenaSurvival.Gameplay.Core;
using UnityEngine;

namespace ArenaSurvival.Gameplay.Door
{
    /// <summary>
    /// Хранит логическое состояние двери.
    ///
    /// Перемещением створки занимается DoorMotionView.
    /// Компонент не читает клавиатуру и не изменяет Transform.
    /// </summary>
    public sealed class StatefulDoor : MonoBehaviour, IStateful
    {
        [Header("State")]
        [SerializeField]
        private DoorState initialState = DoorState.Locked;

        private DoorState currentState;
        private bool initialized;

        /// <summary>
        /// Уведомляет подписчиков об успешном изменении состояния.
        /// Повторная установка того же состояния не вызывает событие.
        /// </summary>
        public event Action<DoorState> StateChanged;

        /// <summary>
        /// До Awake возвращаем настроенное начальное состояние.
        /// Это позволяет читать свойство независимо от порядка
        /// инициализации разных компонентов.
        /// </summary>
        public DoorState CurrentState =>
            initialized ? currentState : initialState;

        public string CurrentStateName =>
            CurrentState.ToString();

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

        /// <summary>
        /// Запирает только логически закрытую дверь.
        /// Для Open сначала необходимо вызвать Close.
        /// </summary>
        public void Lock()
        {
            if (CurrentState != DoorState.Closed)
            {
                return;
            }

            ChangeState(DoorState.Locked);
        }

        public void Unlock()
        {
            if (CurrentState != DoorState.Locked)
            {
                return;
            }

            ChangeState(DoorState.Closed);
        }

        public void Open()
        {
            if (CurrentState != DoorState.Closed)
            {
                return;
            }

            ChangeState(DoorState.Open);
        }

        public void Close()
        {
            if (CurrentState != DoorState.Open)
            {
                return;
            }

            ChangeState(DoorState.Closed);
        }

        /// <summary>
        /// Переключает Open и Closed.
        /// Запертая дверь не открывается.
        /// </summary>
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

            // Событие сообщает об уже произошедшем изменении.
            StateChanged?.Invoke(currentState);
        }
    }
}