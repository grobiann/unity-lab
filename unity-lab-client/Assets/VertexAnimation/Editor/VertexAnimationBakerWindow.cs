#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Grobiann.VertexAnimation
{
    /// <summary>
    /// Vertex Animation Texture 베이킹 도구의 에디터 윈도우
    /// Tools > Graphics > VertexAnimationBaker 메뉴에서 접근 가능
    /// </summary>
    public class VertexAnimationBakerWindow : EditorWindow
    {
        private GameObject targetMesh;
        private AnimationClip animationClip;
        private int sampleRate = 30;

        [MenuItem("Tools/Graphics/VertexAnimationBaker")]
        public static void ShowWindow()
        {
            GetWindow<VertexAnimationBakerWindow>("VAT Baker");
        }

        private void OnGUI()
        {
            GUILayout.Label("Vertex Animation Texture Baker", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            // Mesh 선택
            targetMesh = (GameObject)EditorGUILayout.ObjectField(
                new GUIContent("Mesh (FBX/Prefab)", "fbx 또는 prefab 형식의 메시"),
                targetMesh,
                typeof(GameObject),
                false
            );

            // AnimationClip 선택
            animationClip = (AnimationClip)EditorGUILayout.ObjectField(
                new GUIContent("Animation Clip", "베이킹할 애니메이션"),
                animationClip,
                typeof(AnimationClip),
                false
            );

            // Sample Rate 슬라이더 (10-240)
            sampleRate = EditorGUILayout.IntSlider(
                new GUIContent("Sample Rate", "초당 샘플링 횟수"),
                sampleRate,
                10,
                240
            );

            EditorGUILayout.Space();

            // 정보 표시
            if (animationClip != null)
            {
                int totalFrames = Mathf.CeilToInt(animationClip.length * sampleRate);
                EditorGUILayout.HelpBox(
                    $"Clip Duration: {animationClip.length:F2}s\nTotal Frames: {totalFrames}",
                    MessageType.Info
                );
            }

            EditorGUILayout.Space();

            // Bake 버튼
            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("Bake Animation", GUILayout.Height(40)))
            {
                if (targetMesh != null && animationClip != null)
                {
                    VertexAnimationBaker.Bake(targetMesh, animationClip, sampleRate);
                }
                else
                {
                    EditorUtility.DisplayDialog("Error", "Please assign both Mesh and Animation Clip", "OK");
                }
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "베이킹된 VAT 데이터는 Assets/VertexAnimation/Generated/ 폴더에 저장됩니다.",
                MessageType.Info
            );
        }
    }
}
#endif
