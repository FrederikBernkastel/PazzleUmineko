using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DropdownSetting : BaseDropdownSetting
{
    [SerializeField] private Dropdown dropdown;
    [SerializeField] private TMP_Text title;

    public override void Initialize(List<string> listValue, string name, string _default)
    {
        dropdown.AddOptions(listValue);
        //dropdown.value = dropdown.options.IndexOf() _default;
        title.text = name;
    }

    public override string GetValue()
    {
        return dropdown.options[dropdown.value].text;
    }
}

public abstract class BaseDropdownSetting : MonoBehaviour
{
    public abstract void Initialize(List<string> listValue, string name, string _default);
    public abstract string GetValue();
}