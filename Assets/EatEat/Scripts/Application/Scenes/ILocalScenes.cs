using System.Threading.Tasks;

namespace EatEat.Application.Scenes
{
    public interface ILocalScenes
    {
        Task<bool> SetLoadedAsync(string buildPath, bool loaded);
    }
}
