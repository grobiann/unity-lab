#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

namespace Grobiann.VertexAnimation
{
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

            // SkinnedMeshRenderer를 자식 오브젝트에서도 찾기
            SkinnedMeshRenderer skinRenderer = targetMesh.GetComponentInChildren<SkinnedMeshRenderer>();
            if (skinRenderer == null)
            {
                EditorUtility.DisplayDialog("Error", "SkinnedMeshRenderer not found on target mesh or its children", "OK");
                return;
            }

            Mesh sharedMesh = skinRenderer.sharedMesh;
            if (sharedMesh == null)
            {
                EditorUtility.DisplayDialog("Error", "Shared mesh not found", "OK");
                return;
            }

            int vertexCount = sharedMesh.vertexCount;
            int triangleCount = sharedMesh.triangles.Length;
            int subMeshCount = sharedMesh.subMeshCount;
            Debug.Log($"원본 메시: {vertexCount} vertices, {triangleCount} triangle indices, {subMeshCount} submeshes");
            int frameCount = Mathf.CeilToInt(clip.length * sampleRate);

            // 텍스처 크기 (2의 거듭제곱)
            int texWidth = NextPowerOfTwo(vertexCount);
            int texHeight = NextPowerOfTwo(frameCount);

            Debug.Log($"Baking VAT: {vertexCount} vertices, {frameCount} frames | TextureSize: {texWidth}x{texHeight}");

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
            Vector3[] allNormals = new Vector3[vertexCount * frameCount];

            for (int frame = 0; frame < frameCount; frame++)
            {
                // frame 0 = time 0, frame frameCount-1 = time clip.length (마지막 프레임이 정확히 끝에 도달)
                float time = (frameCount > 1) ? ((float)frame / (frameCount - 1)) * clip.length : 0f;

                // 애니메이션 시간 설정
                clip.SampleAnimation(targetMesh, time);

                // 현재 포즈로 메시 베이킹
                Mesh bakedMesh = new Mesh();
                skinRenderer.BakeMesh(bakedMesh, false);

                Vector3[] vertices = bakedMesh.vertices;
                Vector3[] normals = bakedMesh.normals;

                // 바운드 계산
                for (int v = 0; v < vertexCount; v++)
                {
                    Vector3 pos = vertices[v];
                    boundsMin = Vector3.Min(boundsMin, pos);
                    boundsMax = Vector3.Max(boundsMax, pos);
                    allVertices[frame * vertexCount + v] = pos;
                    allNormals[frame * vertexCount + v] = normals[v];
                }

                Object.DestroyImmediate(bakedMesh);

                if (frame % 10 == 0)
                {
                    EditorUtility.DisplayProgressBar("Baking VAT", $"Frame {frame}/{frameCount}", (float)frame / frameCount);
                }
            }

            EditorUtility.ClearProgressBar();

            // 디버그 로그
            Debug.Log($"Bounds Min: {boundsMin} | Max: {boundsMax} | Range: {boundsMax - boundsMin}");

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

                    // 범위 체크 (비정상 값 검출)
                    if (normalized.x < 0 || normalized.x > 1 ||
                        normalized.y < 0 || normalized.y > 1 ||
                        normalized.z < 0 || normalized.z > 1)
                    {
                        if (frame == 0 && v == 0)
                        {
                            Debug.LogWarning($"Vertex {v} Frame {frame}: Raw={pos}, Normalized={normalized} (out of [0,1] range!)");
                        }
                    }

                    // 범위 클램프 (안전성)
                    normalized = Vector3.ClampMagnitude(normalized, 1.0f);
                    normalized.x = Mathf.Clamp01(normalized.x);
                    normalized.y = Mathf.Clamp01(normalized.y);
                    normalized.z = Mathf.Clamp01(normalized.z);

