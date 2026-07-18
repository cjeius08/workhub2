using UnityEngine;

namespace ShihTzuFarm.CameraSystem
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 10f, -8f);
        public float followSmoothness = 8f;
        public float lookSmoothness = 10f;

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSmoothness * Time.deltaTime);

            Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, lookSmoothness * Time.deltaTime);
        }
    }
}
