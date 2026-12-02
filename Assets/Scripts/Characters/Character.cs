using System;
using UnityEngine;

public class Character : MonoBehaviour
{
    public event Action Died;

    protected void Dead()
    {
        Died?.Invoke();
        Destroy(gameObject);
    }
}
