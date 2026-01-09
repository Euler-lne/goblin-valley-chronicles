using Godot;
using System;

public partial class CharacterData : Resource
{
    [Export] private int _health = 100;
    [Export] private int _maxHealth = 100;
    [Export] private int _damage = 10;

    private Action _onHealthChange;

    public int Health
    {
        get => _health;
        private set
        {
            _health = Math.Clamp(value, 0, _maxHealth);
            _onHealthChange?.Invoke();
        }
    }

    public bool TakeDamage(int damage)
    {
        if (Health <= 0)
            return true;
        Health -= damage;
        return false;
    }

    public int Damage => _damage;

    public void SetOnHealthChange(Action onHealthChange)
    {
        _onHealthChange = onHealthChange;
    }


}
