using UnityEngine;

/// <summary>
/// 베이킹된 Vertex Animation Texture 데이터를 저장하는 ScriptableObject
/// </summary>
public class VATData : ScriptableObject
{
    [SerializeField] public Texture2D vatTexture;
    [SerializeField] public int frameCount;
    [SerializeField] public float animationDuration;
    [SerializeField] public Vector3 boundsMin;
    [SerializeField] public Vector3 boundsMax;
    [SerializeField] public int vertexCount;
}
