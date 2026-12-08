using Fisobs.Core;

namespace MotherMod.Lizards
{
    /// <summary>
    /// To add a lizard: write its  <see cref="LizardCritob"/>, then add one line to <see cref="All"/>.
    /// </summary>
    internal static class LizardRegistry
    {
        public static readonly LizardCritob[] All =
        {
            new MarshmallowCritob(),
        };

        public static void RegisterAll()
        {
            Content.Register(All);
            LizardTraits.Install();
        }
    }
}
