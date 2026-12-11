using UnityEngine;

namespace Pause
{
    public class PauseView : MonoBehaviour
    {
        public void ChangeState(bool isPaused)
        {
            gameObject.SetActive(isPaused);
        }
    }
}