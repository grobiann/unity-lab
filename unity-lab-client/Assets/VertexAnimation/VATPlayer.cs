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

        // 모든 머테리얼(SubMesh)에 VAT 데이터 설정
        // sharedMaterials: 원본 머테리얼 참조 (materials 사용 시 인스턴스 복사 생성 → GPU Instancing 파괴)
        int materialCount = meshRenderer.sharedMaterials.Length;
        for (int i = 0; i < materialCount; i++)
        {
            meshRenderer.GetPropertyBlock(propertyBlock, i);
            propertyBlock.SetTexture("_VATTex", currentVATData.vatTexture);
            if (currentVATData.normalVATTexture != null)
                propertyBlock.SetTexture("_NormalVATTex", currentVATData.normalVATTexture);
            propertyBlock.SetVector("_BoundsMin", currentVATData.boundsMin);
            propertyBlock.SetVector("_BoundsMax", currentVATData.boundsMax);
            propertyBlock.SetFloat("_TotalFrames", currentVATData.frameCount);
            propertyBlock.SetFloat("_VertexCount", currentVATData.vertexCount);
            propertyBlock.SetFloat("_AnimationDuration", currentVATData.animationDuration);
            propertyBlock.SetFloat("_TextureHeight", currentVATData.textureHeight);
            propertyBlock.SetFloat("_TextureWidth", currentVATData.textureWidth);
            meshRenderer.SetPropertyBlock(propertyBlock, i);
        }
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

        // 현재 시간을 모든 머테리얼에 전달
        int materialCount = meshRenderer.sharedMaterials.Length;
        for (int i = 0; i < materialCount; i++)
        {
            meshRenderer.GetPropertyBlock(propertyBlock, i);
            propertyBlock.SetFloat("_CurrentTime", currentTime);
            meshRenderer.SetPropertyBlock(propertyBlock, i);
        }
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
