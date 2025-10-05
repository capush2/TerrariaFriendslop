// In an Editor folder
using UnityEditor;
using UnityEngine;
using System.Reflection;

[CustomPropertyDrawer(typeof(ButtonAttribute))]
public class ButtonAttributeDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        ButtonAttribute buttonAttribute = (ButtonAttribute)attribute;
        string buttonText = string.IsNullOrEmpty(buttonAttribute.CustomName) ? buttonAttribute.MethodName : buttonAttribute.CustomName;

        if (GUI.Button(position, buttonText))
        {
            MonoBehaviour targetObject = (MonoBehaviour)property.serializedObject.targetObject;
            MethodInfo method = targetObject.GetType().GetMethod(buttonAttribute.MethodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (method != null)
            {
                method.Invoke(targetObject, null);
            }
            else
            {
                Debug.LogError($"Method '{buttonAttribute.MethodName}' not found on object '{targetObject.name}'.");
            }
        }
    }
}