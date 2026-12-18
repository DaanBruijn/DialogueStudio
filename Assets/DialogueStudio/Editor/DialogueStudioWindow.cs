using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using System.IO;

// - DialogueStudio Window script - Handles everything for the Window and the functionallityu
// - Daniel Bruijn

namespace DialogueStudio
{
    public class DialogueStudioWindow : EditorWindow
    {
        // - Current active dialogue project
        private DialogueProject _currentProject;
        
        // - Tracks whether the active project has unsaved changes
        private bool _hasUnsavedChanges;
        
        // - Project information displayed in Header
        private Label _projectNameLabel;
        private Label _projectStatusLabel;
        private Label _speakerNamePreview;
        private Label _dialogueTextPreview;
        private VisualElement _projectInfoContainer;
        private VisualElement _characterEditorContainer;
        private VisualElement _dialogueEditorContainer;
        private VisualElement _previewContainer;
        private VisualElement _sceneListContainer;
        private VisualElement _dialogueBoxPreview;
        private Image _character1PreviewImage;
        private Image _character2PreviewImage;
        private int _selectedSceneIndex;
        private string _savedProjectSnapshot;
        
        private const float MIN_WINDOW_WIDTH = 900f;
        private const float MIN_WINDOW_HEIGHT = 600f;

        private const float LEFT_PANEL_WIDTH = 200f;
        private const float RIGHT_PANEL_WIDTH = 260f;
        
        /// <summary>
        /// - Window Initialization
        /// </summary>
        // - Opens Dialogue Studio through the Unity Tools menu
        [MenuItem("Tools/Dialogue Studio")]
        public static void OpenWindow()
        {
            DialogueStudioWindow window = GetWindow<DialogueStudioWindow>();
            
            window.titleContent = new GUIContent("Dialogue Studio");
            window.minSize = new Vector2(MIN_WINDOW_WIDTH, MIN_WINDOW_HEIGHT);
        }
        
        // - Rebuilds the window UI whenever Unity creates the editor GUI.
        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.Clear();
            
            root.style.paddingLeft = 10;
            root.style.paddingRight = 10;
            root.style.paddingTop = 10;
            root.style.paddingBottom = 10;
            
            BuildHeader(root);
            BuildMainLayout(root);
        }
        
        /// <summary>
        /// - UI Layout
        /// </summary>
        private void BuildHeader(VisualElement root)
        {
            VisualElement header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;
            header.style.height = 45;
            header.style.marginBottom = 5;
            
            Label title = new Label("Dialogue Studio");
            title.style.fontSize = 20;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.flexGrow = 1;
            header.Add(title);
            
            Button newButton = new Button();
            newButton.text = "New";
            newButton.clicked += CreateNewProject;
            header.Add(newButton);
            
            Button saveButton = new Button();
            saveButton.text = "Save";
            saveButton.clicked += SaveCurrentProject;
            header.Add(saveButton);
            
            Button loadButton = new Button();
            loadButton.text = "Load";
            loadButton.clicked += LoadProject;
            header.Add(loadButton);
            
            root.Add(header);
            
            _projectInfoContainer = new VisualElement();
            _projectInfoContainer.style.flexDirection = FlexDirection.Row;
            _projectInfoContainer.style.alignItems = Align.Center;
            _projectInfoContainer.style.height = 30;
            _projectInfoContainer.style.marginBottom = 10;
            
            _projectNameLabel = new Label();
            _projectNameLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _projectNameLabel.style.marginRight = 10;

            _projectStatusLabel = new Label();
            _projectStatusLabel.style.color = new Color(0.9f, 0.7f, 0.2f);
            
            _projectInfoContainer.Add(_projectNameLabel);
            _projectInfoContainer.Add(_projectStatusLabel);
            
            root.Add(_projectInfoContainer);
            
            UpdateProjectStatus();
        }
        
