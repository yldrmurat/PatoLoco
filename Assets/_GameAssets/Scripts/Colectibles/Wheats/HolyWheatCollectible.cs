using System;
using UnityEngine;

public class HolyWheatCollectible : MonoBehaviour, ICollectible
{ 
  [SerializeField] private WheatDESİNGSO _wheatDesignSO;
[SerializeField] private PlayerController _playerController;


  public void Collect()
    {
        _playerController.SetJumpForce (_wheatDesignSO.IncreaseDecreaseMultiplier, _wheatDesignSO.ResetBoostDuration); 
        Destroy(gameObject);
      
    }
}