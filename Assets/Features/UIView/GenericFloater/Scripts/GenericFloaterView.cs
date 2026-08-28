using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;

namespace UI
{


    public class GenericFloaterView : MonoBehaviour
    {
        [SerializeField] private Image FloaterBg;
        [SerializeField] private TextMeshProUGUI FloaterText;
        [SerializeField] private RectTransform ContainerPanel;
        
        #region Private Variables

        private static GenericFloaterView _loadedPrefab;
        private Vector2 _initialPosition;
        private int _moveDirection = 1;
        private string _textToDisplay;
        private float _spawnPositionY = 0f;
        private Sequence _floaterMoveSequence;
        private Sequence _floaterHideSequence;
        private bool _isVisible;

        private static List<GenericFloaterView> _pool;
        private static int _listIndex = 0;

        #endregion

        #region Public Methods

        public static void Create(string textToDisplay)
        {
            if (_loadedPrefab == null)
            {
                _loadedPrefab = Resources.Load<GenericFloaterView>("GenericFloaterView");
            }

            if (_pool == null)
            {
                _pool = new List<GenericFloaterView>();
            }

            if (_pool.Count > 0 && _pool[0] == null)
            {
                _pool.Clear();
            }

            if (_pool.Count < 5)
            {
                var genericFloaterView = Instantiate(_loadedPrefab);
                _pool.Add(genericFloaterView);
            }

            if (_listIndex >= _pool.Count)
                _listIndex = 0;

            if (!_pool[_listIndex].IsVisible)
            {
                _pool[_listIndex].gameObject.SetActive(true);
                _pool[_listIndex].Init(textToDisplay);

                _listIndex++;
            }
        }

        public bool IsVisible => _isVisible;

        #endregion

        #region Private Methods

        private void Init(string textToDisplay)
        {
            _moveDirection = 1;
            _textToDisplay = textToDisplay;
            _initialPosition = new Vector2(0, _spawnPositionY);
            StartDisplaySequence();

        }

        private void StartDisplaySequence()
        {
            _floaterMoveSequence?.Kill();
            _floaterMoveSequence = DOTween.Sequence();

            FloaterText.text = _textToDisplay;


            ContainerPanel.gameObject.SetActive(true);
            _isVisible = true;
            ContainerPanel.anchoredPosition = _initialPosition;

            _floaterMoveSequence
                .Append(ContainerPanel.DOAnchorPosY(_initialPosition.y + (_moveDirection * 120f), 1f)
                    .SetEase(Ease.OutSine)
                    .OnKill(Hide))
                .Join(FloaterBg.DOFade(1, 0))
                .Join(FloaterText.DOFade(1, 0));
            _floaterMoveSequence.Play();
        }

        private void Hide()
        {
            _floaterHideSequence?.Kill();
            _floaterHideSequence = DOTween.Sequence();
            _floaterHideSequence.Append(FloaterBg.DOFade(0, .5f))
                .Join(FloaterText.DOFade(0, .5f).OnKill
                (() =>
                    {
                        _isVisible = false;
                        ContainerPanel.gameObject.SetActive(false);
                        Destroy(gameObject);
                    }
                ));
            _floaterHideSequence.Play();
        }



        #endregion
    }
}
