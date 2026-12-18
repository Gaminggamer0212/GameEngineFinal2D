using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] InputAction playerControlls;
    [SerializeField] InputAction playerShoot;
    [SerializeField] float playerSpeed = 10f;
    [SerializeField] private BaseCharacter baseCharacter;
    Rigidbody2D rb;
    Collider2D collider;
    Vector2 moveDirection;
    
    
    private void OnEnable()
    {
        playerControlls.Enable();
        playerShoot.Enable();
    }

    private void OnDisable()
    {
        playerControlls.Disable();
        playerShoot.Disable();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        collider = GetComponent<Collider2D>();
        baseCharacter = GetComponent<BaseCharacter>();
    }

    // Update is called once per frame
    void Update()
    {
        moveDirection = playerControlls.ReadValue<Vector2>();

        if (playerShoot.triggered)
        {
            //Debug.Log("Shoot Pressed");
            baseCharacter.Shoot();
        }
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        rb.linearVelocity = playerSpeed *  moveDirection;
    }
}