                    // RGB에 위치 저장, Alpha는 1.0
                    Color color = new Color(normalized.x, normalized.y, normalized.z, 1.0f);
                    pixels[frame * texWidth + v] = color;
                }
            }

            // 빈 공간 채우기 (검은색으로 패딩)
            // 세로(프레임) 패딩: 검은색으로 채우기
            for (int frame = frameCount; frame < texHeight; frame++)
            {
                for (int v = 0; v < texWidth; v++)
                {
                    pixels[frame * texWidth + v] = Color.black;
                }
            }

            // 가로(버텍스) 패딩: 검은색으로 채우기
            for (int i = vertexCount; i < texWidth; i++)
            {
                for (int j = 0; j < texHeight; j++)
                {
                    pixels[j * texWidth + i] = Color.black;
                }
            }

            vatTexture.SetPixels(pixels);
            vatTexture.Apply();

            // 노멀 VAT 텍스처 생성 (normal.xyz → [0,1] 인코딩: normal * 0.5 + 0.5)
            Texture2D normalTexture = new Texture2D(texWidth, texHeight, TextureFormat.RGBAHalf, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = $"{targetMesh.name}_{clip.name}_NormalVAT"
            };

            Color[] normalPixels = new Color[texWidth * texHeight];
            for (int frame = 0; frame < frameCount; frame++)
            {
                for (int v = 0; v < vertexCount; v++)
                {
                    Vector3 n = allNormals[frame * vertexCount + v].normalized;
                    // [-1, 1] → [0, 1] 인코딩
                    normalPixels[frame * texWidth + v] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            }
            normalTexture.SetPixels(normalPixels);
            normalTexture.Apply();

            // VAT 텍스처 저장 (Mesh prefab별 폴더링)
            string outputDir = Path.Combine("Assets/VertexAnimation/Test/Characters", targetMesh.name, "Generated");
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // EXR로 저장 (32비트 float 정밀도 유지)
            string texturePath = Path.Combine(outputDir, $"{targetMesh.name}_{clip.name}_VAT.exr");
            byte[] exrData = vatTexture.EncodeToEXR(Texture2D.EXRFlags.OutputAsFloat);
            File.WriteAllBytes(texturePath, exrData);
            Object.DestroyImmediate(vatTexture);

            AssetDatabase.ImportAsset(texturePath);

            // TextureImporter 설정 (선형 스페이스, 비압축, maxTextureSize 제한 제거)
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(texturePath);
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = false;
            importer.filterMode = FilterMode.Point;
            importer.wrapModeU = TextureWrapMode.Clamp;
            importer.wrapModeV = TextureWrapMode.Clamp;
            importer.wrapModeW = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.crunchedCompression = false;
            importer.maxTextureSize = 16384;  // 고정 최대값 (크기 자동 축소 방지)

            // 플랫폼 설정: RGBAFloat 비압축 (최고 정밀도)
            TextureImporterPlatformSettings settings = new TextureImporterPlatformSettings
            {
                name = "Default",
                overridden = true,
                textureCompression = TextureImporterCompression.Uncompressed,
                format = TextureImporterFormat.RGBAFloat
            };
            importer.SetPlatformTextureSettings(settings);
            importer.SaveAndReimport();

            Texture2D savedTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            Debug.Log($"VAT Texture: {Path.GetFileName(texturePath)} | Size: {savedTexture.width}x{savedTexture.height} | Format: {savedTexture.format}");

            // 노멀 VAT 텍스처 저장
            string normalTexturePath = Path.Combine(outputDir, $"{targetMesh.name}_{clip.name}_NormalVAT.exr");
            byte[] normalExrData = normalTexture.EncodeToEXR(Texture2D.EXRFlags.OutputAsFloat);
            File.WriteAllBytes(normalTexturePath, normalExrData);
            Object.DestroyImmediate(normalTexture);

            AssetDatabase.ImportAsset(normalTexturePath);
            TextureImporter normalImporter = (TextureImporter)AssetImporter.GetAtPath(normalTexturePath);
            normalImporter.textureType = TextureImporterType.Default;
            normalImporter.sRGBTexture = false;
            normalImporter.filterMode = FilterMode.Point;
            normalImporter.wrapModeU = TextureWrapMode.Clamp;
            normalImporter.wrapModeV = TextureWrapMode.Clamp;
            normalImporter.mipmapEnabled = false;
            normalImporter.crunchedCompression = false;
            normalImporter.maxTextureSize = 16384;
            TextureImporterPlatformSettings normalSettings = new TextureImporterPlatformSettings
            {
                name = "Default",
                overridden = true,
                textureCompression = TextureImporterCompression.Uncompressed,
                format = TextureImporterFormat.RGBAFloat
            };
            normalImporter.SetPlatformTextureSettings(normalSettings);
            normalImporter.SaveAndReimport();

            Texture2D savedNormalTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(normalTexturePath);
            Debug.Log($"Normal VAT Texture: {Path.GetFileName(normalTexturePath)} | Size: {savedNormalTexture.width}x{savedNormalTexture.height}");

            // VATData ScriptableObject 생성 또는 업데이트 (GUID 유지)
            string dataPath = Path.Combine(outputDir, $"{targetMesh.name}_{clip.name}_VATData.asset");
            VATData vatData = AssetDatabase.LoadAssetAtPath<VATData>(dataPath);

            if (vatData == null)
            {
                // 첫 생성
                vatData = ScriptableObject.CreateInstance<VATData>();
                AssetDatabase.CreateAsset(vatData, dataPath);
                Debug.Log($"VATData created: {dataPath}");
            }
            else
            {
                // 기존 데이터 업데이트 (GUID 유지)
                Debug.Log($"VATData updated (GUID preserved): {dataPath}");
            }

            // 데이터 설정
            vatData.vatTexture = savedTexture;
            vatData.normalVATTexture = savedNormalTexture;
            vatData.frameCount = frameCount;
            vatData.animationDuration = clip.length;
            vatData.boundsMin = boundsMin;
            vatData.boundsMax = boundsMax;
            vatData.vertexCount = vertexCount;
            vatData.textureHeight = texHeight;  // 2의 거듭제곱 텍스처 높이 저장
            vatData.textureWidth = texWidth;    // 2의 거듭제곱 텍스처 가로폭 저장

            EditorUtility.SetDirty(vatData);
            AssetDatabase.SaveAssets();

            // Mesh asset 저장 (SV_VertexID 사용으로 인해 UV2 불필요)
            try
            {
                // 첫 프레임 포즈 메시 생성 및 저장
                Mesh meshCopy = new Mesh();
                meshCopy.name = sharedMesh.name;
                meshCopy.vertices = sharedMesh.vertices;
                meshCopy.normals = sharedMesh.normals;
                meshCopy.tangents = sharedMesh.tangents;
                meshCopy.uv = sharedMesh.uv;
                meshCopy.uv3 = sharedMesh.uv3;
                meshCopy.uv4 = sharedMesh.uv4;
                meshCopy.colors = sharedMesh.colors;
                meshCopy.bindposes = sharedMesh.bindposes;
                meshCopy.boneWeights = sharedMesh.boneWeights;

                // SubMesh 정보 복사 (눈, 몸체 등 여러 머테리얼 지원)
                meshCopy.subMeshCount = sharedMesh.subMeshCount;
                for (int i = 0; i < sharedMesh.subMeshCount; i++)
                {
                    meshCopy.SetTriangles(sharedMesh.GetTriangles(i), i);
                }

                Debug.Log($"메시 복사 완료: {meshCopy.vertexCount} vertices, {meshCopy.triangles.Length} triangle indices, {meshCopy.subMeshCount} submeshes");

                // Mesh asset 저장 (클립이름 제외 - 메시는 프리팹마다 동일)
                string meshPath = Path.Combine(outputDir, $"{targetMesh.name}_Mesh.asset");

                // 기존 메시가 있으면 업데이트 (GUID 유지, prefab 참조 유지)
                Mesh existingMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
                if (existingMesh != null)
                {
                    Debug.Log($"기존 메시 업데이트: {existingMesh.vertexCount} vertices");
                    existingMesh.Clear();
                    existingMesh.vertices = meshCopy.vertices;
                    existingMesh.normals = meshCopy.normals;
                    existingMesh.tangents = meshCopy.tangents;
                    existingMesh.uv = meshCopy.uv;
                    existingMesh.uv3 = meshCopy.uv3;
                    existingMesh.uv4 = meshCopy.uv4;
                    existingMesh.colors = meshCopy.colors;
                    existingMesh.bindposes = meshCopy.bindposes;
                    existingMesh.boneWeights = meshCopy.boneWeights;

                    existingMesh.subMeshCount = meshCopy.subMeshCount;
                    for (int i = 0; i < meshCopy.subMeshCount; i++)
                    {
                        existingMesh.SetTriangles(meshCopy.GetTriangles(i), i);
                    }

                    EditorUtility.SetDirty(existingMesh);
                }
                else
                {
                    AssetDatabase.CreateAsset(meshCopy, meshPath);
                    Debug.Log($"메시 생성됨: {meshPath}");
                }

                AssetDatabase.SaveAssets();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Could not create mesh copy: {e.Message}\n{e.StackTrace}");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"VAT 베이킹 완료 | Texture: {texturePath} | Data: {dataPath}");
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
}
#endif
