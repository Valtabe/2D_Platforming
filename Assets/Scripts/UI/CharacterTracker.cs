using UnityEngine;

public class CharacterTracker : MonoBehaviour
{
    [SerializeField] private Character _targetCharacter;
    [SerializeField] private float _yOffset;

    private void OnEnable()
    {
        _targetCharacter.Died += Clear;
    }

    private void OnDisable()
    {
        _targetCharacter.Died -= Clear;
    }

    private void LateUpdate()
    {
        Vector3 position = transform.position;
        position.x = _targetCharacter.transform.position.x;
        position.y = _targetCharacter.transform.position.y + _yOffset;
        transform.position = position;
    }

    private void Clear()
    {
        Destroy(gameObject);
    }
}
