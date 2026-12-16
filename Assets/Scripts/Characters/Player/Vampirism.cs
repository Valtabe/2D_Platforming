using System.Collections;
using UnityEngine;

public class Vampirism : MonoBehaviour
{
    [SerializeField] private VampirismView _view;
    [SerializeField] private VampirismDamager _damager;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _cooldawn;
    [SerializeField] private float _vampirismDuration;

    private Coroutine _abilityCoroutine;

    private void Start()
    {
        _abilityCoroutine = null;
    }

    private void OnEnable()
    {
        _inputReader.AbilityInputing += StartAbility;
    }

    private void OnDisable()
    {
        _inputReader.AbilityInputing -= StartAbility;
    }

    private void StartAbility()
    {
        if (_abilityCoroutine == null)
        {
            _abilityCoroutine = StartCoroutine(AbilityUpdate());
        }
    }

    private IEnumerator AbilityUpdate()
    {
        var elapsedTime = 0f;

        _view.StartAbility(_vampirismDuration);

        while (elapsedTime < _vampirismDuration)
        {
            elapsedTime += Time.deltaTime;

            _damager.Tick(Time.deltaTime);
            _view.Tick(elapsedTime);
            yield return null;
        }

        _view.StartCooldown(_cooldawn);

        var elapsedCooldown = 0f;

        while (elapsedCooldown < _cooldawn)
        {
            _view.Tick(elapsedCooldown);
            elapsedCooldown += Time.deltaTime;
            yield return null;
        }


        //_view.StopAbility();

        StopAllCoroutines();
        _abilityCoroutine = null;
    }
}
