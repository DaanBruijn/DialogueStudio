using System;
using UnityEngine;

namespace DialogueStudio
{
    [Serializable]
    public class DialogueSceneData
    {
        // - Scene information
        public string sceneName;

        // - Character data
        public DialogueCharacterData character1;
        public DialogueCharacterData character2;

        // - Dialogue information
        public string speakerName;
        [TextArea(3, 6)]
        public string dialogueText;

        // - Dialogue box settings
        public Color dialogueBoxColor = Color.black;
        [Range(0f, 1f)]
        public float dialogueBoxOpacity = 0.85f;

        // - Text settings
        public Color textColor = Color.white;
        public int fontSize = 24;
        
        public DialogueSceneData()
        {
            // - Create the first character
            character1 = new DialogueCharacterData();

            // - Set the first character
            character1.characterPosition = CharacterPosition.Left;

            // - Create the second character
            character2 = new DialogueCharacterData();

            // - Set the second character
            character2.characterPosition = CharacterPosition.Right;
        }
    }
}