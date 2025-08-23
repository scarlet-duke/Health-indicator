using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DigitalValueHealth : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Health _health;
    [SerializeField] private int _maxHealth;

    private void Start()
    {
        _text.text = _maxHealth + "/" + _maxHealth;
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
        _text.text = health + "/" + _maxHealth;
    }
}
