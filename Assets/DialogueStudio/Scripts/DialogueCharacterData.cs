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
    }

    // - Available character positions
    public enum CharacterPosition
    {
        Left,
        Right
    }
}