using UnityEngine;

/// <summary>
/// VAT(Vertex Animation Texture) 기반 애니메이션을 런타임에 재생하는 컴포넌트
/// </summary>
public class VATPlayer : MonoBehaviour
{
    [SerializeField] private VATData vatData;
    [SerializeField] private float speed = 1.0f;
    [SerializeField] private bool loop = true;

    private Renderer meshRenderer;
    private MaterialPropertyBlock propertyBlock;
    private float currentTime = 0f;

    private void Start()
    {
        if (vatData == null)
        {
            Debug.LogError("VAT Data not assigned to VATPlayer!");
            return;
        }

        meshRenderer = GetComponent<Renderer>();
        if (meshRenderer == null)
        {
            Debug.LogError("Renderer component not found!");
            return;
        }

        propertyBlock = new MaterialPropertyBlock();

        // VAT 셰이더에 필요한 데이터 설정
        meshRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetTexture("_VATTex", vatData.vatTexture);
        propertyBlock.SetVector("_BoundsMin", vatData.boundsMin);
        propertyBlock.SetVector("_BoundsMax", vatData.boundsMax);
        propertyBlock.SetFloat("_TotalFrames", vatData.frameCount);
        propertyBlock.SetFloat("_VertexCount", vatData.vertexCount);
        meshRenderer.SetPropertyBlock(propertyBlock);
    }

    private void Update()
    {
        if (vatData == null || meshRenderer == null)
            return;

        currentTime += Time.deltaTime * speed;

        // 루프 처리
        if (loop && currentTime > vatData.animationDuration)
        {
            currentTime -= vatData.animationDuration;
        }
        else if (!loop && currentTime > vatData.animationDuration)
        {
            currentTime = vatData.animationDuration;
        }

        // 현재 시간을 셰이더에 전달
        meshRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat("_CurrentTime", currentTime);
        meshRenderer.SetPropertyBlock(propertyBlock);
    }

    public void SetVATData(VATData data)
    {
        vatData = data;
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
    public float GetDuration() => vatData != null ? vatData.animationDuration : 0f;
}
