using UnityEngine;
using System.Collections.Generic;

namespace Grobiann.VertexAnimation
{
    /// <summary>
    /// VAT(Vertex Animation Texture) 기반 애니메이션을 런타임에 재생하는 컴포넌트
    /// 여러 애니메이션 클립을 관리하고 전환 가능
    /// </summary>
    public class VATPlayer : MonoBehaviour
{
    [System.Serializable]
    public struct AnimationClip
    {
        public string name;
        public VATData vatData;
    }

    [SerializeField] private AnimationClip[] animationClips;
    [SerializeField] private int defaultClipIndex = 0;
    [SerializeField] private float speed = 1.0f;
    [SerializeField] private bool loop = true;

    // VATData별로 공유 Material을 캐싱 — 같은 VATData 인스턴스들이 동일 Material을 참조해야 GPU Instancing 배칭 가능
    private static readonly Dictionary<VATData, Material> s_sharedMaterials = new Dictionary<VATData, Material>();

    private Renderer meshRenderer;
    private MaterialPropertyBlock propertyBlock;
    private float currentTime = 0f;
    private int currentClipIndex = 0;
    private VATData currentVATData;

    private void Start()
    {
        if (animationClips == null || animationClips.Length == 0)
        {
            Debug.LogError("No animation clips assigned to VATPlayer!");
            return;
        }

        if (animationClips[defaultClipIndex].vatData == null)
        {
            Debug.LogError("Default animation clip VAT Data not assigned!");
            return;
        }

        meshRenderer = GetComponentInChildren<Renderer>();
        if (meshRenderer == null)
        {
            Debug.LogError("Renderer component not found on this object or its children!");
            return;
        }

        propertyBlock = new MaterialPropertyBlock();
        currentClipIndex = defaultClipIndex;
        PlayAnimation(defaultClipIndex);
    }

    private void UpdateVATProperties()
    {
        if (currentVATData == null || meshRenderer == null)
            return;

        // VATData별로 공유 Material을 가져오거나 새로 생성
        // 텍스처/바운드 등 공통 데이터는 sharedMaterial에 직접 설정 → 같은 VATData를 쓰는 인스턴스들이 동일 Material을 공유
        // MPB에 텍스처를 넣으면 per-instance로 인식돼 GPU Instancing 배칭이 깨지므로 이 방식 사용
        if (!s_sharedMaterials.TryGetValue(currentVATData, out Material sharedMat))
        {
            sharedMat = new Material(meshRenderer.sharedMaterial);
            sharedMat.SetTexture("_VATTex", currentVATData.vatTexture);
            if (currentVATData.normalVATTexture != null)
                sharedMat.SetTexture("_NormalVATTex", currentVATData.normalVATTexture);
            sharedMat.SetVector("_BoundsMin", currentVATData.boundsMin);
            sharedMat.SetVector("_BoundsMax", currentVATData.boundsMax);
            sharedMat.SetFloat("_TotalFrames", currentVATData.frameCount);
            sharedMat.SetFloat("_VertexCount", currentVATData.vertexCount);
            sharedMat.SetFloat("_AnimationDuration", currentVATData.animationDuration);
            sharedMat.SetFloat("_TextureHeight", currentVATData.textureHeight);
            sharedMat.SetFloat("_TextureWidth", currentVATData.textureWidth);
            s_sharedMaterials[currentVATData] = sharedMat;
        }

        // 모든 SubMesh에 동일한 공유 Material 적용
        int materialCount = meshRenderer.sharedMaterials.Length;
        var mats = new Material[materialCount];
        for (int i = 0; i < materialCount; i++)
            mats[i] = sharedMat;
        meshRenderer.sharedMaterials = mats;
    }

    private void Update()
    {
        if (currentVATData == null || meshRenderer == null)
            return;

        currentTime += Time.deltaTime * speed;

        // 루프 처리
        if (loop && currentTime > currentVATData.animationDuration)
        {
            currentTime -= currentVATData.animationDuration;
        }
        else if (!loop && currentTime > currentVATData.animationDuration)
        {
            currentTime = currentVATData.animationDuration;
        }

        // _CurrentTime만 MPB로 per-instance 전달 (셰이더에서 UNITY_DEFINE_INSTANCED_PROP으로 선언됨)
        meshRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat("_CurrentTime", currentTime);
        meshRenderer.SetPropertyBlock(propertyBlock);
    }

    /// <summary>
    /// 인덱스로 애니메이션 재생
    /// </summary>
    public void PlayAnimation(int clipIndex)
    {
        if (clipIndex < 0 || clipIndex >= animationClips.Length)
        {
            Debug.LogError($"Animation clip index {clipIndex} out of range!");
            return;
        }

        currentClipIndex = clipIndex;
        currentVATData = animationClips[clipIndex].vatData;
        currentTime = Random.Range(0f, currentVATData.animationDuration);
        UpdateVATProperties();
    }

    /// <summary>
    /// 이름으로 애니메이션 재생
    /// </summary>
    public void PlayAnimation(string clipName)
    {
        for (int i = 0; i < animationClips.Length; i++)
        {
            if (animationClips[i].name == clipName)
            {
                PlayAnimation(i);
                return;
            }
        }
        Debug.LogWarning($"Animation clip '{clipName}' not found!");
    }

    public void SetAnimationSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public void SetLoop(bool shouldLoop)
    {
        loop = shouldLoop;
    }

    public float GetCurrentTime() => currentTime;
    public float GetDuration() => currentVATData != null ? currentVATData.animationDuration : 0f;
    public string GetCurrentAnimationName() => currentClipIndex >= 0 && currentClipIndex < animationClips.Length ? animationClips[currentClipIndex].name : "None";
    }
}
