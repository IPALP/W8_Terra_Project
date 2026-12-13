using UnityEngine;

public class BoothCamera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
        public float sensitivity = 2f;
        public float yawLimit = 70f;
        public float pitchMin = -60f;
        public float pitchMax = 30f;
        public bool lookEnabled = true;

        float yaw;
        float pitch;

    public void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if(!lookEnabled) return;

        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;

        yaw = Mathf.Clamp(yaw, -yawLimit, yawLimit);
        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);

        transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
