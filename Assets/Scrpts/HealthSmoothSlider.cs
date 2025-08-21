using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class HealthSmoothSlider : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _health;

    public event Action GameOver;
    private bool _canTakeDamage = true;
    private float _invincibilityFrames = 1f;
    private float _delayHealthChange = 0.01f;
    private int _maxDelta = 1;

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

            _canTakeDamage = false;
            StartCoroutine(DelayBeforeTakingDamage());
            StartCoroutine(DelaySliderMovement());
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

        StartCoroutine(DelaySliderMovement());
    }

    private IEnumerator DelayBeforeTakingDamage()
    {
        yield return new WaitForSeconds(_invincibilityFrames);
        _canTakeDamage = true;
    }

    private IEnumerator DelaySliderMovement()
    {
        while (_slider.value != _health)
        {
            yield return new WaitForSeconds(_delayHealthChange);
            _slider.value = Mathf.MoveTowards(_slider.value, _health, _maxDelta);
        }
    }
}