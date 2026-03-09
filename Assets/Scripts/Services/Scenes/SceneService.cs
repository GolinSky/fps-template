using System;
using Cysharp.Threading.Tasks;
using FpsTemplate.Services.Scenes.Data;
using UnityEngine.SceneManagement;

namespace FpsTemplate.Services.Scenes
{
    public class SceneService : Service, ISceneService 
    {
        public event Action<float> OnProgressUpdated;// temp solution
        
        private readonly SceneModel _sceneModel;
        public SceneType TargetScene { get; private set; }
        public SceneType CurrentScene => _sceneModel.GetSceneById(SceneManager.GetActiveScene());

        public SceneService(SceneModel sceneModel)
        {
            _sceneModel = sceneModel;
        }

        public async UniTask LoadScene(SceneType sceneType)
        {
            await LoadSceneAsync(sceneType);
        }

        private async UniTask LoadSceneAsync(SceneType sceneType)
        {
            string loadingSceneName = _sceneModel.GetScene(SceneType.Loading).SceneName;
            await SceneManager.LoadSceneAsync(loadingSceneName, LoadSceneMode.Single).ToUniTask();
            
            TargetScene = sceneType;
            string sceneName = _sceneModel.GetScene(sceneType).SceneName;
            var asyncOp = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

            asyncOp.allowSceneActivation = false;

            // Scene loading progress (0 → 0.9)
            while (asyncOp.progress < 0.9f)
            {
                OnProgressUpdated?.Invoke(asyncOp.progress);
                await UniTask.Yield();
            }

            // Fully loaded (0.9 → 1)
            OnProgressUpdated?.Invoke(1f);

            await UniTask.Delay(300); // small smooth delay

            asyncOp.allowSceneActivation = true;
        }
    }
}