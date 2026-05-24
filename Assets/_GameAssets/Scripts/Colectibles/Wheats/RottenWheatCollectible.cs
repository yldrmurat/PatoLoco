using UnityEngine;
using UnityEngine.UI;

public class RottenWheatCollectible : MonoBehaviour, ICollectible
{
  [SerializeField] private WheatDESİNGSO _wheatDesignSO;
[SerializeField] private PlayerController  _playerController;
[SerializeField] private PlayerStateUI _playerStateUI;

 private RectTransform _playerBoosterTransform;
  private Image _playerBoosterImage;


private void Start() 
{
    _playerBoosterTransform = _playerStateUI.GetBoosterSlowTransform;
    _playerBoosterImage = _playerBoosterTransform.GetComponent<Image>();
}

public void Collect()
{
    // Önce hızı ayarla
    _playerController.SetMovementSpeed(_wheatDesignSO.IncreaseDecreaseMultiplier, _wheatDesignSO.ResetBoostDuration);
    
    // Sonra animasyonu oynat
    _playerStateUI.PlayBoosterUIAnimations(_playerBoosterTransform, _playerBoosterImage,
        _playerStateUI.GetRottenBoosterWheatImage, _wheatDesignSO.ActiveSprite, _wheatDesignSO.PassiveSprite,
        _wheatDesignSO.ActiveWheatSprite, _wheatDesignSO.PassiveWheatSprite, _wheatDesignSO.ResetBoostDuration);

    // EN SON objeyi yok et (Destroy en altta olmalı)
    Destroy(gameObject); 
}
}