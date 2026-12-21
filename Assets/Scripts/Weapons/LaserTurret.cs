using System.Collections.Generic;
using UnityEngine;

public class LaserTurret : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private PlayerControls playerControls;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Camera turretCamera;
    [SerializeField] private TurretLook turretLook;
    [SerializeField] private GameManager gameManager;

    [Header("Energy Settings")]
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float energyDrainRate = 20f;
    [SerializeField] private float energyRecoveryRate = 5f;
    [SerializeField] private float minEnergyToUse = 50f;

    [Header("Laser Settings")]
    [SerializeField] private Transform laserOrigin;
    [SerializeField] private float laserRange = 60f;
    [SerializeField] private float laserDamage = 25f;
    [SerializeField] private float damageInterval = 0.25f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LineRenderer laserBeam;

    private float damageTimer;

    private float currentEnergy;

    public enum TurretState
    {
        Available,
        Aiming,
        Firing,
        Recharging
    }

    private TurretState currentState = TurretState.Available;

    public bool IsControlling =>
        currentState == TurretState.Aiming ||
        currentState == TurretState.Firing;

    private int lastTransitionFrame = -1;

    void Awake()
    {
        currentEnergy = maxEnergy;

        laserBeam.positionCount = 2;
        laserBeam.enabled = false;
    }

    void Update()
    {
        if (gameManager.CurrentState != GameManager.GameState.Playing)
            return;

        if (Time.frameCount == lastTransitionFrame)
            return;

        switch (currentState)
        {
            case TurretState.Available:
                HandleAvailable();
                break;

            case TurretState.Aiming:
                HandleAiming();
                break;

            case TurretState.Firing:
                HandleFiring();
                break;

            case TurretState.Recharging:
                HandleRecharging();
                break;
        }
    }

    public void Interact()
    {
        if (gameManager.CurrentState != GameManager.GameState.Playing)
            return;

        if (currentState != TurretState.Available)
            return;

        if (Time.frameCount == lastTransitionFrame)
            return;

        EnterTurret();
    }

    void EnterTurret()
    {
        currentState = TurretState.Aiming;
        lastTransitionFrame = Time.frameCount;

        playerControls.SetControls(false);

        playerCamera.gameObject.SetActive(false);
        turretCamera.gameObject.SetActive(true);

        turretLook.enabled = true;
    }

    void ExitTurret(TurretState nextState)
    {
        currentState = nextState;
        lastTransitionFrame = Time.frameCount;

        playerControls.SetControls(
            gameManager.CurrentState == GameManager.GameState.Playing
        );

        playerCamera.gameObject.SetActive(true);
        turretCamera.gameObject.SetActive(false);

        laserBeam.enabled = false;
        turretLook.enabled = false;
    }

    void HandleAvailable()
    {
        RecoverEnergy();
    }

    void HandleAiming()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ExitTurret(TurretState.Available);
        }
        else if (Input.GetMouseButtonDown(0))
        {
            currentState = TurretState.Firing;
            laserBeam.enabled = true;
            UpdateLaserBeam();

            Debug.Log("Lazer ateşlemeye başladı!");
            damageTimer = 0f;
        }
    }

    void HandleFiring()
    {

        UpdateLaserBeam();

        currentEnergy -= energyDrainRate * Time.deltaTime;

        damageTimer += Time.deltaTime;

        if(damageTimer >= damageInterval)
        {
            DealLaserDamage();
            damageTimer -= damageInterval;
        }

        currentEnergy = Mathf.Clamp(
            currentEnergy, 0f, maxEnergy
        );

        if (currentEnergy <= 0f)
        {
            ExitTurret(TurretState.Recharging);
        }
    }

    void HandleRecharging()
    {
        RecoverEnergy();

        if (currentEnergy >= minEnergyToUse)
        {
            currentState = TurretState.Available;

            Debug.Log("Taret tekrar kullanıma hazır!");
        }
    }

    void RecoverEnergy()
    {
        currentEnergy += energyRecoveryRate * Time.deltaTime;

        currentEnergy = Mathf.Clamp(
            currentEnergy, 0f, maxEnergy
        );
    }

    void OnEnable()
    {
        gameManager.OnGameStateChanged += HandleGameStateChanged;
    }

    void OnDisable()
    {
        gameManager.OnGameStateChanged -= HandleGameStateChanged;
    }

    void HandleGameStateChanged(GameManager.GameState state)
    {
        if (state != GameManager.GameState.Playing && IsControlling)
        {
            ExitTurret(TurretState.Available);
        }
    }
    void UpdateLaserBeam()
    {
        Vector3 startPoint = laserOrigin.position;

        Vector3 endPoint = startPoint +
            laserOrigin.forward * laserRange;

        laserBeam.SetPosition(0, startPoint);
        laserBeam.SetPosition(1, endPoint);
    }
    void DealLaserDamage()
    {
        RaycastHit[] targets = Physics.RaycastAll(
            laserOrigin.position,
            laserOrigin.forward,
            laserRange,
            enemyLayer
        );

        HashSet<Health> damagedEnemies = new HashSet<Health>();

        foreach (var item in targets)
        {
            if (item.collider.TryGetComponent<Health>(out Health enemyHealth))
            {
                if (damagedEnemies.Add(enemyHealth))
                {
                    enemyHealth.TakeDamage(laserDamage);
                }
            }
        }
    }
}