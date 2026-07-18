using UnityEngine;

namespace ShihTzuFarm.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 4f;
        public float runSpeed = 7f;
        public float rotationSpeed = 12f;
        public float gravity = -20f;

        [Header("Animation")]
        public Animator animator;

        private CharacterController controller;
        private Vector3 verticalVelocity;

        public float CollectionRangeBonus { get; private set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Move();
        }

        private void Move()
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            Vector3 input = new Vector3(horizontal, 0f, vertical).normalized;

            bool isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            float speed = isRunning ? runSpeed : walkSpeed;
            Vector3 movement = input * speed;

            if (input.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(input, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f)
            {
                verticalVelocity.y = -1f;
            }

            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move((movement + verticalVelocity) * Time.deltaTime);

            if (animator != null)
            {
                animator.SetFloat("Speed", input.magnitude * (isRunning ? 2f : 1f));
                animator.SetBool("IsRunning", isRunning && input.sqrMagnitude > 0.01f);
            }
        }

        public void IncreaseWalkSpeed(float amount)
        {
            walkSpeed += amount;
            runSpeed += amount;
        }

        public void IncreaseCollectionRange(float amount)
        {
            CollectionRangeBonus += amount;
        }
    }
}
