using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class ClientBehaviour : MonoBehaviour
{
    private const string ANIMATION_TRANSFER_DONE_NAME = "TransferDone";
    private const string ANIMATION_GAME_OVER_NAME = "GameOver";
    private const string ANIMATION_TRANSFER_COP_NAME = "TransferCop";
    private const string ANIMATION_OUT_OF_PATIENCE = "OutPatience";

    private const string ANIMATION_WRONG_GAME = "TransferBadGame";
    private const string ANIMATION_GOOD_CATEGORY = "TransferCategory";
    private const string ANIMATION_FAVORITE_GAME = "TransferDone";

    [Header("References")]
    [SerializeField] private Animator _animator;
    [SerializeField] private GameObject _canvasObject;

    [Header("UI")]
    [SerializeField] private GameObject _hintImagePrefab;
    [SerializeField] private RectTransform _hintImageParent;
    [SerializeField] private Image _sliderImage;
    [SerializeField] private Gradient _sliderGradient;
    [SerializeField] private RevealType _hintRevealType;
    [SerializeField] private RevealType _gameHintRevealType;

    [Header("Timer slider")]
    [SerializeField] private RectTransform _timerRectTransform;
    [SerializeField] private float _timerAnimMaxSpeed;
    [SerializeField] private AnimationCurve _timerAnimCurve;

    [Header("Patience")]
    [ReadOnly] public float currentPatientPatience;
    [SerializeField, Range(0,1)] private float _secondHintPatienceRatio = .5f;

    private bool _newClient = false;
    private Coroutine _newClientCoroutine;

    private void OnEnable()
    {
        LevelManager.Instance.OnFailedByCop += LaunchCopAnim;
        LevelManager.Instance.OnGameOver += LaunchGameOverAnim;
        LevelManager.Instance.OutOfPatience += LaunchOutOfPatience;
        LevelManager.Instance.OnSpottedByCop += DisableClient;

        LevelManager.Instance.OnGameReturned += LaunchGiveCardAnim;

        //A changer avec l'accélération du rythme
        currentPatientPatience = Mathf.Max(RythmManager.Instance.ClientPatience, .1f);
        _newClientCoroutine = StartCoroutine(StartTimerAsync());
    }

    private void OnDisable()
    {
        LevelManager.Instance.OnFailedByCop -= LaunchCopAnim;
        LevelManager.Instance.OnGameOver -= LaunchGameOverAnim;
        LevelManager.Instance.OutOfPatience -= LaunchOutOfPatience;
        LevelManager.Instance.OnSpottedByCop -= DisableClient;

        LevelManager.Instance.OnGameReturned -= LaunchGiveCardAnim;

        if (_newClientCoroutine != null)
        {
            StopCoroutine(_newClientCoroutine);
            _newClientCoroutine = null;
        }
    }

    public void SetupClient(List<Sprite> hintImages)
    {
        //bool isFirstLaunched = false;
        GameObject hint = Instantiate(_hintImagePrefab, _hintImageParent);
        hint.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 6, 20);
        SlowRevealImage slowReveal = hint.GetComponent<SlowRevealImage>();
        slowReveal.Setup(hintImages[0], hintImages[1]);
        slowReveal.CallForReveal?.Invoke(currentPatientPatience, RevealType.Fade);

        //SlowRevealImage slowRevealImage = hint.GetComponent<SlowRevealImage>();
        ////Quick fix pour que le second reveal soit lancé differament
        //if (isFirstLaunched)
        //{
        //    slowRevealImage.CallForReveal?.Invoke(currentPatientPatience, _gameHintRevealType);
        //}
        //else
        //{
        //    isFirstLaunched = true;
        //    slowRevealImage.CallForReveal?.Invoke(currentPatientPatience, _hintRevealType);
        //}
    }

    /*private async void waitforSecondImage(SlowRevealImage slowRevealImage, int patientPatience)
    {
        int secondsToWait = Mathf.RoundToInt(patientPatience * _secondHintPatienceRatio);
        await Task.Delay(secondsToWait * 1000);
        slowRevealImage.CallForReveal?.Invoke(patientPatience * (1 - _secondHintPatienceRatio), _hintRevealType);
    }*/

    private void LaunchGiveCardAnim(LevelManager.GameReturnedType type)
    {
        switch (type)
        {
            case LevelManager.GameReturnedType.Wrong:
                _animator.SetTrigger(ANIMATION_WRONG_GAME);
                return;

            case LevelManager.GameReturnedType.Good:
                _animator.SetTrigger(ANIMATION_GOOD_CATEGORY);
                return;

            case LevelManager.GameReturnedType.Favorite:
                _animator.SetTrigger(ANIMATION_FAVORITE_GAME);
                return;
        }
    }
    private void LaunchCopAnim() => _animator.SetTrigger(ANIMATION_TRANSFER_COP_NAME);
    private void LaunchGameOverAnim() => _animator.SetTrigger(ANIMATION_GAME_OVER_NAME);
    private void LaunchTransferDoneAnim() => _animator.SetTrigger(ANIMATION_TRANSFER_DONE_NAME);
    private void LaunchOutOfPatience() => _animator.SetTrigger(ANIMATION_OUT_OF_PATIENCE);
    private void DisableClient() => gameObject.SetActive(false);

    private IEnumerator StartTimerAsync()
    {
        float timeLeft = currentPatientPatience;
        _sliderImage.fillAmount = timeLeft;

        Vector3 baseScale = _timerRectTransform.localScale;
        _timerRectTransform.gameObject.SetActive(true);
        while (timeLeft > 0f && !_newClient)
        {
            yield return null;

            timeLeft -= Time.deltaTime;

            float normalizedTime = 1 - (timeLeft / currentPatientPatience); // 0 - 1
            float currentSpeed = _timerAnimCurve.Evaluate(normalizedTime) * _timerAnimMaxSpeed;
            float scaleFactor = 1f + Mathf.Sin(Time.time * currentSpeed * Mathf.PI) * 0.1f;

            _timerRectTransform.localScale = baseScale * scaleFactor;
            _sliderImage.color = _sliderGradient.Evaluate(normalizedTime);
            _sliderImage.fillAmount = 1 - normalizedTime;
        }
        _timerRectTransform.localScale = baseScale;
        _timerRectTransform.gameObject.SetActive(false);

        _sliderImage.fillAmount = 0f;
        LevelManager.Instance.StartClientNoMorePatience();
    }

    #region Animation methods
    public void LaunchGameOver() => LevelManager.Instance.LaunchGameOver();
    public void DestroyObject() => Destroy(gameObject);
    #endregion
}
