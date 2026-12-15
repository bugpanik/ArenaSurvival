using UnityEngine;

namespace ArenaSurvival.Gameplay.Motion
{
    /// <summary>
    /// Перемещает декоративный объект между двумя точками.
    /// Предназначен для объекта без физического Collider.
    /// </summary>
    public sealed class TransformPatrol : MonoBehaviour
    {
        [Header("Route")]
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;

        [Header("Movement")]
        [SerializeField, Min(0.01f)] private float speed = 2f;
        [SerializeField, Min(0f)] private float waitAtPoint = 0.5f;
        [SerializeField] private bool placeAtPointAOnStart = true;

        private Transform targetPoint;
        private float waitRemaining;

        private void Awake()
        {
            if (pointA == null || pointB == null)
            {
                Debug.LogError(
                    "TransformPatrol: назначьте Point A и Point B.",
                    this);
                enabled = false;
                return;
            }

            // Точки не должны двигаться вместе с этим объектом.
            if (pointA.IsChildOf(transform) || pointB.IsChildOf(transform))
            {
                Debug.LogError(
                    "TransformPatrol: точки не должны быть потомками PatrolObject.",
                    this);
                enabled = false;
                return;
            }

            if ((pointA.position - pointB.position).sqrMagnitude < 0.0001f)
            {
                Debug.LogError(
                    "TransformPatrol: точки маршрута должны различаться.",
                    this);
                enabled = false;
            }
        }

        private void Start()
        {
            if (placeAtPointAOnStart)
            {
                transform.position = pointA.position;
            }

            targetPoint = pointB;
        }

        private void Update()
        {
            if (waitRemaining > 0f)
            {
                waitRemaining -= Time.deltaTime;
                return;
            }

            if (targetPoint == null)
            {
                return;
            }

            Vector3 destination = targetPoint.position;

            transform.position = Vector3.MoveTowards(
                transform.position,
                destination,
                speed * Time.deltaTime);

            // MoveTowards возвращает destination, когда оставшийся
            // путь не превышает допустимое перемещение за кадр.
            if (transform.position == destination)
            {
                targetPoint = targetPoint == pointB ? pointA : pointB;
                waitRemaining = waitAtPoint;
            }
        }
    }
}