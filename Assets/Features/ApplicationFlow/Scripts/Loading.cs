using Mindstorm.SdksInitialization;
using TMPro;
using UI.Loading;
using UnityEngine;

namespace ApplicationFlow
{
    public class Loading : MonoBehaviour
    {
        public LoadingProgressBar LoadingBarImage;
        public CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI VersionText;
        [SerializeField] private GameObject LogosContainer;
        
        public delegate void LoadingComplete();
        public delegate void LoadingStart();
        public static event LoadingComplete LoadingCompleted;
        public static event LoadingStart LoadingStarted;

        public static float SceneProgress;
        public static float SdkProgress;
        public static float LoadingStartTime;

        private float _progress;
        private float _newProgress;
        private static Loading _loading;
        private bool _isFirstSceneLoaded;

        private void Awake()
        {
            LoadingBarImage.SetFillAmount(0);
            VersionText.text = Application.version;
            DontDestroyOnLoad(gameObject);
            RegisterSdkProgressCallbacks();
            _loading = this;
        }

        private void RegisterSdkProgressCallbacks()
        {
            SdksInit.OnSdkInitStarted += SdkProgressStarted;
            SdksInit.OnSdkInitCompleted += SdkProgressCompleted;
        }
        
        private void Update()
        {
            _newProgress = GetProgress();
            if (_progress < _newProgress)
            {
                _progress = Mathf.Lerp(_progress, _newProgress, .25f);
                if (_progress > 0.99f)
                {
                    _progress = 1;
                }
                LoadingBarImage.SetFillAmount(_progress);
            }

            if (_progress == 1)
            {
                Hide();
            }
        }

        private void Show()
        {
            canvasGroup.alpha = 1;
            _progress = 0;
            LoadingBarImage.SetFillAmount(0);
            gameObject.SetActive(true);
            LoadingStarted?.Invoke();
            LogosContainer.SetActive(true);
        }

        private void Hide()
        {
            _isFirstSceneLoaded = true;
            canvasGroup.alpha -= 0.15f;
            LoadingBarImage.SetFillAmount(1);
            if (canvasGroup.alpha <= 0)
            {
                LogosContainer.SetActive(false);
                gameObject.SetActive(false);
                LoadingCompleted?.Invoke();
            }
        }

        private float GetProgress()
        {
            if(!_isFirstSceneLoaded)
                return Mathf.Clamp((SceneProgress + SdkProgress) / 2.0f, 0.0f, 1.0f);
            
            return Mathf.Clamp(SceneProgress, 0.0f, 1.0f);
        }

        public static void Init()
        {
            SceneProgress = 0;
            _loading.Show();
        }
        
        public void SdkProgressStarted()
        {
            SdkProgress = 0;
        }
        
        public void SdkProgressCompleted()
        {
            SdkProgress = 1;
        }
    }
}