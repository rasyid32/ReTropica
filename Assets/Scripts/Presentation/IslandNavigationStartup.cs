using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace ReTropica.Presentation
{
    [DefaultExecutionOrder(-60)]
    public sealed class IslandNavigationStartup : MonoBehaviour
    {
        [SerializeField] private NavMeshSurface surface;
        [SerializeField] private NavMeshAgent[] workers;

        public int BoundWorkers { get; private set; }

        private void Start()
        {
            surface.AddData();
            foreach (var worker in workers)
            {
                var filter = new NavMeshQueryFilter { agentTypeID = worker.agentTypeID, areaMask = worker.areaMask };
                if (!NavMesh.SamplePosition(worker.transform.position, out var position, .75f, filter))
                {
                    Debug.LogError("No NavMesh close to the village spawn for " + worker.name, worker);
                    continue;
                }

                worker.transform.position = position.position;
                worker.enabled = true;
                if (worker.isOnNavMesh) BoundWorkers++;
                else Debug.LogError("Unable to bind a restoration worker after loading the island NavMesh.", worker);
            }
        }
    }
}
