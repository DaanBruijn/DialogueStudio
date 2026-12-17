using System.Collections.Generic;
using UnityEngine;

namespace DialogueStudio
{
    [CreateAssetMenu(fileName = "NewDialogueProject", menuName = "Dialogue Studio/Dialogue Project")]
    public class DialogueProject : ScriptableObject
    {
        // - Project version
        public const int CURRENT_PROJECT_VERSION = 1;

        // - Project information
        public string projectName = "New Dialogue project";
        public int projectVersion = CURRENT_PROJECT_VERSION;

        // - Dialogue scenes
        public List<DialogueSceneData> dialogueScenes = new List<DialogueSceneData>();
    }
}