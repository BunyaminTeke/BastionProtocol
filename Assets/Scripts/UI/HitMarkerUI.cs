using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HitMarkerUI : MonoBehaviour
{
    [SerializeField] private GameObject hitMarker;
    [SerializeField] private Image[] markerImages;

    [SerializeField] private float displayDuration = 0.12f;
    [SerializeField] private Color hitColor = Color.white;
    [SerializeField] private Color killColor = Color.red;

    private Coroutine hitMarkerCoroutine;

    private void Awake()
    {
        hitMarker.SetActive(false);
    }

    public void ShowHitMarker(bool isKill)
    {
        if (hitMarkerCoroutine != null)
        {
            StopCoroutine(hitMarkerCoroutine);
        }

        foreach (Image image in markerImages)
        {
            image.color = isKill ? killColor : hitColor;
        }

        hitMarkerCoroutine = StartCoroutine(DisplayRoutine());
    }

    private IEnumerator DisplayRoutine()
    {
        hitMarker.SetActive(true);

        yield return new WaitForSecondsRealtime(displayDuration);

        hitMarker.SetActive(false);

        hitMarkerCoroutine = null;
    }

    private void OnEnable()
    {
        Health.OnAnyDamageTaken += HandleDamageTaken;
    }

    private void OnDisable()
    {
        Health.OnAnyDamageTaken -= HandleDamageTaken;
    }

    private void HandleDamageTaken(
        Health damagedHealth,
        float damage,
        bool isKill)
    {
        if (!damagedHealth.TryGetComponent<EnemyMovement>(out _))
            return;

        ShowHitMarker(isKill);
    }

}