using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FpsTemplate.Services.Scenes.Data
{
    public class SceneModel: Model
    {
        private Dictionary<SceneType, SceneReference> SceneDictionary { get; }
        
        public SceneModel(SceneData sceneData)
        {
            SceneDictionary = sceneData.Scenes;
        }

        public SceneReference GetScene(SceneType sceneType)
        {
            if (SceneDictionary.TryGetValue(sceneType, out var scene))
            {
                return scene;
            }

            Debug.Log($"No scene found with type {sceneType}");
            return null;
        }

        public SceneType GetSceneById(Scene activeScene)
        {
            foreach (var keyValuePair in SceneDictionary)
            {
                if (keyValuePair.Value.BuildIndex == activeScene.buildIndex)
                {
                    return keyValuePair.Key;
                }
            }

            return SceneType.Undefined;
        }
    }
}