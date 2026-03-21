using UnityEngine;
using System.Collections.Generic;

namespace Grobiann.VertexAnimation
{
    /// <summary>
    /// BoneAnimation과 VAT 애니메이션 성능을 실시간으로 비교하는 스크립트
    /// 두 그룹의 애니메이션을 같은 위치에 생성하고 토글로 전환하여 성능 지표를 표시
    /// </summary>
    public class VertexAnimationComparisonScene : MonoBehaviour
    {
        private enum AnimMode { BoneAnimation, VAT }

        [Header("Prefabs")]
        [SerializeField] private GameObject boneAnimPrefab;
        [SerializeField] private GameObject vatAnimPrefab;

        [Header("Settings")]
        [SerializeField] private int instanceCount = 100;
        [SerializeField] private float spacing = 1.5f;

        // 인스턴스 풀
        private List<GameObject> boneInstances = new List<GameObject>();
        private List<GameObject> vatInstances = new List<GameObject>();

        // 부모 오브젝트
        private Transform boneAnimParent;
        private Transform vatAnimParent;

        // 모드 및 성능 측정
        private AnimMode currentMode = AnimMode.BoneAnimation;
        private Queue<float> fpsWindow = new Queue<float>(60);
        private float minFps = float.MaxValue;
        private float maxFps = 0f;
        private float avgFps = 0f;
        private float currentFps = 0f;
        private float frameTimeMs = 0f;

        // UI 상태
        private string instanceCountInput = "100";
        private bool showStats = true;

        private void Start()
        {
            SpawnAll();
            SetMode(AnimMode.BoneAnimation);
        }

        private void Update()
        {
            // FPS 측정 (Unscaled로 Time dilation 무시)
            currentFps = 1f / Time.unscaledDeltaTime;
            frameTimeMs = Time.unscaledDeltaTime * 1000f;

            // 슬라이딩 윈도우 (60샘플)
            fpsWindow.Enqueue(currentFps);
            if (fpsWindow.Count > 60)
            {
                fpsWindow.Dequeue();
            }

            // Min / Max / Avg 계산
            minFps = float.MaxValue;
            maxFps = 0f;
            avgFps = 0f;

            foreach (var fps in fpsWindow)
            {
                minFps = Mathf.Min(minFps, fps);
                maxFps = Mathf.Max(maxFps, fps);
                avgFps += fps;
            }

            if (fpsWindow.Count > 0)
            {
                avgFps /= fpsWindow.Count;
            }
            else
            {
                minFps = 0f;
            }
        }

