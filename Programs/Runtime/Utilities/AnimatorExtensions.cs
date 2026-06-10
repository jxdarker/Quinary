using UnityEngine;

public static class AnimatorExtensions
{
    public static bool CanAction(this Animator animator)
    {
        var animatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
        return animatorStateInfo.IsName("Idle") ||
               animatorStateInfo.IsName("Run") ||
               animatorStateInfo.IsName("Walk");
    }
}
