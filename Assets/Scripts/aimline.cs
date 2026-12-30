using UnityEngine;

using UnityEngine.InputSystem;

public class AimLine : MonoBehaviour
{
    public Transform firePoint;

    public float maxLength = 20f;

    public LayerMask wallLayer;

    private LineRenderer line;

    private Camera mainCam;

    void Awake()
    {
        line = GetComponent<LineRenderer>();

        line.positionCount = 2;
        line.useWorldSpace = true;

        mainCam = Camera.main;
    }

    void LateUpdate()
    {
        if(Mouse.current == null)
        {
            return;
        }
            Vector2 mouseScreen = Mouse.current.position.ReadValue();

            Vector3 mousePosition = mainCam.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, Mathf.Abs(mainCam.transform.position.z)));
            mousePosition.z = 0f;

            Vector2 direction = (mousePosition - firePoint.position).normalized;

            RaycastHit2D hit = Physics2D.Raycast(firePoint.position, direction, maxLength, wallLayer);

            Vector3 endPosition = (hit.collider != null) ? (Vector3)hit.point : firePoint.position + (Vector3)(direction * maxLength);
            
            line.SetPosition(0, firePoint.position);
            line.SetPosition(1, endPosition);
    
    }
}