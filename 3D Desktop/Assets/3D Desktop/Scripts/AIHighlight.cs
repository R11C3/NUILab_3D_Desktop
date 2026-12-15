
using UnityEngine;
using TMPro;

public class AIHighlight : MonoBehaviour
{
    [Header("Glow Settings")]
    [SerializeField] private TMP_Text fileNameText;
    [SerializeField] private Color glowColor = Color.green;
    [SerializeField] private float glowPower = 1f;
    [SerializeField] private GameObject glowObject;

    private Material glowMaterial;
    private Color originalGlowColor;
    private float originalGlowPower;
    private bool originalGlowEnabled;

    private void Awake()
    {
        if (fileNameText == null)
            fileNameText = GetComponentInChildren<TMP_Text>();

        if (fileNameText == null)
        {
            Debug.LogWarning("No TMP_Text found on " + gameObject.name);
            return;
        }

        // Create an independent material instance.
        glowMaterial = new Material(fileNameText.fontSharedMaterial);

        fileNameText.fontMaterial = glowMaterial;

        // Save original glow settings.
        originalGlowEnabled = glowMaterial.IsKeywordEnabled("GLOW_ON");

        if (glowMaterial.HasProperty("_GlowColor"))
            originalGlowColor = glowMaterial.GetColor("_GlowColor");

        if (glowMaterial.HasProperty("_GlowPower"))
            originalGlowPower = glowMaterial.GetFloat("_GlowPower");

        SetGlow(false);
    }

    public void SetGlow(bool enabled)
    {
        if (enabled)
        {
            glowMaterial.EnableKeyword("GLOW_ON");
            glowMaterial.SetColor("_GlowColor", glowColor);
            glowMaterial.SetFloat("_GlowPower", glowPower);
        }
        else
        {
            glowMaterial.SetColor("_GlowColor", originalGlowColor);
            glowMaterial.SetFloat("_GlowPower", originalGlowPower);
            glowMaterial.DisableKeyword("GLOW_ON");
        }
        glowObject.SetActive(enabled);
    }

    private void OnDestroy()
    {
        if (glowMaterial != null)
            Destroy(glowMaterial);
    }
}
