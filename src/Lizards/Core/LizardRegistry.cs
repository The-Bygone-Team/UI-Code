using Fisobs.Core;

namespace UIStuff.Lizards
{
    /// <summary>
    /// To add a lizard: write its  <see cref="LizardCritob"/>, then add one line to <see cref="All"/>.
    /// </summary>
    internal static class LizardRegistry
    {
        public static readonly LizardCritob[] All =
        {
            new MarshmallowCritob(),
            new SeafoamCritob(),
        };

        public static void RegisterAll()
        {
            Content.Register(All);
            LizardTraits.Install();
        }
    }
}