        private void BuildMainLayout(VisualElement root)
        {
            VisualElement mainLayout = new VisualElement();

            mainLayout.style.flexDirection = FlexDirection.Row;
            mainLayout.style.flexGrow = 1;
            
            VisualElement leftPanel = CreatePanel("Project", LEFT_PANEL_WIDTH);
            BuildLeftPanel(leftPanel);
            
            VisualElement centerPanel = CreatePanel("Preview", -1);
            centerPanel.style.flexGrow = 1;
            BuildCenterPanel(centerPanel);
            
            VisualElement rightPanel = CreatePanel("Inspector", RIGHT_PANEL_WIDTH);
            BuildRightPanel(rightPanel);
            
            mainLayout.Add(leftPanel);
            mainLayout.Add(centerPanel);
            mainLayout.Add(rightPanel);
            root.Add(mainLayout);
        }
        
        private VisualElement CreatePanel(string panelName, float panelWidth)
        {
            VisualElement panel = new VisualElement();
            
            if (panelWidth > 0)
                panel.style.width = panelWidth;
            
            panel.style.backgroundColor = new Color(0.18f, 0.18f, 0.18f);
            
            panel.style.paddingLeft = 10;
            panel.style.paddingRight = 10;
            panel.style.paddingTop = 10;
            panel.style.paddingBottom = 10;

            panel.style.marginRight = 5;
            panel.style.marginLeft = 5;
            
            Label title = new Label(panelName);
            title.style.fontSize = 15;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.marginBottom = 12;
            panel.Add(title);

            return panel;
        }
        
        private void BuildLeftPanel(VisualElement panel)
        {
            _sceneListContainer = new VisualElement();
            panel.Add(_sceneListContainer);

            RefreshSceneList();

            AddSectionTitle(panel, "Characters");
            panel.Add(CreatePlaceholder("+ Import Character"));
            panel.Add(CreatePlaceholder("Character 1"));
            panel.Add(CreatePlaceholder("Character 2"));

            AddSectionTitle(panel, "Presets");
            panel.Add(CreatePlaceholder("Dialogue Styles"));
            panel.Add(CreatePlaceholder("Animation Presets"));
        }
        
        private void BuildCenterPanel(VisualElement panel)
        {
            Label previewTitle = new Label("Dialogue Preview");
            previewTitle.style.marginBottom = 10;
            panel.Add(previewTitle);
            
            _previewContainer = new VisualElement();
            _previewContainer.style.flexGrow = 1;
            _previewContainer.style.backgroundColor = new Color(0.12f, 0.12f, 0.12f);
            _previewContainer.style.paddingLeft = 30;
            _previewContainer.style.paddingRight = 30;
            
            _character1PreviewImage = new Image();
            _character1PreviewImage.scaleMode = ScaleMode.ScaleToFit;
            _character1PreviewImage.style.position = Position.Absolute;
            _character1PreviewImage.style.width = 180;
            _character1PreviewImage.style.height = 320;
            
            _character2PreviewImage = new Image();
            _character2PreviewImage.scaleMode = ScaleMode.ScaleToFit;
            _character2PreviewImage.style.position = Position.Absolute;
            _character2PreviewImage.style.width = 180;
            _character2PreviewImage.style.height = 320;
            
            panel.Add(_previewContainer);
            _previewContainer.style.position = Position.Relative;
            
            // - Temp Dialogue Box
            BuildDialogueBoxPreview();
            _previewContainer.Add(_dialogueBoxPreview);
        }
        
