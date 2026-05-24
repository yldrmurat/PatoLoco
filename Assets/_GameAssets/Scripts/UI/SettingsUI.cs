using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{

[Header("References")]
[SerializeField] private GameObject _settingsPopupObject;
[SerializeField] private GameObject _blackgroundObject;

[Header("Buttons")]
[SerializeField] private Button _settingsButton;
[SerializeField] private Button _musicButton;
[SerializeField] private Button _soundButton;
[SerializeField] private Button _resumeButton;
[SerializeField] private Button _mainMenuButton;

[Header("Settings")]

[SerializeField] private float _animationDuration;
private Image _blackgroundImage;

private void Awake()
{
    _blackgroundImage = _blackgroundObject.GetComponent<Image>();
    _settingsPopupObject.transform.localScale = Vector3.zero;

    _settingsButton.onClick.AddListener(OnSettingsButtonClicked);
    _resumeButton.onClick.AddListener(OnResumeButtonClicked);

}


private void OnSettingsButtonClicked()
{
    GameManager.Instance.ChaneGameState(GameState.Pause);

    _blackgroundObject.SetActive(true);
    _settingsPopupObject.SetActive(true);

    _blackgroundImage.DOFade(0.8f, _animationDuration).SetEase(Ease.Linear);
    _settingsPopupObject.transform.DOScale(1.5f, _animationDuration).SetEase(Ease.OutBack);
}
private void OnResumeButtonClicked()
{
    GameManager.Instance.ChaneGameState(GameState.Resume);

    _blackgroundImage.DOFade(0f, _animationDuration).SetEase(Ease.Linear);
    _settingsPopupObject.transform.DOScale(0f, _animationDuration).SetEase(Ease.OutExpo).OnComplete(() =>
    {
       GameManager.Instance.ChaneGameState(GameState.Resume);
         _blackgroundObject.SetActive(false);
         _settingsPopupObject.SetActive(false);
    });
    
}

}
