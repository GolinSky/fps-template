using FpsTemplate.Entities.Player;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace FpsTemplate.Entities
{
    public class CharacterScope: LifetimeScope
    {
        [SerializeField] private Character character;
        
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(character).AsSelf().AsImplementedInterfaces();
            builder.Register<PlayerController>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            
            

        }
    }
}