using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using System.IO;

namespace DialogueStudio
{
    public class DialogueStudioWindow : EditorWindow
    {
        // - Currently active dialogue project
        private DialogueProject _currentProject;
        
        // - Tracks whether the active project has unsaved changes
        private bool _hasUnsavedChanges;
        
        // - Project information displayed in Headerr
        private Label _projectNameLabel;
        private Label _projectStatusLabel;
        // - Project information container
        private VisualElement _projectInfoContainer;
        
        // - Contaier for the character editor
        private VisualElement _characterEditorContainer;
        
        // - Dialogue preview elements
        private VisualElement _previewContainer;
        private Image _character1PreviewImage;
        private Image _character2PreviewImage;
        
        // - Constants
        private const float MIN_WINDOW_WIDTH = 900f;
        private const float MIN_WINDOW_HEIGHT = 600f;

        private const float LEFT_PANEL_WIDTH = 200f;
        private const float RIGHT_PANEL_WIDTH = 260f;

        // - Opens Dialogue Studio through the Unity Tools menu
        [MenuItem("Tools/Dialogue Studio")]
        public static void OpenWindow()
        {
            // - Get or create the Dialogue Studio window
            DialogueStudioWindow window = GetWindow<DialogueStudioWindow>();
            
            window.titleContent = new GUIContent("Dialogue Studio");
            window.minSize = new Vector2(MIN_WINDOW_WIDTH, MIN_WINDOW_HEIGHT);
        }

        // - Build the editor interface
        public void CreateGUI()
        {
            // - Get the root element of the window
            VisualElement root = rootVisualElement;
            root.Clear();
            
            root.style.paddingLeft = 10;
            root.style.paddingRight = 10;
            root.style.paddingTop = 10;
            root.style.paddingBottom = 10;

            // - Build the main interface
            BuildHeader(root);
            BuildMainLayout(root);
        }

        // - Build the top toolbar / project information
        private void BuildHeader(VisualElement root)
        {
            // - Create the main toolbar
            VisualElement header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;
            header.style.height = 45;
            header.style.marginBottom = 5;

            // - Add application title
            Label title = new Label("Dialogue Studio");
            title.style.fontSize = 20;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.flexGrow = 1;
            header.Add(title);

            // - Create New button
            Button newButton = new Button();
            newButton.text = "New";
            newButton.clicked += CreateNewProject;
            header.Add(newButton);

            // - Create Save button
            Button saveButton = new Button();
            saveButton.text = "Save";
            saveButton.clicked += SaveCurrentProject;
            header.Add(saveButton);

            // - Create Load button
            Button loadButton = new Button();
            loadButton.text = "Load";
            loadButton.clicked += LoadProject;
            header.Add(loadButton);

            // - Add toolbar to root
            root.Add(header);

            // - Create project information container
            _projectInfoContainer = new VisualElement();
            _projectInfoContainer.style.flexDirection = FlexDirection.Row;
            _projectInfoContainer.style.alignItems = Align.Center;
            _projectInfoContainer.style.height = 30;
            _projectInfoContainer.style.marginBottom = 10;

            // - Create project information labels
            _projectNameLabel = new Label();
            _projectNameLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _projectNameLabel.style.marginRight = 10;

            _projectStatusLabel = new Label();
            _projectStatusLabel.style.color = new Color(0.9f, 0.7f, 0.2f);

            // - Add labels to project information container
            _projectInfoContainer.Add(_projectNameLabel);
            _projectInfoContainer.Add(_projectStatusLabel);

            // - Add project information below toolbar
            root.Add(_projectInfoContainer);

            // - Update project information
            UpdateProjectStatus();
        }

        // - Build the three main editor panels
        private void BuildMainLayout(VisualElement root)
        {
            VisualElement mainLayout = new VisualElement();

            mainLayout.style.flexDirection = FlexDirection.Row;
            mainLayout.style.flexGrow = 1;

            // - left panel
            VisualElement leftPanel = CreatePanel("Project", LEFT_PANEL_WIDTH);
            BuildLeftPanel(leftPanel);

            // - center panel
            VisualElement centerPanel = CreatePanel("Preview", -1);
            centerPanel.style.flexGrow = 1;
            BuildCenterPanel(centerPanel);

            // - right panel
            VisualElement rightPanel = CreatePanel("Inspector", RIGHT_PANEL_WIDTH);
            BuildRightPanel(rightPanel);

            // - Add panels to main layout
            mainLayout.Add(leftPanel);
            mainLayout.Add(centerPanel);
            mainLayout.Add(rightPanel);
            root.Add(mainLayout);
            
        }

