using Unity.Cinemachine;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("References")]
   [SerializeField] private Transform _playertransform;
    [SerializeField] private Transform _oriatationtransform;
    [SerializeField] private Transform _playervisualtransform;

     [Header("Settings")]
    [SerializeField] private float  _rotationSpeed;

    private void Update()
    {
        Vector3 viewDirection
         = _playervisualtransform.position - new Vector3 (transform.position.x, _playertransform.position.y, transform.position.z);

         _oriatationtransform.forward = viewDirection.normalized;

         float horizontalinput = Input.GetAxis("Horizontal");
         float verticalinput = Input.GetAxis("Vertical");

         Vector3 inputDirection
         = _oriatationtransform.forward * verticalinput + _oriatationtransform.right * horizontalinput;

       if(inputDirection != Vector3.zero)
        {
            _playervisualtransform.forward 
            = Vector3.Slerp (_playervisualtransform.forward, inputDirection.normalized, Time.deltaTime * _rotationSpeed);
        }
        
    } 

}
