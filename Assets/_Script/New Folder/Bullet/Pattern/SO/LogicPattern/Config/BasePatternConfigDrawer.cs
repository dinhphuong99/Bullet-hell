// Assets/Editor/BasePatternConfigDrawer.cs
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(BasePatternConfig), true)]
public class BasePatternConfigDrawer : PropertyDrawer
{
    private static Type[] _types;

    private static Type[] GetTypes()
    {
        if (_types != null) return _types;

        _types = TypeCache.GetTypesDerivedFrom<BasePatternConfig>()
            .Where(t => !t.IsAbstract && !t.IsGenericType && !t.IsInterface)
            .OrderBy(t => t.Name)
            .ToArray();

        return _types;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var line = EditorGUIUtility.singleLineHeight;
        var spacing = EditorGUIUtility.standardVerticalSpacing;

        // Header
        var headerRect = new Rect(position.x, position.y, position.width, line);

        if (property.managedReferenceValue == null)
        {
            EditorGUI.LabelField(headerRect, label.text, "(null)");

            var popupRect = new Rect(position.x, position.y + line + spacing, position.width, line);
            var names = GetTypes().Select(t => t.Name).Prepend("Select Type...").ToArray();

            int selected = EditorGUI.Popup(popupRect, 0, names);
            if (selected > 0)
            {
                var type = GetTypes()[selected - 1];
                property.managedReferenceValue = Activator.CreateInstance(type);
                property.serializedObject.ApplyModifiedProperties();
            }

            EditorGUI.EndProperty();
            return;
        }

        EditorGUI.LabelField(headerRect, label.text, property.managedReferenceValue.GetType().Name);

        var typeRect = new Rect(position.x, position.y + line + spacing, position.width, line);
        var currentType = property.managedReferenceValue.GetType();

        var types = GetTypes();
        int index = Array.IndexOf(types, currentType);
        string[] typeNames = types.Select(t => t.Name).ToArray();

        int newIndex = EditorGUI.Popup(typeRect, "Type", index, typeNames);
        if (newIndex != index && newIndex >= 0)
        {
            var newType = types[newIndex];
            property.managedReferenceValue = Activator.CreateInstance(newType);
            property.serializedObject.ApplyModifiedProperties();
            EditorGUI.EndProperty();
            return;
        }

        float y = position.y + (line + spacing) * 2;

        var iterator = property.Copy();
        var end = iterator.GetEndProperty();

        bool enterChildren = true;
        while (iterator.NextVisible(enterChildren) && !SerializedProperty.EqualContents(iterator, end))
        {
            float h = EditorGUI.GetPropertyHeight(iterator, true);
            var r = new Rect(position.x, y, position.width, h);
            EditorGUI.PropertyField(r, iterator, true);
            y += h + spacing;
            enterChildren = false;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float line = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;

        if (property.managedReferenceValue == null)
            return line * 2 + spacing;

        float total = line * 2 + spacing * 2;

        var iterator = property.Copy();
        var end = iterator.GetEndProperty();
        bool enterChildren = true;

        while (iterator.NextVisible(enterChildren) && !SerializedProperty.EqualContents(iterator, end))
        {
            total += EditorGUI.GetPropertyHeight(iterator, true) + spacing;
            enterChildren = false;
        }

        return total;
    }
}