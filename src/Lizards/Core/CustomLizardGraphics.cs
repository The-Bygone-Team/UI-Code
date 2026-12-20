using System.Collections.Generic;
using LizardCosmetics;
using Watcher;

namespace UIStuff.Lizards
{
    /// <summary>
    /// <see cref="AddCosmetics"/> not overridden (returns null) = vanilla's random cosmetics.
    /// Overridden = only what it adds (vanilla or custom); add nothing for no cosmetics.
    /// </summary>
    class CustomLizardGraphics : LizardGraphics
    {
        public CustomLizardGraphics(PhysicalObject ow) : base(ow)
        {
            var vanilla = cosmetics;
            int vanillaSprites = extraSprites;
            cosmetics = new List<Template>();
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

        public override void Reset()
        {
            head.Reset(owner.bodyChunks[0].pos);
            base.Reset();
        }

        protected virtual int? AddCosmetics(int num) => null;
    }
}
