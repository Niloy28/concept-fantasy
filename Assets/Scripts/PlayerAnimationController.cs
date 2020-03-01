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
        if (xData != 0 || yData != 0)
        {
            animator.SetBool("isMovingVertically", yData != 0);
        }

        animator.SetBool("isMoving", xData != 0 || yData != 0);
        animator.SetFloat("xSpeed", xData);
        animator.SetFloat("ySpeed", yData);
    }
}
