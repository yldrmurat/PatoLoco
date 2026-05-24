using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
  private PlayerController _playerController;

  private void Awake()
  {
    _playerController = GetComponent<PlayerController>();
  }
private void OnTriggerEnter(Collider other)
{
    if(other.gameObject.TryGetComponent<ICollectible>(out var collectible))
    {
        // Collider'ı hemen kapat, Destroy beklemeden
        other.enabled = false;
        collectible.Collect();
    }
}

 private void OnCollisionEnter(Collision other)
 {
    if(other.gameObject.TryGetComponent<IBoostables>(out var boostable))
    {
        boostable.Boost(_playerController);
    }
 }
}
