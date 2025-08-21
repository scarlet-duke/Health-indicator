using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthNumber : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _health;

    public event Action GameOver;
    private bool _canTakeDamage = true;
    private float _invincibilityFrames = 1f;

    private void Start()
    {
        _health = _maxHealth;
        _text.text = _health + "/" + _maxHealth;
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

            _text.text = _health + "/" + _maxHealth;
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

        _text.text = _health + "/" + _maxHealth;
    }

    private IEnumerator DelayBeforeTakingDamage()
    {
        yield return new WaitForSeconds(_invincibilityFrames);
        _canTakeDamage = true;
    }
}
