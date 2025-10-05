using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class RebindableText : MonoBehaviour
{
    [Tooltip("Use {0}, {1}... to insert binding names")]
    [SerializeField] private string codedText;
    [SerializeField] private List<InputManager.PlayerActions> actions;

    private TextMeshPro text;

    private void Awake()
    {
        text = GetComponent<TextMeshPro>();
    }

    private void Start()
    {
        InputManager.Instance.OnBindingsChanged += InputManager_OnBindingChanged;
        DisplayText();
    }

    private void InputManager_OnBindingChanged(object sender, EventArgs e)
    {
        DisplayText();
    }

    private void DisplayText()
    {
        text.text = string.Format(codedText, actions.Select(x => InputManager.Instance.GetButtonName(x)).ToArray());
    }

    private void OnDestroy()
    {
        InputManager.Instance.OnBindingsChanged += InputManager_OnBindingChanged;
    }
}
