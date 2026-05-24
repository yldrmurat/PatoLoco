using System;
using System.Collections;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStateUI : MonoBehaviour
{
      [Header("References")]
         [SerializeField] private PlayerController _playerController;
      [SerializeField] private RectTransform _PlayerWalkingTransform;
      [SerializeField] private RectTransform _PlayerSlidingTransform; 
      [SerializeField] private RectTransform _boosterSpeedTransform;
      [SerializeField] private RectTransform _boosterJumpTransform;
      [SerializeField] private RectTransform _boosterSlowTransform;

      [Header("Images")]
      [SerializeField] private Image _goldBoosterWheatImage;
      [SerializeField] private Image _holyBoosterWheatImage;
      [SerializeField] private Image _rottenBoosterWheatImage;

        

      [Header("Sprites")]
      [SerializeField] private Sprite _PlayerWalkingActiveSprite;
      [SerializeField] private Sprite _PlayerWalkingPassiveSprite;
      [SerializeField] private Sprite _PlayerSlidingActiveSprite;
     [SerializeField] private Sprite _PlayerSlidingPassiveSprite;

     [Header("Settings")]
     [SerializeField] private float _moveDuration;
     [SerializeField] private Ease _moveEase;


     public RectTransform GetBoosterSpeedTransform => _boosterSpeedTransform;
     public RectTransform GetBoosterJumpTransform => _boosterJumpTransform;
     public RectTransform GetBoosterSlowTransform => _boosterSlowTransform;
     public Image GetGoldBoosterWheatImage => _goldBoosterWheatImage;
      public Image GetHolyBoosterWheatImage => _holyBoosterWheatImage;
       public Image GetRottenBoosterWheatImage => _rottenBoosterWheatImage;

     private Image _PlayerWalkingImage;
     private Image _PlayerSlidingImage;

    private void Awake()
    {
         _PlayerWalkingImage = _PlayerWalkingTransform.GetComponent<Image>();
        _PlayerSlidingImage = _PlayerSlidingTransform.GetComponent<Image>();
    }

    private void Start()
    {
        _playerController.OnPlayerStateChanged += PlayerController__OnPlayerStateChanged;

  SetStateUserInterfaces(_PlayerWalkingActiveSprite, _PlayerSlidingPassiveSprite, _PlayerWalkingTransform, _PlayerSlidingTransform); 
    }

    private void PlayerController__OnPlayerStateChanged(PlayerState PlayerState)
    {
      switch (PlayerState)
        {
            case PlayerState.Idle:
            case PlayerState.Move:
              SetStateUserInterfaces(_PlayerWalkingActiveSprite, _PlayerSlidingPassiveSprite, _PlayerWalkingTransform, _PlayerSlidingTransform); 
               break;

               
               case PlayerState.SlideIdle:
               case PlayerState.Slide:
                 SetStateUserInterfaces(_PlayerWalkingPassiveSprite, _PlayerSlidingActiveSprite, _PlayerSlidingTransform, _PlayerWalkingTransform);
               break;
               
        } 
    }

private void SetStateUserInterfaces(Sprite playerWalkinkSprite, Sprite playerSlidingSprite, 
    RectTransform activeTransform, RectTransform passiveTransform)
{
    _PlayerWalkingImage.sprite = playerWalkinkSprite;
    _PlayerSlidingImage.sprite = playerSlidingSprite;

    // --- HATAYI ÇÖZEN SATIR ---
    // Aktif olan objeyi hiyerarşide en alta iter, böylece en öne çıkar.
    activeTransform.SetAsLastSibling(); 

    activeTransform.DOAnchorPosX(-25f, _moveDuration).SetEase(_moveEase);
    passiveTransform.DOAnchorPosX(-90f, _moveDuration).SetEase(_moveEase);
}
    private IEnumerator SetBoosterUserInterfaces(RectTransform activeTransform, Image boosterImage,
    Image WheatImage, Sprite activeSprite, Sprite passiveSprite,Sprite ActiveWheatSprite, Sprite PassiveWheatSprite, float duration)
    {
        boosterImage.sprite= activeSprite;
        WheatImage.sprite = ActiveWheatSprite;
      activeTransform.DOAnchorPosX(25f, _moveDuration).SetEase(_moveEase);

        yield return new WaitForSeconds(duration);

        boosterImage.sprite= passiveSprite;
        WheatImage.sprite = PassiveWheatSprite;
        activeTransform.DOAnchorPosX(90f, _moveDuration).SetEase(_moveEase);
}

public void SetBoosterSpeedUI(float duration)
    {
        StartCoroutine(SetBoosterUserInterfaces(_boosterSpeedTransform, _goldBoosterWheatImage, _goldBoosterWheatImage,
        _PlayerWalkingActiveSprite, _PlayerWalkingPassiveSprite, _goldBoosterWheatImage.sprite, _goldBoosterWheatImage.sprite, duration));
    }

    public void SetBoosterJumpUI(float duration)
    {
        StartCoroutine(SetBoosterUserInterfaces(_boosterJumpTransform, _holyBoosterWheatImage, _holyBoosterWheatImage,
        _PlayerWalkingActiveSprite, _PlayerWalkingPassiveSprite, _holyBoosterWheatImage.sprite, _holyBoosterWheatImage.sprite, duration));
    }

    public void PlayBoosterUIAnimation(RectTransform activeTransform, Image boosterImage,
    Image WheatImage, Sprite activeSprite, Sprite passiveSprite,Sprite ActiveWheatSprite, Sprite PassiveWheatSprite, float duration)
    {
         StartCoroutine(SetBoosterUserInterfaces(activeTransform, boosterImage, WheatImage, activeSprite, passiveSprite, ActiveWheatSprite, PassiveWheatSprite, duration));
    }

    internal void PlayBoosterUIAnimations(object playerBoosterTransform, Image playerBoosterImage)
    {
        throw new NotImplementedException();
    }

   internal void PlayBoosterUIAnimations(RectTransform playerBoosterTransform, Image playerBoosterImage, Image getGoldBoosterWheatImage, Sprite activeSprite, Sprite passiveSprite, Sprite activeWheatSprite, Sprite passiveWheatSprite, float duration)
{
    PlayBoosterUIAnimation(playerBoosterTransform, playerBoosterImage, getGoldBoosterWheatImage, activeSprite, passiveSprite, activeWheatSprite, passiveWheatSprite, duration);
}
}