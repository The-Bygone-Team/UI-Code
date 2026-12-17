using Fisobs.Core;
using UIStuff.Creatures;
using UnityEngine;
using CreatureType = CreatureTemplate.Type;

namespace UIStuff.LongLegs
{
    sealed class BabyLongLegsCritob : CreatureCritob
    {
        public static readonly CreatureType BabyLongLegsType = new CreatureType("BabyLongLegs", true);

        private static readonly Color IconBrown = new Color(BabyLongLegs.MarkingColor.r * 3f, BabyLongLegs.MarkingColor.g * 3f, BabyLongLegs.MarkingColor.b * 3f);

        public BabyLongLegsCritob() : base(BabyLongLegsType, "Baby Long Legs", IconBrown, killScore: 2) { }

        public static new void Register()
        {
            Content.Register(new BabyLongLegsCritob());
            BabyLongLegsHooks.Install();
        }

        public override CreatureTemplate CreateTemplate()
        {
            return new CreatureTemplate(StaticWorld.GetCreatureTemplate(CreatureType.Spider))
            {
                type = Type,
                name = Type.value,
                AI = true,
                quantified = false,
                countsAsAKill = 1,
                daddyCorruptionImmune = true,
                baseDamageResistance = 0.01f,
                baseStunResistance = 0.1f,
            };
        }

        public override void EstablishRelationships()
        {
            CopyRelationshipsFrom(CreatureType.Fly);
            CreatureTemplate self = StaticWorld.GetCreatureTemplate(Type);
            for (int i = 0; i < self.relationships.Length; i++)
                self.relationships[i] = new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Afraid, 1f);
            self.relationships[CreatureType.Fly.Index] = new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Eats, 1f);
            self.relationships[Type.Index] = new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Ignores, 0f);
        }

        public override ArtificialIntelligence CreateRealizedAI(AbstractCreature acrit) => new BabyLongLegsAI(acrit, acrit.world);

        public override Creature CreateRealizedCreature(AbstractCreature acrit) => new BabyLongLegs(acrit, acrit.world);

        public override CreatureType ArenaFallback() => CreatureType.Spider;

        protected override string IconSprite => CreatureSymbol.SpriteNameOfCreature(
            new IconSymbol.IconSymbolData(CreatureType.DaddyLongLegs, AbstractPhysicalObject.AbstractObjectType.Creature, 0));
    }
}
