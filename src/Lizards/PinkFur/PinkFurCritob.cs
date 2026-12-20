using System.Linq;
using CreatureType = CreatureTemplate.Type;

namespace UIStuff.Lizards
{
    sealed class PinkFurCritob : LizardCritob
    {
        public static readonly CreatureType PinkFurLizard = new CreatureType("PinkFurLizard", true);

        public PinkFurCritob() : base(PinkFurLizard, "Pink Fur Lizard", iconColor: PinkFur.Mauve) { }

        public override CreatureType BaseBreed => CreatureType.PinkLizard;

        protected override void ConfigureBreed(LizardBreedParams p)
        {
            p.bodySizeFac *= PinkFur.BodySize;
            p.limbSize = PinkFur.LegLength;
            p.limbThickness = PinkFur.Stockiness;
            p.standardColor = PinkFur.Mauve;
            p.headGraphics = Enumerable.Repeat(PinkFur.HeadGraphic, 5).ToArray();
        }

        public override Creature CreateRealizedCreature(AbstractCreature acrit) => new PinkFur(acrit, acrit.world);
    }
}