        // - reusable panel
        private VisualElement CreatePanel(string panelName, float panelWidth)
        {
            VisualElement panel = new VisualElement();

            // - panel width
            if (panelWidth > 0)
                panel.style.width = panelWidth;

            // - panel background
            panel.style.backgroundColor = new Color(0.18f, 0.18f, 0.18f);

            // - panel spacing
            panel.style.paddingLeft = 10;
            panel.style.paddingRight = 10;
            panel.style.paddingTop = 10;
            panel.style.paddingBottom = 10;

            panel.style.marginRight = 5;
            panel.style.marginLeft = 5;

            // - panel title
            Label title = new Label(panelName);
            title.style.fontSize = 15;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.marginBottom = 12;
            panel.Add(title);

            return panel;
        }

        // - Build the left asset browser
        private void BuildLeftPanel(VisualElement panel)
        {
            // - Scene section
            AddSectionTitle(panel, "Scenes");
            panel.Add(CreatePlaceholder("Intro Scene"));
            panel.Add(CreatePlaceholder("Test 1"));
            panel.Add(CreatePlaceholder("Test 2"));

            // - Character section
            AddSectionTitle(panel, "Characters");
            panel.Add(CreatePlaceholder("+ Import Character"));
            panel.Add(CreatePlaceholder("Character 1"));
            panel.Add(CreatePlaceholder("Character "));

            // - Preset section
            AddSectionTitle(panel, "Presets");
            panel.Add(CreatePlaceholder("Dialogue Styles"));
            panel.Add(CreatePlaceholder("Animation Presets"));
        }

        // - Build the central preview
        private void BuildCenterPanel(VisualElement panel)
        {
            // - Preview title
            Label previewTitle = new Label("Dialogue Preview");
            previewTitle.style.marginBottom = 10;
            panel.Add(previewTitle);

            // - Create preview container
            _previewContainer = new VisualElement();
            _previewContainer.style.flexGrow = 1;
            _previewContainer.style.backgroundColor = new Color(0.12f, 0.12f, 0.12f);
            _previewContainer.style.flexDirection = FlexDirection.Row;
            _previewContainer.style.justifyContent = Justify.SpaceBetween;
            _previewContainer.style.alignItems = Align.FlexEnd;
            _previewContainer.style.paddingLeft = 30;
            _previewContainer.style.paddingRight = 30;

            // - Create character 1 preview image
            _character1PreviewImage = new Image();
            _character1PreviewImage.scaleMode = ScaleMode.ScaleToFit;
            _character1PreviewImage.style.width = 180;
            _character1PreviewImage.style.height = 320;

            // - Create character 2 preview image
            _character2PreviewImage = new Image();
            _character2PreviewImage.scaleMode = ScaleMode.ScaleToFit;
            _character2PreviewImage.style.width = 180;
            _character2PreviewImage.style.height = 320;

            // - Add preview container
            panel.Add(_previewContainer);
        }

        // - Build the right inspector panel
        private void BuildRightPanel(VisualElement panel)
        {
            // - Create a vertical scroll view
            ScrollView inspectorScrollView = new ScrollView(ScrollViewMode.Vertical);
            inspectorScrollView.style.flexGrow = 1;
            inspectorScrollView.style.flexShrink = 1;
            inspectorScrollView.style.minWidth = 0;

            // - Build the character edittor
            BuildCharacterEditor();

            // - Add the character editor to the inspector
            inspectorScrollView.Add(_characterEditorContainer);

            // - Character settings placeholders
            inspectorScrollView.Add(CreatePlaceholder("Scale"));
            inspectorScrollView.Add(CreatePlaceholder("Expression"));

            // - Dialogue box settings
            AddSectionTitle(inspectorScrollView, "Dialogue Box");
            inspectorScrollView.Add(CreatePlaceholder("Frame Style"));
            inspectorScrollView.Add(CreatePlaceholder("Background Color"));
            inspectorScrollView.Add(CreatePlaceholder("Opacity"));

            // - Text settings
            AddSectionTitle(inspectorScrollView, "Text Settings");
            inspectorScrollView.Add(CreatePlaceholder("Font"));
            inspectorScrollView.Add(CreatePlaceholder("Font Size"));
            inspectorScrollView.Add(CreatePlaceholder("Text Color"));

            // - Add scroll view to inspector panel
            panel.Add(inspectorScrollView);
        }

