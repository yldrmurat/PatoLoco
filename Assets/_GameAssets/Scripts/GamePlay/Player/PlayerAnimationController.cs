using System;
using UnityEngine;
[RequireComponent(typeof(PlayerController))]

[RequireComponent(typeof(StateController))]
public class PlayerAnimationController : MonoBehaviour
{
  [SerializeField] private Animator _PlayerAnimator;

 private PlayerController _playerController;
  private StateController _stateController;
    private readonly PlayerState currentState;

    private void Awake()
  {
   _playerController = GetComponent<PlayerController>(); 
    _stateController = GetComponent<StateController>();
  }

    private void Start()
    {
        _playerController.OnPlayerJumped += PlayerController_OnPlayerJumped;
    }

    private void Update()
    {

         if (GameManager.Instance.GetCurrentGameState() != GameState.play
        && GameManager.Instance.GetCurrentGameState() != GameState.Resume)
        {
            return;
        }
        
        SetPlayerAnimations();
    }

    private void PlayerController_OnPlayerJumped()
        {
            _PlayerAnimator.SetBool(Consts.PlayerAnimations.IS_JUMPING, true);
            Invoke(nameof(ResetJumping), 0.5f);
        }

private void ResetJumping()
    {
         _PlayerAnimator.SetBool(Consts.PlayerAnimations.IS_JUMPING, false);
    }
    private void SetPlayerAnimations()
    {
        switch (currentState)
        {
            case PlayerState.Idle:
                _PlayerAnimator.SetBool(Consts.PlayerAnimations.IS_SLIDING, false);
                _PlayerAnimator.SetBool(Consts.PlayerAnimations.IS_MOVING, false);
                break;

            case PlayerState.Move:
                _PlayerAnimator.SetBool(Consts.PlayerAnimations.IS_SLIDING, false);
                _PlayerAnimator.SetBool(Consts.PlayerAnimations.IS_MOVING, true);
                break;

            case PlayerState.SlideIdle:
                _PlayerAnimator.SetBool(Consts.PlayerAnimations.IS_SLIDING, true);
                _PlayerAnimator.SetBool(Consts.PlayerAnimations.IS_SLIDING_ACTIVE, false);
                break;

            case PlayerState.Slide:
                _PlayerAnimator.SetBool(Consts.PlayerAnimations.IS_SLIDING, true);
                _PlayerAnimator.SetBool(Consts.PlayerAnimations.IS_SLIDING_ACTIVE, true);
                break;
        }
    }
  
}
