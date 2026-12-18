using System;
using UnityEngine;

namespace DialogueStudio
{
    [Serializable]
    public class DialogueCharacterData
    {
        // - Character information
        public string characterName;

        // - Character images
        public Sprite characterSprite;
        public Sprite profilePicture;

        // - Character positioning
        public CharacterPosition characterPosition = CharacterPosition.Left;

        // - Character scale
        public float characterScale = 1f;
        [Range(0f, 100f)]
        public float positionX = 25f;

        [Range(0f, 100f)]
        public float positionY = 50f;
    }

    // - Available character positions
    public enum CharacterPosition
    {
        Left,
        Right
    }
}