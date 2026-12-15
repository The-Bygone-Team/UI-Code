using BepInEx;
using Fisobs.Core;
using UIStuff.Fox;
using UnityEngine;

namespace UIStuff
{
    [BepInPlugin(MOD_ID, "UI", "0.2.0")]
    [BepInDependency("slime-cubed.slugbase")]
    [BepInDependency("io.github.dual.fisobs")]
    [BepInDependency("rwmodding.coreorg.pom")]
    class Plugin : BaseUnityPlugin
    {
        private const string MOD_ID = "styxnstonez.ui";

        internal static BepInEx.Logging.ManualLogSource LogSource;

        public void OnEnable()
        {
            LogSource = base.Logger;

            On.RainWorld.OnModsInit += Extras.WrapInit;

            Content.Register(FoxCritob.AllVariants());

            Placed.PlacedRegistry.RegisterAll();
            Lizards.LizardRegistry.RegisterAll();

            On.SandboxGameSession.SpawnEntity += SandboxGameSession_SpawnEntity;

            FoxStash.Register();

            FoxPathTieBreak.Install();

            FoxPoleDestination.Install();

            FoxWallAccess.Install();

            FoxSandboxIcon.Install();

            FoxSpear.InstallHooks();
        }

        private static void SandboxGameSession_SpawnEntity(
            On.SandboxGameSession.orig_SpawnEntity orig, SandboxGameSession self,
            ArenaBehaviors.SandboxEditor.PlacedIconData p)
        {
            if (p == null || p.data.critType == null || !FoxCritob.IsFoxType(p.data.critType))
            {
                orig(self, p);
                return;
            }

            AbstractRoom room = (self != null && self.game != null && self.game.world != null)
                ? self.game.world.GetAbstractRoom(0)
                : null;
            if (room == null || room.creatures == null)
            {
                orig(self, p);
                return;
            }

            int before = room.creatures.Count;

            orig(self, p);

            WorldCoordinate placed = new WorldCoordinate(
                0, Mathf.RoundToInt(p.pos.x / 20f), Mathf.RoundToInt(p.pos.y / 20f), -1);

            for (int i = before; i < room.creatures.Count; i++)
            {
                AbstractCreature c = room.creatures[i];
                if (c == null) continue;

                c.pos = placed;
            }
        }

        internal static void LoadResources(RainWorld rainWorld)
        {
            FoxParams.Load();

            FoxAtlas.Load();

            Placed.PlacedRegistry.LoadAtlases();
        }
    }
}
