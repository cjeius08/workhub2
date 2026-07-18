using ShihTzuFarm.Core;
using ShihTzuFarm.Player;
using UnityEngine;

namespace ShihTzuFarm.Resources
{
    [RequireComponent(typeof(Collider))]
    public class CollectibleItem : MonoBehaviour
    {
        public string itemName = "Apple";
        public int amount = 1;
        public AudioClip pickupSound;
        public float basePickupRange = 1.4f;

        [Header("Juice")]
        public float spinSpeed = 80f;
        public float bounceHeight = 0.15f;
        public float bounceSpeed = 4f;

        private Vector3 startPosition;
        private AudioSource audioSource;
        private ResourceSpawner spawner;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            startPosition = transform.position;
            audioSource = FindObjectOfType<AudioSource>();
        }

        private void Update()
        {
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
            float bounce = Mathf.Sin(Time.time * bounceSpeed) * bounceHeight;
            transform.position = startPosition + Vector3.up * bounce;
        }

        private void OnTriggerEnter(Collider other)
        {
            TryCollect(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryCollect(other);
        }

        private void TryCollect(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            PlayerController player = other.GetComponent<PlayerController>();
            float allowedRange = basePickupRange + (player != null ? player.CollectionRangeBonus : 0f);
            if (Vector3.Distance(transform.position, other.transform.position) > allowedRange)
            {
                return;
            }

            InventoryManager inventory = GameManager.Instance?.inventoryManager;
            if (inventory != null && inventory.TryAddItem(itemName, amount))
            {
                if (pickupSound != null && audioSource != null)
                {
                    audioSource.PlayOneShot(pickupSound);
                }

                if (spawner != null)
                {
                    spawner.NotifyCollected(gameObject);
                }
                else
                {
                    gameObject.SetActive(false);
                }
            }
        }

        public void SetSpawner(ResourceSpawner owner)
        {
            spawner = owner;
        }
    }
}
