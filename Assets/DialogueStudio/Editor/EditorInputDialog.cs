using UnityEditor;
using UnityEngine;

namespace DialogueStudio
{
    public class EditorInputDialog : EditorWindow
    {
        private string _windowTitle;
        private string _message;
        private string _inputValue;
        private System.Action<string> _onConfirm;

        public static void Show(string title, string message, string defaultValue, System.Action<string> onConfirm)
        {
            EditorInputDialog window = CreateInstance<EditorInputDialog>();

            window._windowTitle = title;
            window._message = message;
            window._inputValue = defaultValue;
            window._onConfirm = onConfirm;

            window.titleContent = new GUIContent(title);
            window.minSize = new Vector2(320, 110);
            window.maxSize = new Vector2(320, 110);

            window.ShowUtility();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField(_message);

            GUI.SetNextControlName("InputField");
            _inputValue = EditorGUILayout.TextField(_inputValue);

            EditorGUILayout.Space();

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Cancel"))
            {
                Close();
            }

            if (GUILayout.Button("Confirm"))
            {
                _onConfirm?.Invoke(_inputValue);
                Close();
            }

            EditorGUILayout.EndHorizontal();

            if (Event.current.type == EventType.Repaint)
                EditorGUI.FocusTextInControl("InputField");
        }
    }
}