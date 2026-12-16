using UnityEngine.UI;
using UnityEngine;

public class VampirismView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _abilityMask;
    [SerializeField] private Slider _slider;

    private bool _isActivated;

    private void Start()
    {
        _isActivated = false;
        _abilityMask.enabled = false;
        _slider.value = _slider.maxValue;
    }


    public void StartAbility(float duration)
    {
        _slider.maxValue = duration;
        _isActivated = true;
        _abilityMask.enabled = true;
    }

    /*public void StopAbility()
    {

    }*/

    public void StartCooldown(float duration)
    {
        _slider.maxValue = duration;
        _isActivated = false;
        _abilityMask.enabled = false;
    }

    public void Tick(float elapsedTime)
    {
        if (_isActivated)
        {
            _slider.value = _slider.maxValue - elapsedTime;
        }
        else
        {
            _slider.value = elapsedTime;
        }
    }
}
