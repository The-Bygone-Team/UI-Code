using UIStuff.Creatures;
using UnityEngine;

namespace UIStuff.Lizards
{
    sealed class PinkFur : CustomLizard
    {
        public const float BodySize = 1.1f;
        public const float LegLength = 0.75f;
        public const float Stockiness = 1.3f;
        public const int HeadGraphic = 100;
        public static readonly Color Mauve = new Color(110f / 255f, 74f / 255f, 98f / 255f);

        public static readonly FurSettings Fur = new FurSettings
        {
            Element = "atlases/lizardfur_pink",
            Count = 200, Start = 0.02f, End = 1f, BellyDensity = 0.75f,
            Lie = 0.45f, LieVariation = 0.35f, Stiffness = 0.5f,
        };

        public PinkFur(AbstractCreature abstractCreature, World world) : base(abstractCreature, world) { }

        public override void InitiateGraphicsModule() => graphicsModule ??= new PinkFurGraphics(this);
    }

    sealed class PinkFurGraphics : CustomLizardGraphics
    {
        public PinkFurGraphics(PhysicalObject ow) : base(ow)
        {
            iVars.fatness *= PinkFur.Stockiness;
            foreach (LizardLimb limb in limbs)
                limb.jointDist *= PinkFur.LegLength;
            Futile.atlasManager.LoadAtlas("atlases/lizard_pink");
            overrideHeadGraphic = -1;
        }

        protected override int? AddCosmetics(int num) => AddCosmetic(num, new LizardFur(this, num, PinkFur.Fur));
    }
}