        private void BuildRightPanel(VisualElement panel)
        {
            ScrollView inspectorScrollView = new ScrollView(ScrollViewMode.Vertical);
            inspectorScrollView.style.flexGrow = 1;
            inspectorScrollView.style.flexShrink = 1;
            inspectorScrollView.style.minWidth = 0;
            
            BuildCharacterEditor();
            
            inspectorScrollView.Add(_characterEditorContainer);
            
            BuildDialogueEditor();
            inspectorScrollView.Add(_dialogueEditorContainer);
            
            inspectorScrollView.Add(CreatePlaceholder("Scale"));
            inspectorScrollView.Add(CreatePlaceholder("Expression"));
            
            AddSectionTitle(inspectorScrollView, "Dialogue Box");
            inspectorScrollView.Add(CreatePlaceholder("Frame Style"));
            inspectorScrollView.Add(CreatePlaceholder("Background Color"));
            inspectorScrollView.Add(CreatePlaceholder("Opacity"));
            
            AddSectionTitle(inspectorScrollView, "Text Settings");
            inspectorScrollView.Add(CreatePlaceholder("Font"));
            inspectorScrollView.Add(CreatePlaceholder("Font Size"));
            inspectorScrollView.Add(CreatePlaceholder("Text Color"));
            
            panel.Add(inspectorScrollView);
        }
        
        private void BuildDialogueBoxPreview()
        {
            _dialogueBoxPreview = new VisualElement();

            _dialogueBoxPreview.style.position = Position.Absolute;
            _dialogueBoxPreview.style.left = 20;
            _dialogueBoxPreview.style.right = 20;
            _dialogueBoxPreview.style.bottom = 20;
            _dialogueBoxPreview.style.height = 140;
            _dialogueBoxPreview.style.backgroundColor = new Color(0f, 0f, 0f, 0.85f);
            _dialogueBoxPreview.style.paddingLeft = 15;
            _dialogueBoxPreview.style.paddingRight = 15;
            _dialogueBoxPreview.style.paddingTop = 10;
            _dialogueBoxPreview.style.paddingBottom = 10;

            _speakerNamePreview = new Label("Speaker Name");
            _speakerNamePreview.style.fontSize = 18;
            _speakerNamePreview.style.unityFontStyleAndWeight = FontStyle.Bold;
            _speakerNamePreview.style.color = Color.white;

            _dialogueTextPreview = new Label("Dialogue text will appear here.");
            _dialogueTextPreview.style.fontSize = 16;
            _dialogueTextPreview.style.color = Color.white;
            _dialogueTextPreview.style.whiteSpace = WhiteSpace.Normal;
            _dialogueTextPreview.style.marginTop = 8;

            _dialogueBoxPreview.Add(_speakerNamePreview);
            _dialogueBoxPreview.Add(_dialogueTextPreview);
        }
        
        private void AddSectionTitle(VisualElement parent, string sectionName)
        {
            Label title = new Label(sectionName);
            title.style.fontSize = 13;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.marginTop = 12;
            title.style.marginBottom = 5;
            parent.Add(title);
        }
        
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
        
        /// <summary>
        /// - Project Management
        /// </summary>
        // - Centralizes project switching
        private void CreateNewProject()
        {
            if (!ConfirmDiscardUnsavedChanges())
                return;
            
            string assetPath = EditorUtility.SaveFilePanelInProject("Create Dialogue Project", "NewDialogueProject", "asset", "Choose a location for your new Dialogue Project.");
            
            if (string.IsNullOrEmpty(assetPath))
                return;
            
            if (File.Exists(assetPath))
            {
                EditorUtility.DisplayDialog("Project Already Exists", "A project with this name already exists.", "OK");
                return;
            }
            
            DialogueProject newProject = ScriptableObject.CreateInstance<DialogueProject>();
        
            newProject.projectName = Path.GetFileNameWithoutExtension(assetPath);
        
            AssetDatabase.CreateAsset(newProject, assetPath);
            AssetDatabase.SaveAssets();
        
            SetCurrentProject(newProject);
            Selection.activeObject = newProject;
        
            AssetDatabase.Refresh();
        }
        
