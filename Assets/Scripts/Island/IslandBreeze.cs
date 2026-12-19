using System;
using UnityEngine;

namespace ReTropica.Island
{
    internal sealed class IslandBreeze : MonoBehaviour
    {
        [Serializable]
        private struct Plant
        {
            public Transform foliage;
            public Vector3 pivot;
            public float degrees;
            public float phase;
        }

        [SerializeField] private Plant[] plants = Array.Empty<Plant>();

        private Quaternion[] restRotations;
        private Vector3[] restPositions;

        private void Awake()
        {
            restRotations = new Quaternion[plants.Length];
            restPositions = new Vector3[plants.Length];
            for (var i = 0; i < plants.Length; i++)
            {
                var foliage = plants[i].foliage;
                restRotations[i] = foliage.localRotation;
                restPositions[i] = foliage.localPosition;
            }
        }

        private void LateUpdate()
        {
            for (var i = 0; i < plants.Length; i++)
            {
                var plant = plants[i];
                var angle = Mathf.Sin(Time.time * 1.48f + plant.phase) * plant.degrees;
                var twist = Quaternion.AngleAxis(angle, new Vector3(0.85f, 0f, 0.53f));
                plant.foliage.localRotation = twist * restRotations[i];
                plant.foliage.localPosition = plant.pivot + twist * (restPositions[i] - plant.pivot);
            }
        }

        private void OnDisable()
        {
            if (restRotations == null) return;
            for (var i = 0; i < plants.Length; i++)
            {
                if (plants[i].foliage != null)
                    plants[i].foliage.SetLocalPositionAndRotation(restPositions[i], restRotations[i]);
            }
        }
    }
}
