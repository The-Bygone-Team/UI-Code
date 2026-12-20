using Fisobs.Core;
using Fisobs.Creatures;
using Fisobs.Sandbox;
using UnityEngine;
using CreatureType = CreatureTemplate.Type;

namespace UIStuff.Creatures
{
    /// <summary>
    /// Base Fisobs critob for custom creatures or variant cores/bases.
    /// </summary>
    abstract class CreatureCritob : Critob
    {
        public readonly Color IconColor;

        // Unique creatures should register here otherwise the base should be called and handle registering its variants itself.
        public static void Register()
        {
            Lizards.LizardCritob.Register();
            LongLegs.BabyLongLegsCritob.Register();
            LanternMice.FurLanternMouseCritob.Register();
        }

        protected CreatureCritob(CreatureType type, string creatureName, Color iconColor, int killScore)
            : base(type)
        {
            IconColor = iconColor;
            CreatureName = creatureName;
            ShelterDanger = ShelterDanger.Hostile;

            RegisterUnlock(KillScore.Configurable(killScore),
                           new MultiplayerUnlocks.SandboxUnlockID(type.value, true),
                           parent: MultiplayerUnlocks.SandboxUnlockID.Slugcat);
        }

        protected virtual string IconSprite => Ext.IconAtlasName(Type.value);

        protected static string VanillaIcon(CreatureType type) => CreatureSymbol.SpriteNameOfCreature(
            new IconSymbol.IconSymbolData(type, AbstractPhysicalObject.AbstractObjectType.Creature, 0));

        protected static void ShareBasePathing(CreatureTemplate t, CreatureTemplate baseTemplate)
        {
            t.doPreBakedPathing = false;
            t.preBakedPathingAncestor = baseTemplate.doPreBakedPathing ? baseTemplate : baseTemplate.preBakedPathingAncestor;
        }

        protected void CopyRelationshipsFrom(CreatureType source)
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

        public override void LoadResources(RainWorld rainWorld) => Icon = new SimpleIcon(IconSprite, IconColor);
    }
}
