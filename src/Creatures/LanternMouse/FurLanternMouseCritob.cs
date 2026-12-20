using Fisobs.Core;
using UIStuff.Creatures;
using UnityEngine;
using CreatureType = CreatureTemplate.Type;

namespace UIStuff.LanternMice
{
    // Placeholder name might change.
    sealed class FurLanternMouseCritob : CreatureCritob
    {
        public static readonly CreatureType FurLanternMouseType = new CreatureType("FurLanternMouse", true);

        public FurLanternMouseCritob() : base(FurLanternMouseType, "Fur Lantern Mouse", FurLanternMouseGraphics.LitBody, killScore: 2)
        {
            ShelterDanger = Fisobs.Creatures.ShelterDanger.Safe;
        }

        public static new void Register() => Content.Register(new FurLanternMouseCritob());

        public override CreatureTemplate CreateTemplate()
        {
            CreatureTemplate baseTemplate = StaticWorld.GetCreatureTemplate(CreatureType.LanternMouse);
            var t = new CreatureTemplate(baseTemplate) { type = Type, name = Type.value };
            ShareBasePathing(t, baseTemplate);
            return t;
        }

        public override void EstablishRelationships() => CopyRelationshipsFrom(CreatureType.LanternMouse);

        public override CreatureState CreateState(AbstractCreature acrit) => new MouseState(acrit);

        public override ArtificialIntelligence CreateRealizedAI(AbstractCreature acrit) => new MouseAI(acrit, acrit.world);

        public override Creature CreateRealizedCreature(AbstractCreature acrit) => new FurLanternMouse(acrit, acrit.world);

        public override CreatureType ArenaFallback() => CreatureType.LanternMouse;

        protected override string IconSprite => VanillaIcon(CreatureType.LanternMouse);
    }
}