        private void LoadProject()
        {
            if (!ConfirmDiscardUnsavedChanges())
                return;
            
            string absolutePath = EditorUtility.OpenFilePanel("Load Dialogue Project", Application.dataPath, "asset");
            
            if (string.IsNullOrEmpty(absolutePath))
                return;
            
            // - Convert the selected absolute file path into a Unity project-relative asset path.
            string assetPath = "Assets" + absolutePath.Substring(Application.dataPath.Length);
            
            DialogueProject loadedProject = AssetDatabase.LoadAssetAtPath<DialogueProject>(assetPath);
            if (loadedProject == null)
            {
                EditorUtility.DisplayDialog("Invalid Project", "The selected file is not a valid Dialogue Studio Project.", "OK");
                return;
            }
            
            SetCurrentProject(loadedProject);
            Selection.activeObject = loadedProject;
            
            Debug.Log($"Dialogue Project '{loadedProject.projectName}' loaded successfully.");
        }
        
        private void SaveCurrentProject()
        {
            if (_currentProject == null)
            {
                EditorUtility.DisplayDialog("No Project Open", "There is no active Dialogue Project to save.", "OK");
                return;
            }

            EditorUtility.SetDirty(_currentProject);
            AssetDatabase.SaveAssets();

            _savedProjectSnapshot = EditorJsonUtility.ToJson(_currentProject);

            _hasUnsavedChanges = false;

            UpdateProjectStatus();

            Debug.Log($"Dialogue Project '{_currentProject.projectName}' saved successfully.");
        }
        
        private void SetCurrentProject(DialogueProject project)
        {
            _currentProject = project;
            
            _selectedSceneIndex = 0;
            
            _hasUnsavedChanges = false;
            
            EnsureProjectData();
            _savedProjectSnapshot = _currentProject != null ? EditorJsonUtility.ToJson(_currentProject) : null;
            
            titleContent = new GUIContent(_currentProject != null ? _currentProject.projectName : "Dialogue Studio");
            
            UpdateProjectStatus();
            
            RefreshCharacterEditor();
            RefreshPreview();
            RefreshDialogueEditor();
            RefreshSceneList();
            
            rootVisualElement.MarkDirtyRepaint();
        }
        
        private bool ConfirmDiscardUnsavedChanges()
        {
            if (!_hasUnsavedChanges)
                return true;

            bool discardChanges = EditorUtility.DisplayDialog("Unsaved Changes", "This project contains unsaved changes. Do you want to continue without saving?", "Discard Changes", "Cancel");

            if (!discardChanges)
                return false;

            if (!string.IsNullOrEmpty(_savedProjectSnapshot))
            {
                EditorJsonUtility.FromJsonOverwrite(_savedProjectSnapshot, _currentProject);

                _hasUnsavedChanges = false;

                EnsureProjectData();

                UpdateProjectStatus();
                RefreshCharacterEditor();
                RefreshDialogueEditor();
                RefreshPreview();
                RefreshSceneList();

                rootVisualElement.MarkDirtyRepaint();
            }

            return true;
        }
        
        private void MarkProjectDirty()
        {
            if (_currentProject == null)
                return;
            
            _hasUnsavedChanges = true;
            UpdateProjectStatus();
        }
        
        private void UpdateProjectStatus()
        {
            if (_currentProject == null)
            {
                _projectNameLabel.text = "No Project Open";
                _projectStatusLabel.text = "";
                return;
            }
            
            _projectNameLabel.text = _currentProject.projectName;
            _projectStatusLabel.text = _hasUnsavedChanges ? "Unsaved Changes" : "";
        }
        
        /// <summary>
        /// - Scene Management
        /// </summary>
        // - Creates the minimum scene and character data needed by the editors and preview.
        private void CreateNewScene()
        {
            if (_currentProject == null)
                return;

            if (_currentProject.dialogueScenes == null)
                _currentProject.dialogueScenes = new System.Collections.Generic.List<DialogueSceneData>();

            DialogueSceneData newScene = new DialogueSceneData();

            newScene.sceneName = $"Dialogue {_currentProject.dialogueScenes.Count + 1}";

            _currentProject.dialogueScenes.Add(newScene);
            _selectedSceneIndex = _currentProject.dialogueScenes.Count - 1;

            MarkProjectDirty();

            RefreshSceneList();
            RefreshCharacterEditor();
            RefreshDialogueEditor();
            RefreshPreview();
        }
        
