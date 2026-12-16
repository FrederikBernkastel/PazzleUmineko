using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitchWindow : EditorWindow
{
    private const string SearchFolder = "Assets"; // папка со сценами
    private const string TemplatesPath = "Assets/Editor/SceneTemplates"; // где храним шаблоны

    // Структура группы: название группы + список сцен внутри
    private class SceneGroup
    {
        public string GroupName;
        public List<string> ScenePaths = new List<string>();
        public List<string> SceneNames = new List<string>();
        public bool IsExpanded = true; // состояние: раскрыта или нет
    }

    private List<SceneGroup> _groups = new List<SceneGroup>();
    private Vector2 _scrollPos; // позиция прокрутки

    // Шаблоны: имя -> список путей сцен
    private Dictionary<string, List<string>> _templates = new Dictionary<string, List<string>>();
    private int _selectedTemplateIndex = -1; // храним индекс явно

    [MenuItem("Window/Grouped Scene List")]
    private static void ShowWindow()
    {
        var w = GetWindow<SceneSwitchWindow>("Scenes");
        w.minSize = new Vector2(240, 120);
        w.maxSize = new Vector2(400, 600);
    }

    private void OnEnable()
    {
        RefreshList();
        LoadTemplates();
    }

    private void OnGUI()
    {
        // ---Панель шаблонов(верх)-- -
        EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
        GUILayout.Label("Шаблоны:", EditorStyles.boldLabel, GUILayout.Width(70));

        string[] templateNames = _templates.Keys.ToArray();
        if (templateNames.Length > 0)
        {
            // ИСПРАВЛЕНО: теперь индекс сохраняется и проверяется корректно
            _selectedTemplateIndex = EditorGUILayout.Popup(_selectedTemplateIndex, templateNames, GUILayout.Height(24));

            if (_selectedTemplateIndex >= 0 && _selectedTemplateIndex < templateNames.Length)
            {
                string name = templateNames[_selectedTemplateIndex];

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Загрузить", GUILayout.Width(65)))
                {
                    EditorSceneManager.SaveOpenScenes();
                    LoadTemplate(name);
                }
                if (GUILayout.Button("Удалить", GUILayout.Width(65)))
                {
                    _templates.Remove(name);
                    SaveTemplates();
                    Repaint();
                    // Сброс индекса, чтобы не указывал на удалённое
                    if (_selectedTemplateIndex >= _templates.Count)
                        _selectedTemplateIndex = _templates.Count - 1;
                    if (_selectedTemplateIndex < 0)
                        _selectedTemplateIndex = -1;
                }
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                // Если индекс стал невалидным (например, удалили все шаблоны)
                _selectedTemplateIndex = -1;
                GUILayout.Label("Выберите шаблон", EditorStyles.miniLabel);
            }
        }
        else
        {
            GUILayout.Label("Нет шаблонов", EditorStyles.miniLabel);
        }

        GUILayout.Space(5);
        if (GUILayout.Button("Сохранить как шаблон", GUILayout.ExpandWidth(true)))
            SaveCurrentOpenScenesAsTemplate();

        EditorGUILayout.EndHorizontal();
        GUILayout.Space(8);

        GUILayout.Label("Сцены", EditorStyles.boldLabel);

        if (_groups.Count == 0)
        {
            EditorGUILayout.HelpBox("Сцен не найдено в папке " + SearchFolder, MessageType.Warning);
            return;
        }

        // Прокрутка всего списка
        _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);

        foreach (var group in _groups)
        {
            // Кнопка-переключатель группы
            EditorGUILayout.BeginHorizontal();

            string arrow = group.IsExpanded ? "▼" : "▶";
            if (GUILayout.Button(arrow, GUILayout.Width(20), GUILayout.Height(20)))
            {
                group.IsExpanded = !group.IsExpanded;
            }

            // Название группы — выразительно и заметно
            GUIStyle groupStyle = new GUIStyle(EditorStyles.boldLabel);
            groupStyle.fontSize = 13;
            GUILayout.Label(group.GroupName, groupStyle, GUILayout.ExpandWidth(true));

            EditorGUILayout.EndHorizontal();

            // Если группа раскрыта — показываем сцены
            if (group.IsExpanded)
            {
                // Отступ, чтобы сцены визуально «внутри» группы
                EditorGUI.IndentLevelScope indent = new EditorGUI.IndentLevelScope(1);

                for (int i = 0; i < group.ScenePaths.Count; i++)
                {
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Label(group.ScenePaths[i], GUILayout.ExpandWidth(true));

                    if (GUILayout.Button("Открыть", GUILayout.Width(65)))
                    {
                        OpenScene(group.ScenePaths[i], OpenSceneMode.Single);
                    }

                    if (GUILayout.Button("Открыть+", GUILayout.Width(65)))
                    {
                        OpenScene(group.ScenePaths[i], OpenSceneMode.Additive);
                    }

                    EditorGUILayout.EndHorizontal();
                }

                // Тонкая линия-разделитель после группы (для читаемости)
                EditorGUILayout.Space(4);
                GUILayout.Box("", GUILayout.Height(1), GUILayout.ExpandWidth(true));
            }
            else
            {
                // Если свернута — рисуем разделитель сразу
                EditorGUILayout.Space(4);
                GUILayout.Box("", GUILayout.Height(1), GUILayout.ExpandWidth(true));
            }
        }

        EditorGUILayout.EndScrollView();
    }

    public void RefreshList()
    {
        _groups.Clear();
        var tempGroups = new Dictionary<string, SceneGroup>();

        string[] guids = AssetDatabase.FindAssets("t:Scene");

        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.StartsWith(SearchFolder))
                continue;

            string name = Path.GetFileNameWithoutExtension(path);
            string parentDir = Path.GetDirectoryName(path);
            string groupName = Path.GetFileName(parentDir);

            if (!tempGroups.ContainsKey(groupName))
            {
                var g = new SceneGroup { GroupName = groupName, IsExpanded = true };
                tempGroups[groupName] = g;
                _groups.Add(g);
            }

            var gRef = tempGroups[groupName];
            gRef.ScenePaths.Add(path);
            gRef.SceneNames.Add(name);
        }

        _groups = _groups.OrderBy(g => g.GroupName).ToList();

        foreach (var g in _groups)
        {
            var sorted = g.ScenePaths
                .Zip(g.SceneNames, (p, n) => (p, n))
                .OrderBy(x => x.n)
                .ToList();

            g.ScenePaths = sorted.Select(x => x.p).ToList();
            g.SceneNames = sorted.Select(x => x.n).ToList();
        }
    }

    private void OpenScene(string path, OpenSceneMode mode)
    {
        if (!string.IsNullOrEmpty(path) && File.Exists(path))
        {
            EditorSceneManager.OpenScene(path, mode);
            Debug.Log("[SceneSwitchWindow] Opened: " + path);
        }
        else
        {
            Debug.LogError("[SceneSwitchWindow] Scene not found: " + path);
        }
    }

    private void SaveCurrentOpenScenesAsTemplate()
    {
        string name = EditorUtility.SaveFilePanel("Сохранить шаблон сцен", TemplatesPath, "MyTemplate", "asset");
        if (string.IsNullOrEmpty(name)) return;

        List<string> currentPaths = new List<string>();

        int count = SceneManager.sceneCount;
        Scene[] openScenes = new Scene[count];
        for (int i = 0; i < count; i++)
        {
            openScenes[i] = SceneManager.GetSceneAt(i);
        }

        for (int i = 0; i < openScenes.Length; i++)
        {
            Scene s = openScenes[i];
            if (!string.IsNullOrEmpty(s.path) && s.path.StartsWith("Assets/"))
                currentPaths.Add(s.path);
        }

        if (currentPaths.Count == 0)
        {
            EditorUtility.DisplayDialog("Ошибка", "Нет открытых сцен для сохранения в шаблон.", "OK");
            return;
        }

        // Сохраняем в словарь и на диск
        string templateName = Path.GetFileNameWithoutExtension(name);
        _templates[templateName] = currentPaths;
        SaveTemplates();

        Debug.Log("[SceneTemplateTab] Шаблон сохранён: " + templateName);
        Repaint();
    }

    private void SaveTemplates()
    {
        // Создаём папку, если нет
        if (!Directory.Exists(TemplatesPath))
            Directory.CreateDirectory(TemplatesPath);

        string json = System.Text.Json.JsonSerializer.Serialize(_templates);
        File.WriteAllText(Path.Combine(TemplatesPath, "templates.json"), json);
    }

    private void LoadTemplate(string name)
    {
        if (!_templates.ContainsKey(name)) return;
        List<string> paths = _templates[name];

        if (paths.Count == 0)
        {
            Debug.LogWarning($"[SceneTemplateTab] Шаблон '{name}' пустой.");
            return;
        }

        Debug.Log($"[SceneTemplateTab] Загрузка шаблона '{name}'...");

        EditorUtility.DisplayProgressBar("Загрузка шаблона", "Открываем сцены...", 0f);

        // 1. Сначала открываем ПЕРВУЮ сцену в режиме Single.
        // Это штатный способ редактора: он сам закроет ВСЕ текущие сцены и оставит только эту.
        string firstScenePath = paths[0];
        if (!string.IsNullOrEmpty(firstScenePath) && File.Exists(firstScenePath))
        {
            EditorSceneManager.OpenScene(firstScenePath, OpenSceneMode.Single);
            Debug.Log($"[SceneTemplateTab] Первая сцена загружена (Single): {firstScenePath}");
        }
        else
        {
            EditorUtility.ClearProgressBar();
            Debug.LogError($"[SceneTemplateTab] Первая сцена не найдена: {firstScenePath}");
            return;
        }

        // 2. Догружаем остальные сцены из шаблона в Additive
        int openedCount = 1; // первая уже открыта
        for (int i = 1; i < paths.Count; i++)
        {
            float progress = (float)(i) / paths.Count;
            EditorUtility.DisplayProgressBar("Загрузка шаблона", $"Открываем сцену {i + 1}/{paths.Count}", progress);

            string path = paths[i];
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                openedCount++;
            }
            else
            {
                Debug.LogWarning("[SceneTemplateTab] Сцена не найдена (пропущена): " + path);
            }
        }

        EditorUtility.ClearProgressBar();
        Debug.Log($"[SceneTemplateTab] Загружено сцен из шаблона '{name}': {openedCount}");
    }

    private void LoadTemplates()
    {
        _templates.Clear();
        string filePath = Path.Combine(TemplatesPath, "templates.json");
        if (!File.Exists(filePath)) return;

        try
        {
            string json = File.ReadAllText(filePath);
            _templates = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json) ?? new Dictionary<string, List<string>>();
        }
        catch
        {
            Debug.LogError("[SceneTemplateTab] Ошибка загрузки шаблонов. Файл может быть повреждён.");
        }
    }
}