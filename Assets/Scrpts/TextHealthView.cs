using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextHealthView : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Health _health;

    private void OnEnable()
    {
        _health.ValueChanged += HealthChange;
    }

    private void OnDisable()
    {
        _health.ValueChanged -= HealthChange;
    }

    private void Start()
    {
        _text.text = _health.MaxValue + "/" + _health.MaxValue;
    }

    public void HealthChange(int health)
    {
        _text.text = health + "/" + _health.MaxValue;
    }
}
