using System;
using TMPro;
using UnityEngine;

public class SliderSetting : BaseSliderSetting
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text info;
    [SerializeField] private UnityEngine.UI.Slider slider;

    private Func<float, float> converterValue;

    public override void Initialize(string name, float _default, Func<float, float> _converterValue)
    {
        converterValue = _converterValue;
        slider.onValueChanged.AddListener(u => info.text = converterValue(u).ToString());
        slider.value = _default;
        title.text = name;
        info.text = converterValue(slider.value).ToString();
    }

    public override float GetValue()
    {
        return slider.value;
    }
}

public abstract class BaseSliderSetting : MonoBehaviour
{
    public abstract void Initialize(string name, float _default, Func<float, float> _converterValue);
    public abstract float GetValue();
}