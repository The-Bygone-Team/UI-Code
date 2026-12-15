using RWCustom;
using Random = UnityEngine.Random;
using LizardCosmetics;

namespace UIStuff.Lizards
{
    sealed class Seafoam : CustomLizard
    {
        public Seafoam(AbstractCreature abstractCreature, World world) : base(abstractCreature, world) 
        {
            this.effectColor = Custom.HSL2RGB(Custom.WrappedRandomVariation(0.45f, 0.05f, 0.5f), 1f, Custom.ClampedRandomVariation(0.53f, 0.2f, 0.1f));
        }

        public override void InitiateGraphicsModule() => graphicsModule ??= new SeafoamGraphics(this);
    }
    sealed class SeafoamGraphics : CustomLizardGraphics
    {
        public SeafoamGraphics(PhysicalObject ow) : base(ow)
        {
            this.cosmetics.Clear();
            this.extraSprites = 0;
            int num = this.startOfExtraSprites;
            int num2 = 0;
            if (Random.value < 0.4f)
            {
                num = this.AddCosmetic(num, new ShortBodyScales(this, num));
                num2++;
            }
            else if (Random.value < 0.8f)
            {
                num = this.AddCosmetic(num, new SpineSpikes(this, num));
                num2++;
            }
            if (Random.value < 0.3f)
            {
                num = this.AddCosmetic(num, new LongHeadScales(this, num));
                num2++;
            }
            if (Random.value < 0.6f)
            {
                num = this.AddCosmetic(num, new TailFin(this, num));
                num2++;
            }
        }

        protected override int? AddCosmetics(int num) => num;
    }
}