        private void OnGUI()
        {
            if (!showStats) return;

            // OnGUI 스타일 설정
            GUILayout.BeginArea(new Rect(10, 10, 400, 300));

            // 배경
            GUI.Box(new Rect(0, 0, 400, 280), "");

            // 모드 토글 버튼
            GUILayout.BeginHorizontal();
            GUI.backgroundColor = currentMode == AnimMode.BoneAnimation ? Color.yellow : Color.gray;
            if (GUILayout.Button("Bone Animation", GUILayout.Height(30)))
            {
                SetMode(AnimMode.BoneAnimation);
            }

            GUI.backgroundColor = currentMode == AnimMode.VAT ? Color.yellow : Color.gray;
            if (GUILayout.Button("VAT Animation", GUILayout.Height(30)))
            {
                SetMode(AnimMode.VAT);
            }
            GUI.backgroundColor = Color.white;
            GUILayout.EndHorizontal();

            GUILayout.Space(5);

            // 인스턴스 수 조절
            GUILayout.BeginHorizontal();
            GUILayout.Label("Instance Count:", GUILayout.Width(100));
            instanceCountInput = GUILayout.TextField(instanceCountInput, GUILayout.Width(60));

            if (GUILayout.Button("[ - ]", GUILayout.Width(50)))
            {
                if (int.TryParse(instanceCountInput, out int count))
                {
                    instanceCountInput = Mathf.Max(1, count - 10).ToString();
                }
            }

            if (GUILayout.Button("[ + ]", GUILayout.Width(50)))
            {
                if (int.TryParse(instanceCountInput, out int count))
                {
                    instanceCountInput = (count + 10).ToString();
                }
            }

            if (GUILayout.Button("Spawn", GUILayout.Width(60)))
            {
                if (int.TryParse(instanceCountInput, out int count))
                {
                    instanceCount = count;
                    SpawnAll();
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            // 성능 지표 표시
            GUILayout.Label($"현재 모드: {currentMode}");
            GUILayout.Label($"FPS: {currentFps:F1}   Frame: {frameTimeMs:F2}ms");
            GUILayout.Label($"Min: {minFps:F1}   Max: {maxFps:F1}   Avg: {avgFps:F1}");

            // 메모리
            long memoryBytes = System.GC.GetTotalMemory(false);
            float memoryMB = memoryBytes / (1024f * 1024f);
            GUILayout.Label($"Memory: {memoryMB:F1} MB");

            GUILayout.Space(10);

            // Reset Stats 버튼
            if (GUILayout.Button("Reset Stats", GUILayout.Height(25)))
            {
                ResetStats();
            }

            GUILayout.EndArea();

            // 토글 키 (H)
            if (Input.GetKeyDown(KeyCode.H))
            {
                showStats = !showStats;
            }
        }

        /// <summary>
        /// 애니메이션 모드 전환 및 그룹 활성화/비활성화
        /// </summary>
        private void SetMode(AnimMode mode)
        {
            currentMode = mode;
            ResetStats();

            // BoneAnimation 그룹
            foreach (var instance in boneInstances)
            {
                instance.SetActive(mode == AnimMode.BoneAnimation);
            }

            // VAT 그룹
            foreach (var instance in vatInstances)
            {
                instance.SetActive(mode == AnimMode.VAT);
            }
        }

        /// <summary>
        /// 모든 인스턴스를 그리드로 생성
        /// </summary>
        private void SpawnAll()
        {
            // 기존 인스턴스 제거
            foreach (var instance in boneInstances)
            {
                Destroy(instance);
            }
            boneInstances.Clear();

            foreach (var instance in vatInstances)
            {
                Destroy(instance);
            }
            vatInstances.Clear();

            // 기존 부모 제거
            if (boneAnimParent != null)
            {
                Destroy(boneAnimParent.gameObject);
            }
            if (vatAnimParent != null)
            {
                Destroy(vatAnimParent.gameObject);
            }

            if (boneAnimPrefab == null || vatAnimPrefab == null)
            {
                Debug.LogError("Bone or VAT prefab not assigned!");
                return;
            }

            // 부모 오브젝트 생성
            GameObject boneParentObj = new GameObject("BoneAnimation");
            boneParentObj.transform.SetParent(transform);
            boneAnimParent = boneParentObj.transform;

            GameObject vatParentObj = new GameObject("VAT");
            vatParentObj.transform.SetParent(transform);
            vatAnimParent = vatParentObj.transform;

            // 그리드 계산
            int cols = Mathf.CeilToInt(Mathf.Sqrt(instanceCount));
            float offset = -(cols * spacing / 2f);

            // 인스턴스 생성
            int created = 0;
            for (int row = 0; row < cols && created < instanceCount; row++)
            {
                for (int col = 0; col < cols && created < instanceCount; col++)
                {
                    float x = offset + col * spacing;
                    float z = offset + row * spacing;
                    Vector3 spawnPos = new Vector3(x, 0, z);

                    // BoneAnimation 인스턴스
                    GameObject boneInstance = Instantiate(boneAnimPrefab, spawnPos, Quaternion.identity, boneAnimParent);
                    boneInstance.name = $"BoneAnim_{created}";
                    boneInstances.Add(boneInstance);

                    // VAT 인스턴스
                    GameObject vatInstance = Instantiate(vatAnimPrefab, spawnPos, Quaternion.identity, vatAnimParent);
                    vatInstance.name = $"VAT_{created}";
                    vatInstances.Add(vatInstance);
                    created++;
                }
            }

            // 초기 모드 설정
            SetMode(currentMode);
            ResetStats();

            Debug.Log($"Spawned {created} pairs of instances");
        }

        /// <summary>
        /// 성능 통계 초기화
        /// </summary>
        private void ResetStats()
        {
            fpsWindow.Clear();
            minFps = float.MaxValue;
            maxFps = 0f;
            avgFps = 0f;
        }
    }
}