        private void RenameScene(int index)
        {
            if (_currentProject == null || index < 0 || index >= _currentProject.dialogueScenes.Count)
                return;

            DialogueSceneData scene = _currentProject.dialogueScenes[index];

            EditorInputDialog.Show("Rename Scene", "Enter a new scene name:", scene.sceneName, newName => 
                {
                    if (string.IsNullOrWhiteSpace(newName))
                        return;

                    scene.sceneName = newName.Trim();

                    MarkProjectDirty();
                    RefreshSceneList();
                }
            );
        }
        
        private void DeleteScene(int index)
        {
            if (_currentProject == null || _currentProject.dialogueScenes == null || index < 0 || index >= _currentProject.dialogueScenes.Count)
                return;

            if (_currentProject.dialogueScenes.Count <= 1)
            {
                EditorUtility.DisplayDialog("Cannot Delete Scene", "A Dialogue Project must contain at least one scene.", "OK");
                return;
            }

            DialogueSceneData scene = _currentProject.dialogueScenes[index];
            bool confirmDelete = EditorUtility.DisplayDialog("Delete Scene", $"Are you sure you want to delete '{scene.sceneName}'?", "Delete", "Cancel");

            if (!confirmDelete)
                return;

            _currentProject.dialogueScenes.RemoveAt(index);
            _selectedSceneIndex = Mathf.Clamp(_selectedSceneIndex, 0, _currentProject.dialogueScenes.Count - 1);

            MarkProjectDirty();

            RefreshSceneList();
            RefreshCharacterEditor();
            RefreshDialogueEditor();
            RefreshPreview();
        }
        
        private void SelectScene(int index)
        {
            if (_currentProject == null || index < 0 || index >= _currentProject.dialogueScenes.Count)
                return;

            _selectedSceneIndex = index;

            RefreshSceneList();
            RefreshCharacterEditor();
            RefreshDialogueEditor();
            RefreshPreview();
        }
        
        private DialogueSceneData GetCurrentScene()
        {
            if (_currentProject == null || _currentProject.dialogueScenes == null || _currentProject.dialogueScenes.Count == 0)
                return null;

            _selectedSceneIndex = Mathf.Clamp(_selectedSceneIndex, 0, _currentProject.dialogueScenes.Count - 1);

            return _currentProject.dialogueScenes[_selectedSceneIndex];
        }
        
        private void RefreshSceneList()
        {
            if (_sceneListContainer == null)
                return;

            _sceneListContainer.Clear();

            AddSectionTitle(_sceneListContainer, "Scene Settings");

            bool hasScenes = _currentProject != null && _currentProject.dialogueScenes != null && _currentProject.dialogueScenes.Count > 0;

            Button addSceneButton = new Button(CreateNewScene);
            addSceneButton.text = "+ Add Scene";
            _sceneListContainer.Add(addSceneButton);

            Button renameButton = new Button(() => RenameScene(_selectedSceneIndex));
            renameButton.text = "Rename Selected Scene";
            renameButton.SetEnabled(hasScenes);
            _sceneListContainer.Add(renameButton);

            Button deleteButton = new Button(() => DeleteScene(_selectedSceneIndex));
            deleteButton.text = "Delete Selected Scene";
            deleteButton.SetEnabled(hasScenes);
            _sceneListContainer.Add(deleteButton);

            AddSectionTitle(_sceneListContainer, "Scenes");

            if (!hasScenes)
            {
                _sceneListContainer.Add(CreatePlaceholder("No scenes available"));
                return;
            }

            for (int i = 0; i < _currentProject.dialogueScenes.Count; i++)
            {
                int sceneIndex = i;
                DialogueSceneData scene = _currentProject.dialogueScenes[i];

                string sceneName = string.IsNullOrWhiteSpace(scene.sceneName) ? $"Dialogue {i + 1}" : scene.sceneName;

                Button sceneButton = new Button(() => SelectScene(sceneIndex));
                sceneButton.text = sceneName;

                if (sceneIndex == _selectedSceneIndex)
                {
                    sceneButton.style.unityFontStyleAndWeight = FontStyle.Bold;
                }

                _sceneListContainer.Add(sceneButton);
            }
        }
        
