using UnityEngine;

namespace ArenaSurvival.Gameplay.Interaction
{
    /// <summary>Двигает объект между двумя точками через Transform (без физики).</summary>
    public sealed class PointToPointMover : MonoBehaviour
    {
        [Header("Route")]
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;

        [Header("Movement")]
        [SerializeField, Min(0.01f)] private float speed = 2f;
        [SerializeField] private bool startAtPointB = false;

        private bool movingToB;
        private Vector3 target;

        /// <summary>Запущен ли процесс движения.</summary>
        public bool IsRunning { get; private set; } = true;

        private void Start()
        {
            if (pointA == null || pointB == null)
            {
                Debug.LogError("PointToPointMover: назначьте Point_A и Point_B.", this);
                enabled = false;
                return;
            }

            movingToB = !startAtPointB;
            transform.position = startAtPointB ? pointB.position : pointA.position;
            target = movingToB ? pointB.position : pointA.position;
        }

        private void Update()
        {
            if (!IsRunning)
            {
                return;
            }

            transform.position = Vector3.MoveTowards(
                transform.position, target, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, target) < 0.001f)
            {
                movingToB = !movingToB;
                target = movingToB ? pointB.position : pointA.position;
            }
        }

        /// <summary>Переключает движение вкл/выкл.</summary>
        public void ToggleRunning()
        {
            IsRunning = !IsRunning;
        }

        /// <summary>Запускает движение.</summary>
        public void StartRunning()
        {
            IsRunning = true;
        }

        /// <summary>Останавливает движение.</summary>
        public void StopRunning()
        {
            IsRunning = false;
        }
    }
}