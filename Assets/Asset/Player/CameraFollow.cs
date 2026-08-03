using UnityEngine;

namespace Cainos.PixelArtTopDown_Basic
{
    public class CameraFollow : MonoBehaviour
    {
        private Transform target;
        public float lerpSpeed = 1.0f;
        private Vector3 offset;
        private Vector3 targetPos;

        private void Awake()
        {
            GameObject playerObj = GameObject.Find("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }

        private void Start()
        {
            if (target == null) return;
            transform.position = new Vector3(target.position.x, target.position.y, target.position.z - 10f);
            offset = transform.position - target.position;
        }

        private void Update()
        {
            if (target == null) return;

            targetPos = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, targetPos, lerpSpeed * Time.deltaTime);
        }
    }
}
