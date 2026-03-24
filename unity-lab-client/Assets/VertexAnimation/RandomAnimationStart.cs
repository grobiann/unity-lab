using UnityEngine;

namespace Grobiann.VertexAnimation
{
    /// <summary>
    /// Animator를 랜덤 타임으로 시작시키는 컴포넌트
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class RandomAnimationStart : MonoBehaviour
    {
        private void OnEnable()
        {
            Animator animator = GetComponent<Animator>();
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            animator.Play(stateInfo.fullPathHash, 0, Random.Range(0f, 1f));
        }
    }
}
