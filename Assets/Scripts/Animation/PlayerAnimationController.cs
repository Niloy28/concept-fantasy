using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    
    public void SetParameters(Vector2 moveData)
    {
        float xData = moveData.x;
        float yData = moveData.y;

        /*
         * The diagonal movements will play the up or down animation.
         */
        animator.SetBool("isMovingVertically", yData != 0);
        animator.SetBool("isMoving", xData != 0 || yData != 0);
        animator.SetFloat("xSpeed", xData);
        animator.SetFloat("ySpeed", yData);
    }

    public void StopAnimation()
    {
        animator.SetBool("isMovingVertically", false);
        animator.SetBool("isMoving", false);
        animator.SetFloat("xSpeed", 0.0f);
        animator.SetFloat("ySpeed", 0.0f);
    }
}
