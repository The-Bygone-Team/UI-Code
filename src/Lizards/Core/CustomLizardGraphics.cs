using System.Collections.Generic;
using LizardCosmetics;
using Watcher;

namespace MotherMod.Lizards
{
    /// <summary>
    /// <see cref="AddCosmetics"/> not overridden (returns null) = vanilla's random cosmetics.
    /// Overridden = only what it adds (vanilla or custom); add nothing for no cosmetics.
    /// </summary>
    class CustomLizardGraphics : LizardGraphics
    {
        public CustomLizardGraphics(PhysicalObject ow) : base(ow)
        {
            var vanilla = new List<Template>(cosmetics);
            int vanillaSprites = extraSprites;
            cosmetics.Clear();
            extraSprites = 0;

            int? num = AddCosmetics(startOfExtraSprites);

            if (num == null)
            {
                cosmetics.AddRange(vanilla);
                extraSprites = vanillaSprites;
                return;
            }

            if (lizard.rotModule != null)
            {
                rotGraphics = new LizardRotGraphics(this, num.Value);
                AddCosmetic(num.Value, rotGraphics);
            }
        }

        protected virtual int? AddCosmetics(int num) => null;
    }
}
