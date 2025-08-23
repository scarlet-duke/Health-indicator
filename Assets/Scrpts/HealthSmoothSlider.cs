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
    [SerializeField] private Health _health;

    public event Action GameOver;
    private float _delayHealthChange = 0.01f;
    private int _maxDelta = 1;

    private void Start()
    {
        _slider.maxValue = _maxHealth;
        _slider.value = _maxHealth;
    }

    private void OnEnable()
    {
        _health.HealthChange += HealthChange;
    }

    private void OnDisable()
    {
        _health.HealthChange -= HealthChange;
    }

    public void HealthChange(int health)
    {
        StartCoroutine(DelaySliderMovement(health));
    }

    private IEnumerator DelaySliderMovement(int health)
    {
        while (_slider.value != health)
        {
            yield return new WaitForSeconds(_delayHealthChange);
            _slider.value = Mathf.MoveTowards(_slider.value, health, _maxDelta);
        }
    }
}