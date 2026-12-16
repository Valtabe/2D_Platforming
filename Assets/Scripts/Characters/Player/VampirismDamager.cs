using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class VampirismDamager : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private float _damagePerSecondValue;
    [SerializeField] private float _abilityRadius;
    [SerializeField] private LayerMask _enemyLayer;

    public void Tick(float elapsedTime)
    {
        if (TryFindNearestEnemy(out Enemy nearestEnemy))
        {
            nearestEnemy.TakeDamage(_damagePerSecondValue * elapsedTime);
            _health.Regenerate(_damagePerSecondValue * elapsedTime);
        }
    }

    private bool TryFindNearestEnemy(out Enemy nearestEnemy)
    {
        bool isFind = false;

        List<Collider2D> enemies = new List<Collider2D>();
        var filter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = _enemyLayer,
            useTriggers = true,
        };
        
        Physics2D.OverlapCircle(transform.position, _abilityRadius, filter, enemies);

        nearestEnemy = null;

        if (enemies.Count == 0)
        {
            return false;
        }

        float nearestDistance = Mathf.Infinity;

        foreach (Collider2D enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if ((distance < nearestDistance) && (enemy.TryGetComponent(out Enemy nearest)))
            {
                nearestDistance = distance;
                nearestEnemy = nearest;
                isFind = true;
            }
        }

        return isFind;
    }
}
