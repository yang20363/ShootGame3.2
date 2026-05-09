using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float lookSpeedX = 2f;
    public float lookSpeedY = 2f;
    public Transform playerBody;
    public Camera playerCamera;
    public Transform gunBarrel;
    public GameObject bulletPrefab;
    public float bulletSpeed = 20f;
    public float shootRate = 0.5f;
    private float nextShootTime = 0f;
    private float xRotation = 0f;

    public Image hpImg;
    public float hpValue = 100f;

    public GameObject gameOver;

    public int shotgunPellets = 1;

    private bool isShooting = false;

    public GameObject bullet2;

    public int enemy = 10;
    public GameObject gameWin;

    public AudioSource hitAudio;

    public GameObject gun;

    // ====================== 枪支抖动 ======================
    public float recoilPosition = 0.1f;
    public float recoilRotation = 5f;
    public float recoilSpeed = 10f;
    private Vector3 gunOriginalPos;
    private Vector3 gunOriginalRot;

    // ====================== 手榴弹新增 ======================
    public GameObject grenade;       // 手雷预制体
    public float throwForce = 15f;   // 投掷力度
    public float throwUpForce = 3f;  // 向上抛的力度（抛物线）
    public float throwCooldown = 1f; // 投掷冷却
    private float nextThrowTime = 0f;

    public int grenadeNum = 0; // 手榴弹数量

    // ====================== 加速功能 ======================
    public float speedBoost = 1.8f; // 加速倍数（1.8=180%）
    public float boostDuration = 5f; // 加速持续时间
    private bool isBoosted = false; // 是否正在加速

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        grenade = Resources.Load<GameObject>("M26");
        if (gun != null)
        {
            gunOriginalPos = gun.transform.localPosition;
            gunOriginalRot = gun.transform.localEulerAngles;
        }
    }

    void Update()
    {
        // 视角
        float mouseX = Input.GetAxis("Mouse X") * lookSpeedX;
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeedY;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);

        // 移动
        float moveX = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        float moveZ = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        transform.Translate(move, Space.World);

        // 射击
        if (Input.GetMouseButton(0) && Time.time >= nextShootTime && !isShooting)
        {
            Shoot();
            nextShootTime = Time.time + shootRate;
        }

     
        if (Input.GetKeyDown(KeyCode.F) && Time.time >= nextThrowTime && grenade != null && grenadeNum > 0)
        {
            ThrowGrenade();
            grenadeNum--; // 扔一个减1
            nextThrowTime = Time.time + throwCooldown;
        }
    }

    void ThrowGrenade()
    {
        GameObject newGrenade = Instantiate(grenade, gunBarrel.position, playerCamera.transform.rotation);
        Rigidbody rb = newGrenade.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 throwDir = playerCamera.transform.forward * throwForce + Vector3.up * throwUpForce;
            rb.linearVelocity = throwDir;
            rb.angularVelocity = Random.insideUnitSphere * 2f;
        }
    }

    void Shoot()
    {
        int pelletsToShoot = Mathf.Clamp(shotgunPellets, 1, 2);
        if (pelletsToShoot == 2) StartCoroutine(ShootWithDelay());
        else ShootBullet();
        if (gun != null) StartCoroutine(RecoilShake());
    }

    void ShootBullet()
    {
        Vector3 shootDirection = playerCamera.transform.forward;
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            shootDirection = (hit.point - gunBarrel.position).normalized;
        }

        if (shotgunPellets == 1)
        {
            GameObject bullet = Instantiate(bulletPrefab, gunBarrel.position, Quaternion.identity);
            bullet.GetComponent<Rigidbody>().linearVelocity = shootDirection * bulletSpeed;
        }
        else
        {
            GameObject bullet2e = Instantiate(bullet2, gunBarrel.position, Quaternion.identity);
            bullet2e.GetComponent<Rigidbody>().linearVelocity = shootDirection * bulletSpeed;
        }
    }

    IEnumerator ShootWithDelay()
    {
        isShooting = true;
        ShootBullet();
        yield return new WaitForSeconds(0.1f);
        ShootBullet();
        isShooting = false;
    }

    IEnumerator RecoilShake()
    {
        Transform t = gun.transform;
        t.localPosition = gunOriginalPos - Vector3.forward * recoilPosition;
        t.localEulerAngles = gunOriginalRot + Vector3.right * recoilRotation;

        while (Vector3.Distance(t.localPosition, gunOriginalPos) > 0.001f)
        {
            t.localPosition = Vector3.Lerp(t.localPosition, gunOriginalPos, recoilSpeed * Time.deltaTime);
            t.localEulerAngles = Vector3.Lerp(t.localEulerAngles, gunOriginalRot, recoilSpeed * Time.deltaTime);
            yield return null;
        }

        t.localPosition = gunOriginalPos;
        t.localEulerAngles = gunOriginalRot;
    }

    // ====================== 碰撞捡取物品 ======================
    private void OnTriggerEnter(Collider other)
    {
        // 捡到手榴弹
        if (other.CompareTag("Grenade"))
        {
            grenadeNum++;
            Destroy(other.gameObject);
        }

        // 捡到药片 加速5秒
        if (other.CompareTag("Pills") && !isBoosted)
        {
            StartCoroutine(SpeedBoost());
            Destroy(other.gameObject);
        }
    }

    // ====================== 5秒加速协程 ======================
    IEnumerator SpeedBoost()
    {
        isBoosted = true;
        moveSpeed *= speedBoost; // 加速

        yield return new WaitForSeconds(boostDuration);

        moveSpeed /= speedBoost; // 恢复原速度
        isBoosted = false;
    }

    public void Die()
    {
        enemy--;
        if (enemy <= 0)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            gameWin.SetActive(true);
        }
    }

    public void TakeDamage(float value)
    {
        hpValue -= value;
        if (hpValue <= 0)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            gameOver.SetActive(true);
        }
        else if (hitAudio != null) hitAudio.Play();

        hpImg.fillAmount = hpValue / 100f;
    }

    public void AddHp(float value)
    {
        hpValue += value;
        if (hpValue > 100) hpValue = 100;
        hpImg.fillAmount = hpValue / 100f;
    }
}