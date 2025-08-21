using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class HealthSlider : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _health;

    public event Action GameOver;
    private bool _canTakeDamage = true;
    private float _invincibilityFrames = 1f;

    private void Start()
    {
        _health = _maxHealth;
        _slider.maxValue = _maxHealth;
        _slider.value = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            return;
        }

        if (_canTakeDamage)
        {
            _health -= damage;

            if (_health <= 0)
            {
                _health = 0;
            }

            _slider.value = _health;
            _canTakeDamage = false;
            StartCoroutine(DelayBeforeTakingDamage());
        }
    }

    public void Heal(int healing)
    {
        if (healing < 0)
        {
            return;
        }

        _health += healing;

        if (_health > _maxHealth)
        {
            _health = _maxHealth;
        }

        _slider.value = _health;
    }

    private IEnumerator DelayBeforeTakingDamage()
    {
        yield return new WaitForSeconds(_invincibilityFrames);
        _canTakeDamage = true;
    }
}