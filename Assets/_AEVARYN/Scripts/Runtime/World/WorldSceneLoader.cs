using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AEVARYN.World
{
    public sealed class WorldSceneLoader : MonoBehaviour
    {
        public bool IsLoading { get; private set; }
        public event Action<float> ProgressChanged;
        public event Action<string> SceneLoaded;
        public event Action<string> LoadFailed;

        public void LoadScenario(string sceneName, bool unloadCurrent = true)
        {
            if (!isActiveAndEnabled || IsLoading || string.IsNullOrWhiteSpace(sceneName))
                return;
            StartCoroutine(LoadRoutine(sceneName, unloadCurrent));
        }

        private IEnumerator LoadRoutine(string sceneName, bool unloadCurrent)
        {
            IsLoading = true;
            Scene previous = SceneManager.GetActiveScene();
            AsyncOperation load = null;

            try
            {
                load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            }
            catch (Exception)
            {
                IsLoading = false;
                LoadFailed?.Invoke(sceneName);
                yield break;
            }

            if (load == null)
            {
                IsLoading = false;
                LoadFailed?.Invoke(sceneName);
                yield break;
            }

            while (!load.isDone)
            {
                ProgressChanged?.Invoke(Mathf.Clamp01(load.progress / 0.9f));
                yield return null;
            }

            Scene next = SceneManager.GetSceneByName(sceneName);
            if (next.IsValid() && next.isLoaded)
            {
                SceneManager.SetActiveScene(next);
                if (unloadCurrent && previous.IsValid() && previous.isLoaded && previous != next)
                {
                    AsyncOperation unload = SceneManager.UnloadSceneAsync(previous);
                    if (unload != null) while (!unload.isDone) yield return null;
                }
                SceneLoaded?.Invoke(sceneName);
            }
            else LoadFailed?.Invoke(sceneName);

            ProgressChanged?.Invoke(1f);
            IsLoading = false;
        }
    }
}
