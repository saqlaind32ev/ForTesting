using System.Collections;
using Gameplay;
using Monetization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using Core.Utils;

namespace Debugger
{
    public class DebuggerButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private DebuggerOptions DebuggerOptions;
        [SerializeField] private DebuggerValidUsersConfig ValidUsersConfig;
        [SerializeField] private BannerAdSysyem BannerAdSysyem;
        
        private Coroutine _coroutine;
        private bool _isValid;
        private string placement = "main_menu";

        private readonly int EDITOR_SCENE_INDEX = 3;

        private void OnEnable()
        {
            SRDebug.Instance.PanelVisibilityChanged += visible =>
            {
                var gameLoop = FindAnyObjectByType<GameLoop>();
                if (gameLoop != null)
                {
                    placement = "game_play";
                }
                if (!visible)
                {
                    if(gameLoop == null)
                        return;
                    
                    BannerAdSysyem.Show(placement);
                }
                else
                {
                    BannerAdSysyem.Hide();
                }
            };
        }
        
#if UNITY_EDITOR
        
        private void Update()
        {
            if (SceneManager.GetActiveScene().buildIndex == EDITOR_SCENE_INDEX) return;
            
            if (Input.GetKeyDown(KeyCode.D))
            {
                OpenDebugPanel();
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                DebuggerOptions.LevelRestart();
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                DebuggerOptions.LevelComplete();
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                
            }
        }
        
#endif

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_isValid)
            {
                OpenDebugPanel();
                return;
            }

            StopCounter();
            _coroutine = StartCoroutine(StartCounter());
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            StopCounter();
        }

        private void StopCounter()
        {
            if(_coroutine!=null)
                StopCoroutine(_coroutine);
            _coroutine = null;
        }

        private IEnumerator StartCounter()
        {
            yield return new WaitForSeconds(0.5f);
            _isValid = true;
            _coroutine = null;

            OpenDebugPanel();
        }

        public void OpenDebugPanel()
        {
            DebuggerOptions.Initialize();
            var canOpenDebugger = ValidUsersConfig.IsValid;
#if UNITY_EDITOR
            canOpenDebugger = true;
            SRDebug.Instance.DisableEntryCode();
#endif
            
            if (canOpenDebugger)
            {
                SRDebug.Instance.ShowDebugPanel();
            }
        }
    }
}