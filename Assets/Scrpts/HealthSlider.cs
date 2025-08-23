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
    [SerializeField] private Health _health;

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
        _slider.value = health;
    }
}