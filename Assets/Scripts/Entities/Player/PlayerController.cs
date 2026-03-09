using FpsTemplate.Services.Input;
using VContainer.Unity;

namespace FpsTemplate.Entities.Player
{
    public class PlayerController: ITickable
    {
        private IInputService _inputService;
        private readonly Character _character;

        public PlayerController(IInputService inputService, Character character)
        {
            _inputService = inputService;
            _character = character;
        }


        public void Tick()
        {
            _character.UpdateBehaviour(_inputService.CharacterActions);
        }
    }
}