        /// <summary>
        /// - Character Editor
        /// </summary>
        private void BuildCharacterEditor()
        {
            _characterEditorContainer = new VisualElement();
            RefreshCharacterEditor();
        }
        
        private VisualElement CreateCharacterEditor(string characterTitle, DialogueCharacterData characterData)
        {
            VisualElement characterContainer = new VisualElement();
            
            AddSectionTitle(characterContainer, characterTitle);
            
            TextField characterNameField = new TextField("Character Name");
            characterNameField.style.flexDirection = FlexDirection.Column;
            characterNameField.style.minWidth = 0;
            characterNameField.labelElement.style.whiteSpace = WhiteSpace.Normal;
            characterNameField.value = characterData.characterName ?? "";

            characterNameField.RegisterValueChangedCallback(evt =>
            {
                characterData.characterName = evt.newValue;
                MarkProjectDirty();
            });

            characterContainer.Add(characterNameField);
            
            ObjectField characterSpriteField = new ObjectField("Character Sprite");
            characterNameField.style.flexDirection = FlexDirection.Column;
            characterNameField.style.minWidth = 0;
            characterNameField.labelElement.style.whiteSpace = WhiteSpace.Normal;
            characterSpriteField.objectType = typeof(Sprite);
            characterSpriteField.allowSceneObjects = false;
            characterSpriteField.value = characterData.characterSprite;

            characterSpriteField.RegisterValueChangedCallback(evt =>
            {
                characterData.characterSprite = evt.newValue as Sprite;
                MarkProjectDirty();
                RefreshPreview();
            });

            characterContainer.Add(characterSpriteField);
            
            ObjectField profilePictureField = new ObjectField("Profile Picture");
            characterNameField.style.flexDirection = FlexDirection.Column;
            characterNameField.style.minWidth = 0;
            characterNameField.labelElement.style.whiteSpace = WhiteSpace.Normal;
            profilePictureField.objectType = typeof(Sprite);
            profilePictureField.allowSceneObjects = false;
            profilePictureField.value = characterData.profilePicture;

            profilePictureField.RegisterValueChangedCallback(evt =>
            {
                characterData.profilePicture = evt.newValue as Sprite;
                MarkProjectDirty();
                RefreshPreview();
            });

            characterContainer.Add(profilePictureField);
            
            Slider characterScaleField = new Slider("Character Scale", 0.1f, 3f);
            characterScaleField.value = characterData.characterScale;

            characterScaleField.showInputField = true;

            characterScaleField.RegisterValueChangedCallback(evt =>
            {
                characterData.characterScale = evt.newValue;
                MarkProjectDirty();
                RefreshPreview();
            });

            characterContainer.Add(characterScaleField);
            
            Slider positionXField = new Slider("Position X", 0f, 100f);
            positionXField.value = characterData.positionX;
            positionXField.showInputField = true;

            positionXField.RegisterValueChangedCallback(evt =>
            {
                characterData.positionX = evt.newValue;
                MarkProjectDirty();
                RefreshPreview();
            });

            characterContainer.Add(positionXField);

            Slider positionYField = new Slider("Position Y", 0f, 100f);
            positionYField.value = characterData.positionY;
            positionYField.showInputField = true;

            positionYField.RegisterValueChangedCallback(evt =>
            {
                characterData.positionY = evt.newValue;
                MarkProjectDirty();
                RefreshPreview();
            });

            characterContainer.Add(positionYField);
            return characterContainer;
        }
        
