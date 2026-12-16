using UnityEngine;

namespace ArenaSurvival.Gameplay.Motion
{
    /// <summary>
    /// Вращает визуальный объект относительно его исходной
    /// локальной ориентации. Не предназначен для динамического Rigidbody.
    /// </summary>
    public sealed class ConstantRotator : MonoBehaviour
    {
        [SerializeField] private Vector3 localAxis = Vector3.up;
        [SerializeField] private float degreesPerSecond = 60f;
        [SerializeField] private bool resetOnEnable = true;

        private Quaternion initialLocalRotation;
        private Vector3 normalizedAxis;
        private float angle;

        private void Awake()
        {
            initialLocalRotation = transform.localRotation;

            if (localAxis.sqrMagnitude < 0.0001f)
            {
                Debug.LogError(
                    "ConstantRotator: ось вращения не должна быть нулевой.",
                    this);
                enabled = false;
                return;
            }

            normalizedAxis = localAxis.normalized;
        }

        private void OnEnable()
        {
            if (resetOnEnable)
            {
                angle = 0f;
                transform.localRotation = initialLocalRotation;
            }
        }

        private void Update()
        {
            // Repeat удерживает накопленный угол в диапазоне 0–360.
            angle = Mathf.Repeat(
                angle + degreesPerSecond * Time.deltaTime,
                360f);

            transform.localRotation =
                initialLocalRotation *
                Quaternion.AngleAxis(angle, normalizedAxis);
        }
    }
}