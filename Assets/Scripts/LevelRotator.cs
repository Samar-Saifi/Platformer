using UnityEngine;
using UnityEngine.InputSystem;

public class LevelRotator : MonoBehaviour
{
    public float rotationSpeed = 50f;
    public float maxTiltAngle = 25f;

    private float tiltX;
    private float tiltZ;

    void Update()
    {
        float x = 0f;
        float z = 0f;

        if (Keyboard.current.wKey.isPressed)
            x = 1f;

        if (Keyboard.current.sKey.isPressed)
            x = -1f;

        if (Keyboard.current.aKey.isPressed)
            z = 1f;

        if (Keyboard.current.dKey.isPressed)
            z = -1f;

        tiltX += x * rotationSpeed * Time.deltaTime;
        tiltZ += z * rotationSpeed * Time.deltaTime;

        tiltX = Mathf.Clamp(tiltX, -maxTiltAngle, maxTiltAngle);
        tiltZ = Mathf.Clamp(tiltZ, -maxTiltAngle, maxTiltAngle);

        transform.rotation = Quaternion.Euler(tiltX, 0f, tiltZ);
    }
}
