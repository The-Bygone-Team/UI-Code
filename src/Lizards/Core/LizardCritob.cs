using Fisobs.Core;
using Fisobs.Creatures;
using Fisobs.Sandbox;
using UnityEngine;
using CreatureType = CreatureTemplate.Type;

namespace MotherMod.Lizards
{
    /// <summary>
    /// Base Fisobs critob for every custom lizard.
    /// </summary>
    abstract class LizardCritob : Critob
    {
        /// <summary>lizard to use as a base.</summary>
        public abstract CreatureType BaseBreed { get; }

        public readonly Color IconColor;

        protected LizardCritob(CreatureType type, string creatureName, Color iconColor,
                               int killScore = 6)
            : base(type)
        {
            IconColor = iconColor;
            CreatureName = creatureName;
            ShelterDanger = ShelterDanger.Hostile;

            RegisterUnlock(KillScore.Configurable(killScore),
                           new MultiplayerUnlocks.SandboxUnlockID(type.value, true),
                           parent: MultiplayerUnlocks.SandboxUnlockID.Slugcat);
        }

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

        private void CopyRelationshipsFrom(CreatureType source)
        {
            CreatureTemplate self = StaticWorld.GetCreatureTemplate(Type);
            CreatureTemplate src = StaticWorld.GetCreatureTemplate(source);
            int me = Type.Index, them = source.Index;

            foreach (CreatureTemplate other in StaticWorld.creatureTemplates)
            {
                self.relationships[other.type.Index] = src.relationships[other.type.Index];
                other.relationships[me] = other.relationships[them];
            }
            self.relationships[me] = src.relationships[them];
        }

        public override CreatureState CreateState(AbstractCreature acrit) => new LizardState(acrit);

        public override ArtificialIntelligence CreateRealizedAI(AbstractCreature acrit) => new LizardAI(acrit, acrit.world);

        public override CreatureType ArenaFallback() => BaseBreed;

        /// <summary>Icon path from the mod root, no extension, e.g. "icons/marshmallow". Null = base breed's icon.</summary>
        protected virtual string IconPath => null;

        public override void LoadResources(RainWorld rainWorld)
        {
            if (IconPath != null) Futile.atlasManager.LoadImage(IconPath);
            string sprite = IconPath ?? CreatureSymbol.SpriteNameOfCreature(
                new IconSymbol.IconSymbolData(BaseBreed, AbstractPhysicalObject.AbstractObjectType.Creature, 0));
            Icon = new SimpleIcon(sprite, IconColor);
        }
    }
}