        private void RefreshCharacterEditor()
        {
            if (_characterEditorContainer == null)
                return;
            
            _characterEditorContainer.Clear();
            
            AddSectionTitle(_characterEditorContainer, "Character Settings");
            
            if (_currentProject == null)
            {
                _characterEditorContainer.Add(CreatePlaceholder("Open a Dialogue Project to edit characters."));
                return;
            }
            
            if (_currentProject.dialogueScenes == null || _currentProject.dialogueScenes.Count == 0)
            {
                _characterEditorContainer.Add(CreatePlaceholder("No Dialogue Scene available."));
                return;
            }
            
            DialogueSceneData currentScene = GetCurrentScene();

            if (currentScene == null)
                return;
            
            if (currentScene.character1 == null || currentScene.character2 == null)
            {
                EnsureProjectData();
                currentScene = GetCurrentScene();
            }

            _characterEditorContainer.Add(CreateCharacterEditor("Character 1", currentScene.character1));
            _characterEditorContainer.Add(new VisualElement { style = { height = 12 } });
            _characterEditorContainer.Add(CreateCharacterEditor("Character 2", currentScene.character2));
        }
        
        /// <summary>
        /// - Dialogue Editor
        /// </summary>
        private void BuildDialogueEditor()
        {
            _dialogueEditorContainer = new VisualElement();
            RefreshDialogueEditor();
        }
        
        private void RefreshDialogueEditor()
        {
            if (_dialogueEditorContainer == null)
                return;
            
            _dialogueEditorContainer.Clear();
            AddSectionTitle(_dialogueEditorContainer, "Dialogue Editor");
            
            if (_currentProject == null)
            {
                _dialogueEditorContainer.Add(CreatePlaceholder("Open a Dialogue Project to edit dialogue."));
                return;
            }
            
            if (_currentProject.dialogueScenes == null || _currentProject.dialogueScenes.Count == 0)
            {
                _dialogueEditorContainer.Add(CreatePlaceholder("No Dialogue Scene available."));
                return;
            }
            
            DialogueSceneData currentScene = GetCurrentScene();

            if (currentScene == null)
                return;
            
            TextField speakerNameField = new TextField("Speaker Name");
            speakerNameField.value = currentScene.speakerName ?? "";

            // - UI field callbacks write changes back to the scene data and update the dirty state.
            speakerNameField.RegisterValueChangedCallback(evt =>
            {
                currentScene.speakerName = evt.newValue;
                MarkProjectDirty();
            });

            _dialogueEditorContainer.Add(speakerNameField);
            
            TextField dialogueTextField = new TextField("Dialogue Text");
            dialogueTextField.multiline = true;
            dialogueTextField.value = currentScene.dialogueText ?? "";
            dialogueTextField.style.height = 100;

            dialogueTextField.RegisterValueChangedCallback(evt =>
            {
                currentScene.dialogueText = evt.newValue;
                MarkProjectDirty();
            });

            _dialogueEditorContainer.Add(dialogueTextField);
            
            // - Color
            ColorField dialogueBoxColorField = new ColorField("Dialogue Box Color");
            dialogueBoxColorField.value = currentScene.dialogueBoxColor;

            dialogueBoxColorField.RegisterValueChangedCallback(evt =>
            {
                currentScene.dialogueBoxColor = evt.newValue;
                MarkProjectDirty();
                RefreshPreview();
            });

            _dialogueEditorContainer.Add(dialogueBoxColorField);
            
            // - Opacity
            Slider dialogueBoxOpacityField = new Slider("Dialogue Box Opacity", 0f, 1f);
            dialogueBoxOpacityField.value = currentScene.dialogueBoxOpacity;
            dialogueBoxOpacityField.showInputField = true;

            dialogueBoxOpacityField.RegisterValueChangedCallback(evt =>
            {
                currentScene.dialogueBoxOpacity = evt.newValue;
                MarkProjectDirty();
                RefreshPreview();
            });

            _dialogueEditorContainer.Add(dialogueBoxOpacityField);
            
            // - Text Color
            ColorField textColorField = new ColorField("Text Color");
            textColorField.value = currentScene.textColor;

            textColorField.RegisterValueChangedCallback(evt =>
            {
                currentScene.textColor = evt.newValue;
                MarkProjectDirty();
                RefreshPreview();
            });

            _dialogueEditorContainer.Add(textColorField);
            
            // - Text size
            IntegerField fontSizeField = new IntegerField("Font Size");
            fontSizeField.value = currentScene.fontSize;
            fontSizeField.value = Mathf.Clamp(fontSizeField.value, 0, 72);

            fontSizeField.RegisterValueChangedCallback(evt =>
            {
                currentScene.fontSize = Mathf.Clamp(evt.newValue, 0, 72);
                fontSizeField.SetValueWithoutNotify(currentScene.fontSize);
                MarkProjectDirty();
                RefreshPreview();
            });

            _dialogueEditorContainer.Add(fontSizeField);
        }
        