        // - resable section title
        private void AddSectionTitle(VisualElement parent, string sectionName)
        {
            Label title = new Label(sectionName);
            title.style.fontSize = 13;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.marginTop = 12;
            title.style.marginBottom = 5;
            parent.Add(title);
        }

        // - temporary placeholder element
        private VisualElement CreatePlaceholder(string text)
        {
            VisualElement container = new VisualElement();

            container.style.backgroundColor = new Color(0.25f, 0.25f, 0.25f);

            container.style.paddingLeft = 8;
            container.style.paddingRight = 8;
            container.style.paddingTop = 7;
            container.style.paddingBottom = 7;
            container.style.marginBottom = 4;

            Label label = new Label(text);
            label.style.fontSize = 11;
            label.style.whiteSpace = WhiteSpace.Normal;
            label.style.flexShrink = 1;
            container.Add(label);

            return container;
        }
        
        private void SetCurrentProject(DialogueProject project)
        {
            // - Asssign the active project
            _currentProject = project;

            // - Reset the unsaved changes status
            _hasUnsavedChanges = false;

            // - Ensure the project has valid dialogue data
            EnsureProjectData();

            // - Update the windowtitle
            titleContent = new GUIContent(_currentProject != null ? _currentProject.projectName : "Dialogue Studio");

            // - Update the project information
            UpdateProjectStatus();
            
            // - Refresh the character editor
            RefreshCharacterEditor();
            RefreshPreview();

            // - Refresh the intterface
            rootVisualElement.MarkDirtyRepaint();
        }
        
        private void CreateNewProject()
        {
            // - Check for unsaved changes before creating a new project
            if (!ConfirmDiscardUnsavedChanges())
                return;
            
            // - Ask the user where to save the new project
            string assetPath = EditorUtility.SaveFilePanelInProject("Create Dialogue Project", "NewDialogueProject", "asset", "Choose a location for your new Dialogue Project.");

            // - Stop if the user cancels - (WHY DID I NOT ADD THIS BEFORE)
            if (string.IsNullOrEmpty(assetPath))
                return;

            // - Prevent overwriting an existing asset
            if (File.Exists(assetPath))
            {
                EditorUtility.DisplayDialog("Project Already Exists", "A project with this name already exists.", "OK");
                return;
            }

            // - Create a new Dialogue Project asset
            DialogueProject newProject = ScriptableObject.CreateInstance<DialogueProject>();
        
            newProject.projectName = Path.GetFileNameWithoutExtension(assetPath);
        
            AssetDatabase.CreateAsset(newProject, assetPath);
            AssetDatabase.SaveAssets();
        
            SetCurrentProject(newProject);
            Selection.activeObject = newProject;
        
            AssetDatabase.Refresh();
        }
        
        private void SaveCurrentProject()
        {
            // - Check if a project is currently active
            if (_currentProject == null)
            {
                EditorUtility.DisplayDialog("No Project Open", "There is no active Dialogue Project to save.", "OK");
                return;
            }

            // - Mark the project as modified
            EditorUtility.SetDirty(_currentProject);
            AssetDatabase.SaveAssets();
            
            // - Mark the project as saved
            _hasUnsavedChanges = false;

            // - Update the project information
            UpdateProjectStatus();
            
            Debug.Log($"Dialogue Project '{_currentProject.projectName}' saved successfully.");
        }
        
        private void LoadProject()
        {
            // - Check for unsaved changes before loading another project
            if (!ConfirmDiscardUnsavedChanges())
                return;
            
            // - Open a file selection window
            string absolutePath = EditorUtility.OpenFilePanel("Load Dialogue Project", Application.dataPath, "asset");

            // - Stop if the user cancels
            if (string.IsNullOrEmpty(absolutePath))
                return;

            // - Convert the absolute path to a Unity asset path
            string assetPath = "Assets" + absolutePath.Substring(Application.dataPath.Length);
            
            
            DialogueProject loadedProject = AssetDatabase.LoadAssetAtPath<DialogueProject>(assetPath);

            // - Check if the selected asset is a Dialogue Project
            if (loadedProject == null)
            {
                EditorUtility.DisplayDialog("Invalid Project", "The selected file is not a valid Dialogue Studio Project.", "OK");
                return;
            }

            // - Set the loaded project as the active project
            SetCurrentProject(loadedProject);
            Selection.activeObject = loadedProject;
            
            Debug.Log($"Dialogue Project '{loadedProject.projectName}' loaded successfully.");
        }
        
