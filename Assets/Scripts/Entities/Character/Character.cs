using UnityEngine;
using VContainer.Unity;

namespace FpsTemplate.Entities
{
    public class Character: MonoBehaviour, IInitializable
    {
        [SerializeField] private MovementComponent movementComponent;
        
        public void Initialize()
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        
        public void UpdateBehaviour(ProjectInputActions.CharacterActions actions)
        {
            movementComponent.UpdateBehaviour(actions);
        }
    }
}