using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Rigidbody playerRigidbody;

    public float movementSpeed = 20;

    private bool _isActive;

    public event Action<int> PlayerHealthChanged;

    public AudioSource takeDamageSound;

    public int heartCount = 3;

    public event Action<Enemy> CollidedWithEnemy;

    public void Initialize()
    {
    }

    public void StartGameplay()
    {
        _isActive = true;
    }

    public void FinishGameplay()
    {
        _isActive = false;
    }

    private void Update()
    {
        if (!_isActive)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            PlayerHealthChanged?.Invoke(--heartCount);
        }

        Attack();
    }

    private void FixedUpdate()
    {
        if (!_isActive)
            return;

        Move();
    }

    private void Move()
    {
        // Listen input and move player

        var horizontalInput = GameManager.Instance.inputManager.GetHorizontalInput();
        var verticalInput = GameManager.Instance.inputManager.GetVerticalInput();

        var input = new Vector3(horizontalInput, 0, verticalInput);
        playerRigidbody.MovePosition(transform.position + input * (Time.fixedDeltaTime * movementSpeed));

        if (input != Vector3.zero)
        {
            transform.forward = input;
        }
    }

    private void Attack()
    {
    }

    private void TakeDamage()
    {
        takeDamageSound.Play();

        heartCount--;
        PlayerHealthChanged?.Invoke(heartCount);
    }

    public void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.TryGetComponent<Enemy>(out var collidedEnemy))
        {
            CollidedWithEnemy?.Invoke(collidedEnemy);

            TakeDamage();
        }
    }
}