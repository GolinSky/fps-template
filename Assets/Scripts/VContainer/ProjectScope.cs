using FpsTemplate.Services.Input;
using VContainer;
using VContainer.Unity;

namespace FpsTemplate
{
    public class ProjectScope: LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<InputService>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
        }
    }
}