        private void UpdateProjectStatus()
        {
            // - Check if a project is currently active
            if (_currentProject == null)
            {
                _projectNameLabel.text = "No Project Open";
                _projectStatusLabel.text = "";
                return;
            }

            // - Display the active project name
            _projectNameLabel.text = _currentProject.projectName;

            // - Only display a status when changes are unsaved
            _projectStatusLabel.text = _hasUnsavedChanges ? "Unsaved Changes" : "";
        }
        
        private void MarkProjectDirty()
        {
            // - Stop if no project is active
            if (_currentProject == null)
                return;

            // - Mark the project as having unssaved changes
            _hasUnsavedChanges = true;

            // - Update the displayed project status
            UpdateProjectStatus();
        }
        
        private bool ConfirmDiscardUnsavedChanges()
        {
            // - Continue immediately  if there are no unsaved changes
            if (!_hasUnsavedChanges)
                return true;

            // - Ask the user wether unsaved changes can be discarted
            return EditorUtility.DisplayDialog("Unsaved Changes", "This project contains unsaved changes. Do you want to continue without saving?", "Discard Changes", "Cancel");
        }
        
        private void EnsureProjectData()
        {
            // - Check if a project is active
            if (_currentProject == null)
                return;

            // - Initialize the dialogue scene list if necessary
            if (_currentProject.dialogueScenes == null)
                _currentProject.dialogueScenes = new System.Collections.Generic.List<DialogueSceneData>();

            // - Create a default dialogue scene if none exists
            if (_currentProject.dialogueScenes.Count == 0)
            {
                DialogueSceneData newScene = new DialogueSceneData();
                newScene.sceneName = "Dialogue 1";

                _currentProject.dialogueScenes.Add(newScene);

                // - Mark the project as modified
                EditorUtility.SetDirty(_currentProject);
                _hasUnsavedChanges = true;
            }

            // - Initialize missing character data
            DialogueSceneData currentScene = _currentProject.dialogueScenes[0];

            if (currentScene.character1 == null)
            {
                currentScene.character1 = new DialogueCharacterData();
                currentScene.character1.characterPosition = CharacterPosition.Left;

                EditorUtility.SetDirty(_currentProject);
                _hasUnsavedChanges = true;
            }

            if (currentScene.character2 == null)
            {
                currentScene.character2 = new DialogueCharacterData();
                currentScene.character2.characterPosition = CharacterPosition.Right;

                EditorUtility.SetDirty(_currentProject);
                _hasUnsavedChanges = true;
            }
        }
        
        
        private void BuildCharacterEditor()
        {
            // - Create the character editor container
            _characterEditorContainer = new VisualElement();

            // - Refresh the character editor content
            RefreshCharacterEditor();
        }
        
        private void RefreshCharacterEditor()
        {
            // - Check if the character editor exists
            if (_characterEditorContainer == null)
                return;

            // - Clear the previous character editor content
            _characterEditorContainer.Clear();
            
            AddSectionTitle(_characterEditorContainer, "Character Settings");

            // - Check if a project is active
            if (_currentProject == null)
            {
                _characterEditorContainer.Add(CreatePlaceholder("Open a Dialogue Project to edit characters."));
                return;
            }

            // - Check if dialogue scenes are available
            if (_currentProject.dialogueScenes == null || _currentProject.dialogueScenes.Count == 0)
            {
                _characterEditorContainer.Add(CreatePlaceholder("No Dialogue Scene available."));
                return;
            }

            // - Get the active dialogue scene
            DialogueSceneData currentScene = _currentProject.dialogueScenes[0];
            // - Check if character data exists
            if (currentScene.character1 == null || currentScene.character2 == null)
            {
                EnsureProjectData();
                currentScene = _currentProject.dialogueScenes[0];
            }

            // - Add character editor
            _characterEditorContainer.Add(CreateCharacterEditor("Character 1", currentScene.character1));
            _characterEditorContainer.Add(new VisualElement { style = { height = 12 } });
            _characterEditorContainer.Add(CreateCharacterEditor("Character 2", currentScene.character2));
        }
        
