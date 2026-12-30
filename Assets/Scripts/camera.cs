using UnityEngine;
using UnityEngine.InputSystem;

public class CameraTarget : MonoBehaviour
{
    public Transform player;

    public float lookAheadDistance = 2.5f;

    public float smoothSpeed = 8f;

    private Camera mainCam;

    void Awake()
    {
        mainCam = Camera.main;
    }

    void LateUpdate()
    {
        Vector2 mouseScreen = Mouse.current.position.ReadValue();

        Vector3 mousePos = mainCam.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, Mathf.Abs(mainCam.transform.position.z)));

        mousePos.z = 0f;

        Vector3 direction = (mousePos - player.position).normalized;

        Vector3 targetPos = player.position + direction * lookAheadDistance;

        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed*Time.deltaTime);
    }
}