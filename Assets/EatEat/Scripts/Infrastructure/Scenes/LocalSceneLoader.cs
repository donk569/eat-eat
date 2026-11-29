using System;
using System.Threading.Tasks;
using EatEat.Application.Scenes;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EatEat.Infrastructure.Scenes
{
    public sealed class LocalSceneLoader : ILocalScenes
    {
        private bool transitionInProgress;

        public async Task<bool> SetLoadedAsync(string buildPath, bool loaded)
        {
            if (transitionInProgress)
                throw new InvalidOperationException("A local scene transition is already running.");

            if (string.IsNullOrWhiteSpace(buildPath) || SceneUtility.GetBuildIndexByScenePath(buildPath) < 0)
                throw new ArgumentException("The local scene must be enabled in Build Settings.", nameof(buildPath));

            var scene = SceneManager.GetSceneByPath(buildPath);
            if (scene.IsValid() && scene.isLoaded == loaded)
                return loaded;

            if (!scene.IsValid() && !loaded)
                return false;

            if (!loaded && scene == SceneManager.GetActiveScene())
                throw new InvalidOperationException("Cannot unload the active scene through the local scene loader.");

            transitionInProgress = true;
            try
            {
                var operation = loaded
                    ? SceneManager.LoadSceneAsync(buildPath, LoadSceneMode.Additive)
                    : SceneManager.UnloadSceneAsync(scene);

                if (operation == null)
                    throw new InvalidOperationException("Unity did not start the scene operation.");

                await AwaitCompletion(operation);
                var result = SceneManager.GetSceneByPath(buildPath);
                return result.IsValid() && result.isLoaded;
            }
            finally
            {
                transitionInProgress = false;
            }
        }

        private static Task AwaitCompletion(AsyncOperation operation)
        {
            if (operation.isDone)
                return Task.CompletedTask;

            var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            operation.completed += _ => completion.TrySetResult(true);
            return completion.Task;
        }
    }
}
