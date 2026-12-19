using System;
using UnityEngine;

namespace ReTropica.Transformation
{
    [DisallowMultipleComponent]
    public sealed class WaterCurrentVisual : MonoBehaviour
    {
        [SerializeField] private Vector3 travel = Vector3.forward;
        [SerializeField, Min(0.1f)] private float cycleSeconds = 2.5f;
        [SerializeField] private Transform[] strokes = Array.Empty<Transform>();

        private Vector3[] origins;
        private Vector3[] sizes;

        private void Awake()
        {
            origins = new Vector3[strokes.Length];
            sizes = new Vector3[strokes.Length];
            for (var index = 0; index < strokes.Length; index++)
            {
                origins[index] = strokes[index].localPosition;
                sizes[index] = strokes[index].localScale;
            }
        }

        private void Update()
        {
            var cycle = (float)(Time.timeAsDouble % cycleSeconds) / cycleSeconds;
            for (var index = 0; index < strokes.Length; index++)
            {
                var phase = Mathf.Repeat(cycle + index * 0.37f, 1f);
                var taper = Mathf.Sin(phase * Mathf.PI);
                strokes[index].localPosition = origins[index] + travel * phase;
                strokes[index].localScale = new Vector3(sizes[index].x * taper, sizes[index].y, sizes[index].z * taper);
            }
        }
    }
}
