using ArenaSurvival.Gameplay.Door;
using UnityEngine;

namespace ArenaSurvival.Gameplay.Motion
{
    /// <summary>
    /// Отображает состояние двери перемещением одной створки.
    /// Не читает клавиатуру и не меняет DoorState.
    /// </summary>
    public sealed class DoorMotionView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private StatefulDoor door;
        [SerializeField] private Rigidbody doorBody;
        [SerializeField] private Transform closedPoint;
        [SerializeField] private Transform openPoint;
        [SerializeField] private GameObject lockedIndicator;

        [Header("Movement")]
        [SerializeField, Min(0.01f)] private float moveSpeed = 2f;

        private Transform targetPoint;
        private bool started;
        private bool subscribed;

        /// <summary>Створка ещё движется к целевой точке.</summary>
        public bool IsMoving =>
            targetPoint != null && doorBody != null &&
            Vector3.Distance(doorBody.position, targetPoint.position) > 0.01f;

        private void Awake()
        {
            if (door == null ||
                doorBody == null ||
                closedPoint == null ||
                openPoint == null)
            {
                Debug.LogError(
                    "DoorMotionView: назначьте Door, Door Body и обе точки.",
                    this);
                enabled = false;
                return;
            }

            if (!doorBody.isKinematic)
            {
                Debug.LogError(
                    "DoorMotionView: Door Body должен быть Is Kinematic.",
                    this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (door == null)
            {
                return;
            }

            door.StateChanged += HandleStateChanged;
            subscribed = true;

            // При повторном включении событие могло быть пропущено.
            if (started)
            {
                HandleStateChanged(door.CurrentState);
            }
        }

        private void Start()
        {
            started = true;
            HandleStateChanged(door.CurrentState);

            // Только при первом запуске сразу выставляем начальную позу.
            // В дальнейшем дверь движется плавно через MovePosition.
            doorBody.position = targetPoint.position;
        }

        private void OnDisable()
        {
            if (subscribed && door != null)
            {
                door.StateChanged -= HandleStateChanged;
            }

            subscribed = false;
        }

        private void HandleStateChanged(DoorState state)
        {
            targetPoint = state == DoorState.Open
                ? openPoint
                : closedPoint;

            if (lockedIndicator != null)
            {
                lockedIndicator.SetActive(state == DoorState.Locked);
            }
        }

        private void FixedUpdate()
        {
            if (targetPoint == null || doorBody == null)
            {
                return;
            }

            Vector3 nextPosition = Vector3.MoveTowards(
                doorBody.position,
                targetPoint.position,
                moveSpeed * Time.fixedDeltaTime);

            doorBody.MovePosition(nextPosition);
        }
    }
}