using UnityEngine;

namespace Grobiann.VertexAnimation
{
    /// <summary>
    /// 베이킹된 Vertex Animation Texture 데이터를 저장하는 ScriptableObject
    /// </summary>
    public class VATData : ScriptableObject
    {
        public Texture2D vatTexture;
        public Texture2D normalVATTexture;
        public int frameCount;
        public float animationDuration;
        public Vector3 boundsMin;
        public Vector3 boundsMax;
        public int vertexCount;
        public int textureHeight;  // 2의 거듭제곱 크기 (1024, 2048 등)
        public int textureWidth;   // 2의 거듭제곱 크기 (1024, 2048 등)
    }
}
