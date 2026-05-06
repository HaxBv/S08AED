using Sirenix.OdinInspector;
using System;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
[CreateAssetMenu(fileName = "BaseEntityData", menuName = "Scriptable Objects/BaseEntity")]
[InlineEditor]
public class BaseEntityData : ScriptableObject
{
    [FoldoutGroup("Settings")]
    public int ID;

    [FoldoutGroup("Settings")]
    public string EntityName;

 
    [FoldoutGroup("Settings/References"),PreviewField(150)]
    public Sprite Icon;

    [FoldoutGroup("Settings"),TextArea(1,10)]
    public string Description;


    //[TextArea(1, 10)]
    //public string Description;
  
}
