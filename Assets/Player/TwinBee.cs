
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float horizontalMargin = 0.08f;
    [SerializeField] float verticalMargin = 0.12f;

    [Header("Power Ups")]
    [SerializeField] float tripleShotAngle = 20f;

    private Vector2 rawMovement;
    private bool mustShot;
    private Camera mainCamera;
    private float tripleShotEndTime;

    public bool TripleShotActive =>
        Time.time < tripleShotEndTime;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += Onshot;
    }

    private void Update()
    {
        if (mustShot)
        {
            mustShot = false;
            Shoot();
        }

        transform.position +=
            (Vector3)(rawMovement * moveSpeed)
            * Time.deltaTime;

        LimitMovement();
    }

    private void Shoot()
    {
        if (Time.timeScale == 0f)
            return;
        AudioManager.Instance?.PlayPlayerShot();

        Instantiate(
            shotPrefab,
            shotPosition.position,
            Quaternion.identity
        );

        if (TripleShotActive)
        {
            Instantiate(
                shotPrefab,
                shotPosition.position,
                Quaternion.Euler(0, 0, tripleShotAngle)
            );

            Instantiate(
                shotPrefab,
                shotPosition.position,
                Quaternion.Euler(0, 0, -tripleShotAngle)
            );
        }
    }

    public void ActivateTripleShot(float duration)
    {
        tripleShotEndTime = Time.time + duration;

        Debug.Log("DISPARO TRIPLE ACTIVADO");
    }

    private void LimitMovement()
    {
        if (mainCamera == null)
            return;

        Vector3 position =
            mainCamera.WorldToViewportPoint(
                transform.position);

        position.x = Mathf.Clamp(
            position.x,
            horizontalMargin,
            1f - horizontalMargin);

        position.y = Mathf.Clamp(
            position.y,
            verticalMargin,
            1f - verticalMargin);

        transform.position =
            mainCamera.ViewportToWorldPoint(position);
    }

    private void OnDisable()
    {
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= Onshot;

        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void Onshot(InputAction.CallbackContext ctx)
   {
    if (Time.timeScale == 0f)
        return;

    mustShot = true;
   }
}
