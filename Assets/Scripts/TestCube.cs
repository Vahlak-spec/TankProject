using System.Collections;
using UnityEngine;

public class TestCube : MonoBehaviour
{
    [SerializeField] private HealthModule healthModule;
    [SerializeField] private MeshRenderer cube;

    [SerializeField] private Color defaultColor;
    [SerializeField] private Color damageColor;
    private void Start()
    {
        if (healthModule == null)
            Debug.LogError("HealthModule не призначено в інспекторі!");
        else
            healthModule.onTakeDamage += HandleTakeDamage;
    }
    private void HandleTakeDamage()
    {
        StartCoroutine(StartTakingDamage());
    }

    private IEnumerator StartTakingDamage()
    {
        cube.material.color = damageColor;
        
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime;
            cube.material.color = Color.Lerp(damageColor, defaultColor, t);
            yield return null;
        }

    }
}
