using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using Unity.VisualScripting;

public class Healthbar : MonoBehaviour
{
    [SerializeField] private float _changeValueDelta;
    [SerializeField] private Health _health;
    [SerializeField] private Slider _healthbar;
    private float _currentHealth;

    private void OnEnable()
    {
        _health.Died += Dead;
        _health.HealthChanged += ChangeValue;
    }

    private void OnDisable()
    {
        _health.Died -= Dead;
        _health.HealthChanged -= ChangeValue;
    }

    private void Update()
    {
        if (_healthbar.value != _currentHealth)
        {
            _healthbar.value = Mathf.MoveTowards(_healthbar.value, _currentHealth, _changeValueDelta * Time.deltaTime);
        }
    }

    private void ChangeValue(float currentHealth, float maxHealth)
    {
        StopAllCoroutines();
        _healthbar.maxValue = maxHealth;
        _currentHealth = currentHealth;
    }

    private void Dead()
    {
        Destroy(gameObject);
    }
}
