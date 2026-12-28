using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGun : MonoBehaviour
{
    public Transform pistolPivot;

    private Camera mainCam;

    private Vector3 baseScale;

    private Quaternion pistolBaseRot;

    private bool facingRight = true;

    public Transform pistolMuzzle;

    public GameObject projectilePrefab;

    public float projectileSpeed = 30f;

    public float pistolCooldown=0.15f;

    public float pistolKickback = 8f;

    public float pistolControlLock = 0.1f;

    private PlayerMove movement;

    private float nextPistolTime;

    

    void Awake()
    {
        mainCam = Camera.main;
        baseScale = transform.localScale;
        pistolBaseRot = pistolPivot.localRotation;
        movement = GetComponent<PlayerMove>();
    }

    void Update()
    {
        var mouse = Mouse.current;
        Vector3 aimWorldPos = GetAimWorldPos(mouse.position.ReadValue());
        
        UpdateFacing(aimWorldPos.x);

        AimPivot(pistolPivot, pistolBaseRot, aimWorldPos, false);

        if(mouse.leftButton.wasPressedThisFrame && Time.time >= nextPistolTime)
        {
            ShootPistol(aimWorldPos);
        }
    }

    void ShootPistol(Vector3 target)
    {
        nextPistolTime = Time.time + pistolCooldown;

        Vector3 origin = pistolMuzzle.position;

        Vector2 shotDir = (target - origin).normalized;

        SpawnProjectile(origin, shotDir);
        movement?.AddRecoil(-shotDir*pistolKickback, pistolControlLock);
    }

    private void SpawnProjectile(Vector3 position, Vector2 direction)
    {
        if(projectilePrefab != null)
        {
            return;
        }

        GameObject shot = Instantiate(projectilePrefab, position, Quaternion.identity);

        shot.transform.right = direction;

        
        if(shot.TryGetComponent(out Rigidbody2D body))
        {
            body.linearVelocity = direction * projectileSpeed;
        }

        Destroy(shot, 3.5f);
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