using UnityEngine;

public class ButtonAttribute : PropertyAttribute
{
    public string MethodName { get; private set; }
    public string CustomName { get; private set; }

    public ButtonAttribute(string methodName, string customName = null)
    {
        MethodName = methodName;
        CustomName = customName;
    }
}