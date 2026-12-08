using Fisobs.Creatures;
using UnityEngine;
using CreatureType = CreatureTemplate.Type;

namespace MotherMod.Lizards
{

    //THIS IS MOSTLY A WIP RIGHT NOW TO PROVE THAT THE CORE WORKS, it does work.
    sealed class MarshmallowCritob : LizardCritob
    {
        public static readonly CreatureType MarshmallowLizard = new CreatureType("MarshmallowLizard", true);

        public MarshmallowCritob()
            : base(MarshmallowLizard, "Marshmallow Lizard", iconColor: new Color(1f, 0.85f, 0.9f))
        {
        }

        public override CreatureType BaseBreed => DLCSharedEnums.CreatureTemplateType.ZoopLizard;

        public override LizardTrait Traits => LizardTrait.WhiteCamo | LizardTrait.ZoopTongue | LizardTrait.WhiteLurkAI;

        protected override void ConfigureBreed(LizardBreedParams p)
        {
            p.standardColor = Color.white;
            p.bodyLengthFac = 0.88F;
            p.bodySizeFac = 0.70f;
        }

        protected override void ConfigureTemplate(CreatureTemplate t)
        {
            //to-do
        }

        protected override void ConfigureRelationships(Relationships r)
        {
            //to-do
        }

        public override Creature CreateRealizedCreature(AbstractCreature acrit) => new Marshmallow(acrit, acrit.world);
    }
}
