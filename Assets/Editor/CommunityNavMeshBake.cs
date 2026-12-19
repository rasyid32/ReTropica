using System;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ReTropica.Editor
{
    public static class CommunityNavMeshBake
    {
        private const string ScenePath = "Assets/Scenes/Validation/Community_Validation.unity";
        private const string AssetPath = "Assets/Scenes/Validation/Community/CommunityNavMesh.asset";
        private const float DryClearance = 0.15f;

        [MenuItem("Tools/ReTropica/Bake Community NavMesh")]
        public static void Bake()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                throw new InvalidOperationException("Open Community_Validation in Edit Mode to bake the community NavMesh.");
            }

            var course = Object.FindFirstObjectByType<NavMeshSurface>();
            var terrain = course.transform.Find("Terrain and Water/Island Landform").GetComponent<MeshCollider>();
            var water = course.transform.Find("Terrain and Water/Water Surface").GetComponent<MeshFilter>();
            var waterHeight = water.transform.TransformPoint(water.sharedMesh.bounds.center).y;
            var cut = terrain.transform.InverseTransformPoint(new Vector3(0f, waterHeight + DryClearance, 0f)).y;

            var originalData = course.navMeshData;
            using (new DryTerrainSource(terrain, cut))
            {
                course.BuildNavMesh();
            }
            var baked = course.navMeshData;
            if (baked == null || baked == originalData)
            {
                throw new InvalidOperationException("The dry terrain bake did not produce new NavMesh data.");
            }

            var persistent = AssetDatabase.LoadAssetAtPath<NavMeshData>(AssetPath);
            if (persistent == null)
            {
                AssetDatabase.CreateAsset(baked, AssetPath);
            }
            else
            {
                course.RemoveData();
                EditorUtility.CopySerialized(baked, persistent);
                course.navMeshData = persistent;
                course.AddData();
                Object.DestroyImmediate(baked);
                EditorUtility.SetDirty(persistent);
                AssetDatabase.SaveAssetIfDirty(persistent);
            }

            EditorUtility.SetDirty(course);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private sealed class DryTerrainSource : IDisposable
        {
            private readonly MeshCollider original;
            private readonly bool wasEnabled;
            private readonly Mesh mesh;
            private GameObject proxy;

            internal DryTerrainSource(MeshCollider terrain, float cut)
            {
                original = terrain;
                wasEnabled = terrain.enabled;
                mesh = ClipBelow(terrain.sharedMesh, cut);
                proxy = new GameObject("Temporary dry navigation geometry");
                proxy.transform.SetParent(terrain.transform.parent, false);
                proxy.transform.SetLocalPositionAndRotation(terrain.transform.localPosition, terrain.transform.localRotation);
                proxy.transform.localScale = terrain.transform.localScale;
                proxy.layer = terrain.gameObject.layer;
                proxy.AddComponent<MeshCollider>().sharedMesh = mesh;
                terrain.enabled = false;
            }

            public void Dispose()
            {
                if (proxy == null)
                {
                    return;
                }

                original.enabled = wasEnabled;
                Object.DestroyImmediate(proxy);
                Object.DestroyImmediate(mesh);
                proxy = null;
            }

            private static Mesh ClipBelow(Mesh source, float cut)
            {
                var sourceVertices = source.vertices;
                var sourceIndices = source.triangles;
                var vertices = new List<Vector3>(sourceIndices.Length);
                var indices = new List<int>(sourceIndices.Length);
                var polygon = new Vector3[4];

                for (var triangle = 0; triangle < sourceIndices.Length; triangle += 3)
                {
                    var count = 0;
                    var previous = sourceVertices[sourceIndices[triangle + 2]];
                    var previousDry = previous.y >= cut;
                    for (var edge = 0; edge < 3; edge++)
                    {
                        var current = sourceVertices[sourceIndices[triangle + edge]];
                        var dry = current.y >= cut;
                        if (dry != previousDry)
                        {
                            var blend = (cut - previous.y) / (current.y - previous.y);
                            polygon[count++] = Vector3.LerpUnclamped(previous, current, blend);
                        }
                        if (dry)
                        {
                            polygon[count++] = current;
                        }
                        previous = current;
                        previousDry = dry;
                    }

                    for (var fan = 1; fan < count - 1; fan++)
                    {
                        indices.Add(vertices.Count);
                        vertices.Add(polygon[0]);
                        indices.Add(vertices.Count);
                        vertices.Add(polygon[fan]);
                        indices.Add(vertices.Count);
                        vertices.Add(polygon[fan + 1]);
                    }
                }

                var mesh = new Mesh { name = "Dry terrain bake source", indexFormat = IndexFormat.UInt32 };
                mesh.SetVertices(vertices);
                mesh.SetTriangles(indices, 0);
                return mesh;
            }
        }
    }
}
