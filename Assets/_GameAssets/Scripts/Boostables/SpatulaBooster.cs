using System;
using UnityEngine;

public class SpatulaBooster : MonoBehaviour, IBoostables
{
 [Header("References")]
    [SerializeField] private Animator spatulaAnimator;
[Header("Settings")]
    [SerializeField] private float jumpForce;

    private bool _isActivated;



    public void Boost(PlayerController playerController)
    {

        if (_isActivated)
            return;
        playboosterAnimation();
        Rigidbody playerRigidbody = playerController.GetPlayerRigidbody();

        playerRigidbody.linearVelocity = new Vector3(playerRigidbody.linearVelocity.x, 0f, playerRigidbody.linearVelocity.z);
        playerRigidbody.AddForce(transform.forward * jumpForce, ForceMode.Impulse);
        _isActivated = true;
        Invoke(nameof(ResetActivation), 0.2f);
    }

    private void playboosterAnimation()
    {
        spatulaAnimator.SetTrigger(Consts.OtherAnimations.IS_Spatula_Jumping);
   }

   private void ResetActivation()
    {
        _isActivated = false;

}
}