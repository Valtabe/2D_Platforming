using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class CharacterTracker : MonoBehaviour
{
    [SerializeField] private Character _targetCharacter;
    [SerializeField] private float _yOffset;

    private void LateUpdate()
    {
        Vector3 position = transform.position;
        position.x = _targetCharacter.transform.position.x;
        position.y = _targetCharacter.transform.position.y + _yOffset;
        transform.position = position;
    }
}
