using System.Collections.Generic;
using FpsTemplate.EditorSerialization.Dictionary;
using UnityEngine;

namespace FpsTemplate.Services.Scenes.Data
{
    [CreateAssetMenu(fileName = "SceneData", menuName = "Data/SceneData")]
    public class SceneData : FpsTemplate.Data
    {
        [SerializeField] private SerializedDictionary<SceneType, SceneReference> scenes;

        public Dictionary<SceneType, SceneReference> Scenes => scenes.Dictionary;
    }
}