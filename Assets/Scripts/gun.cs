using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGun : MonoBehaviour
{
    public Transform pistolPivot;

    private Camera mainCam;

    private Vector3 baseScale;

    private Quaternion pistolBaseRot;

    private bool facingRight = true;

    void Awake()
    {
        mainCam = Camera.main;
        baseScale = transform.localScale;
        pistolBaseRot = pistolPivot.localRotation;
    }

    void Update()
    {
        var mouse = Mouse.current;
        Vector3 aimWorldPos = GetAimWorldPos(mouse.position.ReadValue());
        
        UpdateFacing(aimWorldPos.x);

        AimPivot(pistolPivot, pistolBaseRot, aimWorldPos, false);
    }

    private Vector3 GetAimWorldPos(Vector2 screenPos)
    {
        float depth = Mathf.Abs(mainCam.transform.position.z);
        Vector3 world = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
        world.z = 0f;
        
        return world;
    }

    private void UpdateFacing(float targetX)
    {
        float deltaX = targetX - transform.position.x;

        if (Mathf.Abs(deltaX) <= 0.05f)
        {
            return;
        }

        facingRight = deltaX > 0f;
        float dirSign = facingRight ? 1f : -1f;
        transform.localScale = new Vector3(Mathf.Abs(baseScale.x) * dirSign, baseScale.y, baseScale.z);
    }

    private void AimPivot(Transform pivot, Quaternion restRot, Vector3 target, bool flipArt)
    {

        Vector2 dir = (target - pivot.position).normalized;
        float localX = facingRight ? dir.x : -dir.x;
        float angle = Mathf.Atan2(dir.y, localX) * Mathf.Rad2Deg;

        if (flipArt){
            angle += 180f;
        }

        pivot.localRotation = Quaternion.Euler(0f, 0f, angle) * restRot;
    }
}