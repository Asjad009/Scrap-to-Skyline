using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Games.ScrapToSkyline.Composition
{
    /// <summary>Owns the persistent application root and initial yard loading.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private string _yardSceneName = "Yard_001";
        private static GameBootstrap _activeRoot;
        private bool _loadPending;

        public bool IsYardReady { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _activeRoot = null;
        }

        private void Awake()
        {
            if (_activeRoot != null && _activeRoot != this)
            {
                _activeRoot.StartCoroutine(_activeRoot.LoadYard());
                Destroy(gameObject);
                return;
            }

            _activeRoot = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 30;
            Application.runInBackground = false;
        }

        private IEnumerator Start()
        {
            yield return LoadYard();
        }

        private IEnumerator LoadYard()
        {
            if (_loadPending)
                yield break;

            if (!Application.CanStreamedLevelBeLoaded(_yardSceneName))
            {
                Debug.LogError($"Cannot load yard '{_yardSceneName}'. Include it in the build scene list.", this);
                yield break;
            }

            _loadPending = true;
            IsYardReady = false;
            yield return SceneManager.LoadSceneAsync(_yardSceneName, LoadSceneMode.Single);
            IsYardReady = SceneManager.GetActiveScene().name == _yardSceneName;
            _loadPending = false;
            if (IsYardReady)
                Debug.Log("STS_SMOKE_YARD_READY: bootstrap loaded Yard_001.", this);
        }

        private void OnDestroy()
        {
            if (_activeRoot == this)
                _activeRoot = null;
        }
    }
}
