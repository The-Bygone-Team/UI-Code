using Fisobs.Creatures;
using UIStuff.Creatures;
using UnityEngine;
using CreatureType = CreatureTemplate.Type;

namespace UIStuff.Lizards
{
    /// <summary>
    /// Base critob for every custom lizard.
    /// </summary>
    abstract class LizardCritob : CreatureCritob
    {
        public static readonly LizardCritob[] LizardList =
        {
            new MarshmallowCritob(),
        };

        public static new void Register()
        {
            Fisobs.Core.Content.Register(LizardList);
            LizardTraits.Install();
        }

        /// <summary>lizard to use as a base.</summary>
        public abstract CreatureType BaseBreed { get; }

        protected LizardCritob(CreatureType type, string creatureName, Color iconColor,
                               int killScore = 6)
            : base(type, creatureName, iconColor, killScore) { }

        protected abstract void ConfigureBreed(LizardBreedParams p);

        public virtual LizardTrait Traits => LizardTrait.None;

        protected virtual void ConfigureTemplate(CreatureTemplate t) { }

        protected virtual void ConfigureRelationships(Relationships r) { }

        public abstract override Creature CreateRealizedCreature(AbstractCreature acrit);

        public override CreatureTemplate CreateTemplate()
        {
            CreatureTemplate baseTemplate = StaticWorld.GetCreatureTemplate(BaseBreed);

            CreatureTemplate t = LizardBreeds.BreedTemplate(
                BaseBreed,
                StaticWorld.GetCreatureTemplate(CreatureType.LizardTemplate),
                StaticWorld.GetCreatureTemplate(CreatureType.PinkLizard),
                StaticWorld.GetCreatureTemplate(CreatureType.BlueLizard),
                StaticWorld.GetCreatureTemplate(CreatureType.GreenLizard));

            t.type = Type;
            t.name = Type.value;

            t.doPreBakedPathing = false;
            t.preBakedPathingAncestor = baseTemplate.doPreBakedPathing ? baseTemplate : baseTemplate.preBakedPathingAncestor;

            var p = (LizardBreedParams)t.breedParameters;
            p.template = Type;
            ConfigureBreed(p);

            ConfigureTemplate(t);
            return t;
        }

        public override void EstablishRelationships()
        {
            CopyRelationshipsFrom(BaseBreed);
            ConfigureRelationships(new Relationships(Type));
        }

        public override CreatureState CreateState(AbstractCreature acrit) => new LizardState(acrit);

        public override ArtificialIntelligence CreateRealizedAI(AbstractCreature acrit) => new LizardAI(acrit, acrit.world);

        public override CreatureType ArenaFallback() => BaseBreed;

        protected override string IconSprite => CreatureSymbol.SpriteNameOfCreature(
            new IconSymbol.IconSymbolData(BaseBreed, AbstractPhysicalObject.AbstractObjectType.Creature, 0));
    }
}
