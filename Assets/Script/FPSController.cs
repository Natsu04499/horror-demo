using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPSController : MonoBehaviour
{
    private float speed = 10.06f;
    private float sprintSpeed = 15.2f;
    private float sensitivity = 2f;
    private float jumpForce = 2f;
    private float gravity = 50f;
    private float maxStamina = 3f;
    private float staminaRecoveryRate = 1f;

    private CharacterController controller;
    private Transform playerCamera;
    private float rotationX = 0f;
    private Vector3 velocity;
    private bool isGrounded;
    private float currentStamina;
    private bool isSprinting;

    // Accroupissement
    private float originalHeight;
    private float crouchHeight = 1f;
    private float crouchSpeed = 2.5f;
    private bool isCrouching = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerCamera = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;

        originalHeight = controller.height;
        currentStamina = maxStamina;
    }

    void Update()
    {
        // Vérifier si le joueur touche le sol
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Déplacement du joueur
        float moveX = Input.GetAxis("Horizontal") * speed;
        float moveZ = Input.GetAxis("Vertical") * speed;
        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        // Gestion du sprint
        if (Input.GetKey(KeyCode.LeftShift) && currentStamina > 0)
        {
            isSprinting = true;
            speed = sprintSpeed;
            currentStamina -= Time.deltaTime;
        }
        else
        {
            isSprinting = false;
            speed = isCrouching ? crouchSpeed : 5f;
            if (currentStamina < maxStamina)
            {
                currentStamina += staminaRecoveryRate * Time.deltaTime;
            }
        }

        controller.Move(move * Time.deltaTime);

        // Gestion du saut
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * 2f * gravity);
        }

        // Gestion de la gravité
        velocity.y -= gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Gestion de l'accroupissement (toggle)
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching;
            if (isCrouching)
            {
                controller.height = crouchHeight;
                speed = crouchSpeed;
            }
            else
            {
                controller.height = originalHeight;
                speed = 5f; 
            }
        }

        // Rotation de la caméra (vue FPS)
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);

        playerCamera.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.Rotate(Vector3.up * mouseX);
    }
}
