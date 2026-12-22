using System.Collections.Generic;
using UnityEngine;
using System;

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



    [SerializeField] private AudioSource laserAudio;

    public event Action<float, float> OnEnergyChanged;
    public event Action<TurretState> OnTurretStateChanged;

    public float CurrentEnergy => currentEnergy;
    public float MaxEnergy => maxEnergy;
    public TurretState CurrentState => currentState;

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

    public bool CanInteract =>
    currentState == TurretState.Available &&
    gameManager.CurrentState == GameManager.GameState.Playing;

    public string InteractionText =>
    currentState == TurretState.Recharging
        ? "Turret Recharging"
        : "Use Laser Turret";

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
        if (!CanInteract) return;

        if (Time.frameCount == lastTransitionFrame) return;

        EnterTurret();
    }

    void EnterTurret()
    {
        ChangeState(TurretState.Aiming);

        lastTransitionFrame = Time.frameCount;

        playerControls.SetControls(false);

        playerCamera.gameObject.SetActive(false);
        turretCamera.gameObject.SetActive(true);

        turretLook.enabled = true;
    }

    void ExitTurret(TurretState nextState)
    {
        ChangeState(nextState);

        lastTransitionFrame = Time.frameCount;

        playerControls.SetControls(
            gameManager.CurrentState == GameManager.GameState.Playing
        );

        playerCamera.gameObject.SetActive(true);
        turretCamera.gameObject.SetActive(false);

        laserBeam.enabled = false;
        turretLook.enabled = false;

        laserAudio.Stop();
    }

    void HandleAvailable()
    {
        RecoverEnergy();
    }

    void SetEnergy(float newEnergy)
    {
        newEnergy = Mathf.Clamp(newEnergy, 0f, maxEnergy);

        if (currentEnergy == newEnergy) return;

        currentEnergy = newEnergy;

        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }

    void ChangeState(TurretState newState)
    {
        if (currentState == newState) return;

        currentState = newState;

        OnTurretStateChanged?.Invoke(currentState);
    }

    void HandleAiming()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ExitTurret(TurretState.Available);
        }
        else if (Input.GetMouseButtonDown(0))
        {
            ChangeState(TurretState.Firing);

            laserBeam.enabled = true;
            UpdateLaserBeam();

            laserAudio.Play();

            damageTimer = 0f;
        }
    }
    void HandleFiring()
    {
        UpdateLaserBeam();

        SetEnergy(
            currentEnergy - energyDrainRate * Time.deltaTime
        );

        damageTimer += Time.deltaTime;

        if (damageTimer >= damageInterval)
        {
            DealLaserDamage();
            damageTimer -= damageInterval;
        }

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
            ChangeState(TurretState.Available);
        }
    }

    void RecoverEnergy()
    {
        SetEnergy(
            currentEnergy + energyRecoveryRate * Time.deltaTime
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