        /// <summary>
        /// -Preview Management
        /// </summary>
        private void RefreshPreview()
        {
            if (_previewContainer == null || _character1PreviewImage == null || _character2PreviewImage == null || _dialogueBoxPreview == null)
                return;
            if (_currentProject == null || _currentProject.dialogueScenes == null || _currentProject.dialogueScenes.Count == 0)
                return;

            DialogueSceneData currentScene = GetCurrentScene();

            if (currentScene == null)
                return;

            _dialogueBoxPreview.style.backgroundColor = new Color(currentScene.dialogueBoxColor.r, currentScene.dialogueBoxColor.g, currentScene.dialogueBoxColor.b, currentScene.dialogueBoxOpacity);

            _speakerNamePreview.style.color = currentScene.textColor;
            _dialogueTextPreview.style.color = currentScene.textColor;

            _speakerNamePreview.style.fontSize = currentScene.fontSize;
            _dialogueTextPreview.style.fontSize = currentScene.fontSize;

            _speakerNamePreview.text = string.IsNullOrWhiteSpace(currentScene.speakerName) ? "Speaker" : currentScene.speakerName;
            _dialogueTextPreview.text = string.IsNullOrWhiteSpace(currentScene.dialogueText) ? "Dialogue text will appear here." : currentScene.dialogueText;

            if (currentScene.character1 == null || currentScene.character2 == null)
                return;

            _character1PreviewImage.sprite = currentScene.character1.characterSprite;
            _character2PreviewImage.sprite = currentScene.character2.characterSprite;

            _character1PreviewImage.style.scale = new Scale(new Vector3(currentScene.character1.characterScale, currentScene.character1.characterScale, 1f));
            _character2PreviewImage.style.scale = new Scale(new Vector3(currentScene.character2.characterScale, currentScene.character2.characterScale, 1f));

            _character1PreviewImage.style.left = Length.Percent(currentScene.character1.positionX);
            _character1PreviewImage.style.bottom = Length.Percent(currentScene.character1.positionY);

            _character2PreviewImage.style.left = Length.Percent(currentScene.character2.positionX);
            _character2PreviewImage.style.bottom = Length.Percent(currentScene.character2.positionY);

            _character1PreviewImage.style.display = currentScene.character1.characterSprite != null ? DisplayStyle.Flex : DisplayStyle.None;
            _character2PreviewImage.style.display = currentScene.character2.characterSprite != null ? DisplayStyle.Flex : DisplayStyle.None;

            _previewContainer.Add(_character1PreviewImage);
            _previewContainer.Add(_character2PreviewImage);
            _previewContainer.Add(_dialogueBoxPreview);
        }
        
        /// <summary>
        /// - Data Initilialization
        /// </summary>
        private void EnsureProjectData()
        {
            if (_currentProject == null)
                return;
            
            if (_currentProject.dialogueScenes == null)
                _currentProject.dialogueScenes = new System.Collections.Generic.List<DialogueSceneData>();
            
            if (_currentProject.dialogueScenes.Count == 0)
            {
                DialogueSceneData newScene = new DialogueSceneData();
                newScene.sceneName = "Dialogue 1";

                _currentProject.dialogueScenes.Add(newScene);
                
                EditorUtility.SetDirty(_currentProject);
                _hasUnsavedChanges = true;
            }
            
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
    }
}