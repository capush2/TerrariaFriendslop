using System;

public static class ValidationUtility
{
    public static void SafeOnValidate(Action onValidateAction)
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall += _OnValidate;


        void _OnValidate()
        {
            UnityEditor.EditorApplication.delayCall -= _OnValidate;

            onValidateAction();
        }
#endif
    }
}