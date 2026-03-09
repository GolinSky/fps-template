using System;
using Cysharp.Threading.Tasks;
using FpsTemplate.Services.Scenes.Data;

namespace FpsTemplate.Services.Scenes
{
    public interface ISceneService : IService
    {
        event Action<float> OnProgressUpdated;
        UniTask LoadScene(SceneType sceneType);
        SceneType CurrentScene { get; }
    }
}