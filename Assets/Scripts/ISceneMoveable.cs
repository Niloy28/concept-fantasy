using UnityEngine.SceneManagement;

namespace RPG2D
{
    public interface ISceneMoveable
    {
        void MoveToScene(Scene scene);

        void ExecuteAfterSceneChange();
    }
}