#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public class BulkScriptGenerator : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private List<string> scriptNames = new List<string>();

    private const string TARGET_FOLDER = "Assets/_Script";

    [ContextMenu("Generate Scripts")]
    private void GenerateScripts()
    {
        if (scriptNames == null || scriptNames.Count == 0)
        {
            Debug.LogWarning("Script name list is empty.");
            return;
        }

        // Ensure folder exists
        if (!AssetDatabase.IsValidFolder(TARGET_FOLDER))
        {
            Directory.CreateDirectory(TARGET_FOLDER);
            AssetDatabase.Refresh();
        }

        foreach (var scriptName in scriptNames)
        {
            if (string.IsNullOrWhiteSpace(scriptName))
                continue;

            string filePath = Path.Combine(TARGET_FOLDER, scriptName + ".cs");

            if (File.Exists(filePath))
            {
                Debug.LogWarning($"Script already exists: {scriptName}");
                continue;
            }

            string scriptContent = GenerateScriptTemplate(scriptName);

            File.WriteAllText(filePath, scriptContent);
            Debug.Log($"Created script: {scriptName}");
        }

        AssetDatabase.Refresh();
    }

    private string GenerateScriptTemplate(string className)
    {
        return
$@"using UnityEngine;

public class {className} : MonoBehaviour
{{
    private void Awake()
    {{
        
    }}

    private void Start()
    {{
        
    }}

    private void Update()
    {{
        
    }}
}}";
    }
}
#endif