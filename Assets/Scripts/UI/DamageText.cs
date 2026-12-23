using TMPro;
using UnityEngine;

public class DamageText : MonoBehaviour
{
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private float lifetime = 0.8f;
    [SerializeField] private float moveSpeed = 1.5f;

    private float elapsedTime;
    private Color initialColor;

    public void Initialize(float damage, bool isKill)
    {
        damageText.text = Mathf.CeilToInt(damage).ToString();

        initialColor = isKill ? Color.red : Color.white;

        damageText.color = initialColor;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        float alpha = 1f - Mathf.Clamp01(elapsedTime / lifetime);

        Color color = initialColor;
        color.a = alpha;

        damageText.color = color;

        if (elapsedTime >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    private void LateUpdate()
    {
        Camera activeCamera = Camera.main;

        if (activeCamera != null)
        {
            transform.rotation = activeCamera.transform.rotation;
        }
    }
}