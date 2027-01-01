using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class PlayerGun : MonoBehaviour
{
    public Transform pistolPivot;

    private Camera mainCam;

    private Vector3 baseScale;

    private Quaternion pistolBaseRot;

    private bool facingRight = true;

    // pistol variables
    public Transform pistolMuzzle;

    public GameObject projectilePrefab;

    public float projectileSpeed = 30f;

    public float pistolCooldown=0.15f;

    public float pistolRecoil = 8f;

    public float pistolRange = 3.5f;

    public float pistolControlLock = 0.1f;

    private PlayerMove movement;

    private float nextPistolTime;

    // shotgun variables
    public Transform shotgunPivot;

    public Transform shotgunMuzzle;

    public bool flipShotgunArt = true;

    public float shotgunCooldown = 0.2f;

    public float shotgunRecoil = 12f;

    public float shotgunControlLock = 0.15f;

    public int shotgunPellets = 6;

    public float shotgunSpread = 30f;

    public float shotgunRange= 0.3f;
    private float nextShotgunTime;

    private Quaternion shotgunBaseRot;

    private float shotgunPoseTimer;

    //Ammo and reload
    public int maxPistolAmmo = 8;

    public int maxShotgunAmmo = 3;

    private int pistolAmmoLeft;

    private int shotgunAmmoLeft;

    public AudioClip reloadSound;

    public ammoUI ammoUi;
    private CinemachineImpulseSource impulse;
    

    //Sound effects
    public AudioClip pistolSound;
    public AudioClip shotgunSound;

    void Awake()
    {
        mainCam = Camera.main;
        baseScale = transform.localScale;
        pistolBaseRot = pistolPivot.localRotation;
        shotgunBaseRot = shotgunPivot.localRotation;
        movement = GetComponent<PlayerMove>();
        RefillAmmo();
        ammoUi?.UpdateAmmo(shotgunAmmoLeft, pistolAmmoLeft);
        impulse = GetComponent<CinemachineImpulseSource>();
    }

    void Update()
    {
        var mouse = Mouse.current;
        Vector3 aimWorldPos = GetAimWorldPos(mouse.position.ReadValue());
        
        UpdateFacing(aimWorldPos.x);

        AimGun(pistolPivot, pistolBaseRot, aimWorldPos, false);

        if(mouse.leftButton.wasPressedThisFrame && Time.time >= nextPistolTime && pistolAmmoLeft>0)
        {
            ShootPistol(aimWorldPos);
        }

        else if(mouse.rightButton.wasPressedThisFrame && Time.time >= nextShotgunTime && shotgunAmmoLeft>0)
        {
            ShootShotgun(aimWorldPos);
        }

        if(shotgunPoseTimer > 0f)
        {
            shotgunPoseTimer -= Time.deltaTime;

            if(shotgunPoseTimer <= 0f)
            {
                shotgunPivot.localRotation = shotgunBaseRot;
            }
        }

        if(movement.isGrounded && (pistolAmmoLeft < maxPistolAmmo || shotgunAmmoLeft < maxShotgunAmmo))
        {
            RefillAmmo();
            ammoUi?.PlayRefillFeedBack(shotgunAmmoLeft, pistolAmmoLeft);
            SoundPlayer.instance?.Play(reloadSound, 0.8f);
        }

        
    }

    private void RefillAmmo() //refills the ammo as soon as the player touches the ground again
    {
        pistolAmmoLeft = maxPistolAmmo;
        shotgunAmmoLeft = maxShotgunAmmo;
    }

    void ShootPistol(Vector3 target) //pistol handler
    {
        nextPistolTime = Time.time + pistolCooldown;

        pistolAmmoLeft--;

        Vector3 origin = pistolMuzzle.position;

        Vector2 shotDirection = (target - origin).normalized;

        impulse.GenerateImpulse(0.05f);

        SoundPlayer.instance?.Play(pistolSound, 0.9f);

        SpawnProjectile(origin, shotDirection, pistolRange);
       
         movement?.AddRecoil(-shotDirection*pistolRecoil, pistolControlLock);
        ammoUi?.UpdateAmmo(shotgunAmmoLeft, pistolAmmoLeft);
    }

    private void ShootShotgun(Vector3 target) //shotgun handler
    {
        nextShotgunTime = Time.time + shotgunCooldown;

        shotgunAmmoLeft--;

        shotgunPoseTimer = 0.35f;

        AimGun(shotgunPivot, shotgunBaseRot, target, flipShotgunArt);

        Vector3 origin = shotgunMuzzle.position;
        Vector2 centerDir = (target - origin).normalized;

        impulse.GenerateImpulse(0.35f);

        SoundPlayer.instance?.Play(shotgunSound, 0.85f);

        float step = shotgunSpread / shotgunPellets;
        float start = -shotgunSpread * 0.5f;

        for (int i = 0; i < shotgunPellets; i++)
        {
            float jitter = Random.Range(-step * 0.5f, step * 0.5f);

            float angleOffset = start + (i + 0.5f) * step + jitter;

            Vector2 pelletDirection = Quaternion.Euler(0f, 0f, angleOffset) * centerDir;

            SpawnProjectile(origin, pelletDirection, shotgunRange);
        }

        movement?.AddRecoil(-centerDir * shotgunRecoil, shotgunControlLock);
    
        ammoUi?.UpdateAmmo(shotgunAmmoLeft, pistolAmmoLeft);
    }

    private void SpawnProjectile(Vector3 position, Vector2 direction, float lifetime) //bullet spawn handler
    {

        GameObject shot = Instantiate(projectilePrefab, position, Quaternion.identity);

        shot.transform.right = direction;

        
        if(shot.TryGetComponent(out Rigidbody2D body))
        {
            body.linearVelocity = direction * projectileSpeed;
        }

        Destroy(shot, lifetime);
    }
    private Vector3 GetAimWorldPos(Vector2 screenPos) //Mouse position to world position
    {
        float depth = Mathf.Abs(mainCam.transform.position.z);
        Vector3 world = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
        world.z = 0f;
        
        return world;
    }

    private void UpdateFacing(float targetX) //player facing direction according to mouse position
    {
        float deltaX = targetX - transform.position.x;

        if (Mathf.Abs(deltaX) <= 0.05f)
        {
            return;
        }

        facingRight = deltaX > 0f;
        float dirSign = facingRight ? 1f : -1f;
        // pistolMuzzle.localScale = new Vector3(Mathf.Abs(baseScale.x) * dirSign,1, 1);
        
        transform.localScale = new Vector3(Mathf.Abs(baseScale.x) * dirSign, baseScale.y, baseScale.z);
    }

    private void AimGun(Transform gun, Quaternion restRot, Vector3 target, bool flipArt)
    { // Aims the gun towards the target position.
        

        Vector2 dir = (target - gun.position).normalized;
        float localX = facingRight ? dir.x : -dir.x;
        float angle = Mathf.Atan2(dir.y, localX) * Mathf.Rad2Deg;

        if (flipArt){
            angle += 180f;
        }

        gun.localRotation = Quaternion.Euler(0f, 0f, angle) * restRot;
    }


}