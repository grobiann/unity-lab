#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Vertex Animation Texture 베이킹 로직
/// AnimationClip의 메시 포즈를 텍스처에 저장하여 GPU에서 재생 가능하게 함
/// </summary>
public static class VertexAnimationBaker
{
    public static void Bake(GameObject targetMesh, AnimationClip clip, int sampleRate)
    {
        if (targetMesh == null)
        {
            EditorUtility.DisplayDialog("Error", "Target mesh not assigned", "OK");
            return;
        }

        if (clip == null)
        {
            EditorUtility.DisplayDialog("Error", "Animation clip not assigned", "OK");
            return;
        }

        SkinnedMeshRenderer skinRenderer = targetMesh.GetComponent<SkinnedMeshRenderer>();
        if (skinRenderer == null)
        {
            EditorUtility.DisplayDialog("Error", "SkinnedMeshRenderer not found on target mesh", "OK");
            return;
        }

        Mesh sharedMesh = skinRenderer.sharedMesh;
        if (sharedMesh == null)
        {
            EditorUtility.DisplayDialog("Error", "Shared mesh not found", "OK");
            return;
        }

        int vertexCount = sharedMesh.vertexCount;
        int frameCount = Mathf.CeilToInt(clip.length * sampleRate);

        Debug.Log($"Baking VAT: {vertexCount} vertices, {frameCount} frames");

        // 텍스처 크기 (2의 거듭제곱)
        int texWidth = NextPowerOfTwo(vertexCount);
        int texHeight = NextPowerOfTwo(frameCount);

        // VAT 텍스처 생성 (RGBAHalf로 정밀도 확보)
        Texture2D vatTexture = new Texture2D(texWidth, texHeight, TextureFormat.RGBAHalf, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            name = $"{targetMesh.name}_{clip.name}_VAT"
        };

        Vector3 boundsMin = Vector3.positiveInfinity;
        Vector3 boundsMax = Vector3.negativeInfinity;

        // 모든 프레임 샘플링 및 바운드 계산
        Vector3[] allVertices = new Vector3[vertexCount * frameCount];

        for (int frame = 0; frame < frameCount; frame++)
        {
            float time = (frame / (float)sampleRate);

            // 애니메이션 시간 설정
            clip.SampleAnimation(targetMesh, time);

            // 현재 포즈로 메시 베이킹
            Mesh bakedMesh = new Mesh();
            skinRenderer.BakeMesh(bakedMesh, false);

            Vector3[] vertices = bakedMesh.vertices;

            // 바운드 계산
            for (int v = 0; v < vertexCount; v++)
            {
                Vector3 pos = vertices[v];
                boundsMin = Vector3.Min(boundsMin, pos);
                boundsMax = Vector3.Max(boundsMax, pos);
                allVertices[frame * vertexCount + v] = pos;
            }

            Object.DestroyImmediate(bakedMesh);

            if (frame % 10 == 0)
            {
                EditorUtility.DisplayProgressBar("Baking VAT", $"Frame {frame}/{frameCount}", (float)frame / frameCount);
            }
        }

        EditorUtility.ClearProgressBar();

        // 정규화 범위 설정 (작은 오프셋으로 안정성 확보)
        Vector3 range = boundsMax - boundsMin;
        if (range.magnitude < 0.001f)
        {
            boundsMax = boundsMin + Vector3.one * 0.1f;
            range = boundsMax - boundsMin;
        }

        // 텍스처에 데이터 저장
        Color[] pixels = new Color[texWidth * texHeight];

        for (int frame = 0; frame < frameCount; frame++)
        {
            for (int v = 0; v < vertexCount; v++)
            {
                Vector3 pos = allVertices[frame * vertexCount + v];
                // 정규화: [min, max] → [0, 1]
                Vector3 normalized = new Vector3(
                    (pos.x - boundsMin.x) / range.x,
                    (pos.y - boundsMin.y) / range.y,
                    (pos.z - boundsMin.z) / range.z
                );

                // RGB에 위치 저장, Alpha는 1.0
                Color color = new Color(normalized.x, normalized.y, normalized.z, 1.0f);
                pixels[frame * texWidth + v] = color;
            }
        }

        // 빈 공간 채우기 (텍스처가 2의 거듭제곱으로 패딩됨)
        for (int i = vertexCount; i < texWidth; i++)
        {
            for (int j = 0; j < texHeight; j++)
            {
                pixels[j * texWidth + i] = Color.black;
            }
        }

        for (int frame = frameCount; frame < texHeight; frame++)
        {
            for (int v = 0; v < texWidth; v++)
            {
                pixels[frame * texWidth + v] = Color.black;
            }
        }

        vatTexture.SetPixels(pixels);
        vatTexture.Apply();

        // VAT 텍스처 저장
        string outputDir = "Assets/VertexAnimation/Generated";
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        string texturePath = Path.Combine(outputDir, $"{targetMesh.name}_{clip.name}_VAT.exr");
        byte[] exrData = vatTexture.EncodeToEXR();
        File.WriteAllBytes(texturePath, exrData);
        Object.DestroyImmediate(vatTexture);

        AssetDatabase.ImportAsset(texturePath);
        Texture2D savedTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);

        // VATData ScriptableObject 생성
        VATData vatData = ScriptableObject.CreateInstance<VATData>();
        vatData.vatTexture = savedTexture;
        vatData.frameCount = frameCount;
        vatData.animationDuration = clip.length;
        vatData.boundsMin = boundsMin;
        vatData.boundsMax = boundsMax;
        vatData.vertexCount = vertexCount;

        string dataPath = Path.Combine(outputDir, $"{targetMesh.name}_{clip.name}_VATData.asset");
        AssetDatabase.CreateAsset(vatData, dataPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Success", $"VAT baked successfully!\nTexture: {texturePath}\nData: {dataPath}", "OK");
    }

    private static int NextPowerOfTwo(int value)
    {
        value--;
        value |= value >> 1;
        value |= value >> 2;
        value |= value >> 4;
        value |= value >> 8;
        value |= value >> 16;
        return value + 1;
    }
}
#endif