        // - Refresh the character preview
        private void RefreshPreview()
        {
            // - Check if preview elements exist
            if (_previewContainer == null || _character1PreviewImage == null || _character2PreviewImage == null)
                return;
            
            _previewContainer.Clear();
            
            if (_currentProject == null || _currentProject.dialogueScenes == null || _currentProject.dialogueScenes.Count == 0)
                return;

            // - Get the active dialogue scene
            DialogueSceneData currentScene = _currentProject.dialogueScenes[0];

            // - Check if character data exists
            if (currentScene.character1 == null || currentScene.character2 == null)
                return;

            // - Assign character sprites
            _character1PreviewImage.sprite = currentScene.character1.characterSprite;
            _character2PreviewImage.sprite = currentScene.character2.characterSprite;

            // - Show images only when a sprite is assigned
            _character1PreviewImage.style.display = currentScene.character1.characterSprite != null ? DisplayStyle.Flex : DisplayStyle.None;
            _character2PreviewImage.style.display =currentScene.character2.characterSprite != null ? DisplayStyle.Flex : DisplayStyle.None;

            // - Add characters according to their positions
            if (currentScene.character1.characterPosition == CharacterPosition.Right && currentScene.character2.characterPosition == CharacterPosition.Left)
            {
                _previewContainer.Add(_character2PreviewImage);
                _previewContainer.Add(_character1PreviewImage);
            }
            else
            {
                _previewContainer.Add(_character1PreviewImage);
                _previewContainer.Add(_character2PreviewImage);
            }
        }
        
        private VisualElement CreateCharacterEditor(string characterTitle, DialogueCharacterData characterData)
        {
            // - Create the character container
            VisualElement characterContainer = new VisualElement();

            // - Add the character section title
            AddSectionTitle(characterContainer, characterTitle);
            
            // - Create the character name field
            TextField characterNameField = new TextField("Character Name");
            characterNameField.style.flexDirection = FlexDirection.Column;
            characterNameField.style.minWidth = 0;
            characterNameField.labelElement.style.whiteSpace = WhiteSpace.Normal;
            characterNameField.value = characterData.characterName ?? "";

            characterNameField.RegisterValueChangedCallback(evt =>
            {
                // - Updated and Marked as Modified
                characterData.characterName = evt.newValue;
                MarkProjectDirty();
            });

            characterContainer.Add(characterNameField);

            // - Create the character sprite field
            ObjectField characterSpriteField = new ObjectField("Character Sprite");
            characterNameField.style.flexDirection = FlexDirection.Column;
            characterNameField.style.minWidth = 0;
            characterNameField.labelElement.style.whiteSpace = WhiteSpace.Normal;
            characterSpriteField.objectType = typeof(Sprite);
            characterSpriteField.allowSceneObjects = false;
            characterSpriteField.value = characterData.characterSprite;

            characterSpriteField.RegisterValueChangedCallback(evt =>
            {
                // - Updated and Marked as Modified
                characterData.characterSprite = evt.newValue as Sprite;
                MarkProjectDirty();
                RefreshPreview();
            });

            characterContainer.Add(characterSpriteField);

            // - Create the profile picture field
            ObjectField profilePictureField = new ObjectField("Profile Picture");
            characterNameField.style.flexDirection = FlexDirection.Column;
            characterNameField.style.minWidth = 0;
            characterNameField.labelElement.style.whiteSpace = WhiteSpace.Normal;
            profilePictureField.objectType = typeof(Sprite);
            profilePictureField.allowSceneObjects = false;
            profilePictureField.value = characterData.profilePicture;

            profilePictureField.RegisterValueChangedCallback(evt =>
            {
                // - Updated and Marked as Modified
                characterData.profilePicture = evt.newValue as Sprite;
                MarkProjectDirty();
                RefreshPreview();
            });

            characterContainer.Add(profilePictureField);

            // - Create the character position field
            EnumField characterPositionField = new EnumField("Character Position", characterData.characterPosition);
            characterNameField.style.flexDirection = FlexDirection.Column;
            characterNameField.style.minWidth = 0;
            characterNameField.labelElement.style.whiteSpace = WhiteSpace.Normal;

            characterPositionField.RegisterValueChangedCallback(evt =>
            {
                // - Updated and Marked as Modified
                characterData.characterPosition = (CharacterPosition)evt.newValue;
                MarkProjectDirty();
                RefreshPreview();
            });

            characterContainer.Add(characterPositionField);
            return characterContainer;
        }
    }
}
