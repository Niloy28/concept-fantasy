using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float playerMovementSpeed = 5f;

    private PlayerAnimationController leadingMemberAnimController;
    private PlayerInputs playerMovementController;
    private Rigidbody2D rb;
    private Vector2 moveData;

    private void Awake()
    {
        SetupPartyLeadingMember();
        SetupPlayerMovementControls();
    }

    private void SetupPartyLeadingMember()
    {
        for (int i = 1; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.GetComponent<SpriteRenderer>().enabled = false;
        }

        rb = GetComponent<Rigidbody2D>();
        leadingMemberAnimController = transform.GetChild(0).gameObject.GetComponent<PlayerAnimationController>();
    }

    private void Update()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        leadingMemberAnimController.SetParameters(moveData);
        rb.velocity = moveData * playerMovementSpeed;
    }

    private void SetupPlayerMovementControls()
    {
        playerMovementController = new PlayerInputs();

        playerMovementController.Overworld.Movement.performed += ctx => moveData = ctx.ReadValue<Vector2>();
        playerMovementController.Overworld.Movement.canceled += _ => moveData = Vector2.zero;
    }

    private void OnEnable()
    {
        playerMovementController.Enable();
    }

    private void OnDisable()
    {
        playerMovementController.Disable();
    }
}
