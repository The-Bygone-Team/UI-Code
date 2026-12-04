using System;

namespace UIStuff.Fox
{
    internal static class FoxStash
    {
        public static void Register()
        {
            On.AbstractCreature.IsEnteringDen += AbstractCreature_IsEnteringDen;
        }

        private static void AbstractCreature_IsEnteringDen(On.AbstractCreature.orig_IsEnteringDen orig,
                                                           AbstractCreature self, WorldCoordinate den)
        {
            if (!FoxCritob.IsFoxType(self.creatureTemplate.type))
            {
                orig(self, den);
                return;
            }

            AbstractCreature carried = null;
            try
            {
                for (int i = 0; i < self.stuckObjects.Count; i++)
                {
                    if (self.stuckObjects[i] is AbstractPhysicalObject.CreatureGripStick stick && stick.A == self && stick.B is AbstractCreature prey)
                    {
                        carried = prey;
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                FoxFault.Warn($"stash_scan_failed id={self.ID} err={e.GetType().Name} msg=\"{e.Message}\"");
            }

            orig(self, den);

            if (carried == null) return;

            try
            {
                NoteStash(self, den, carried);
            }
            catch (Exception e)
            {
                FoxFault.Warn($"stash_credit_failed id={self.ID} err={e.GetType().Name} " +
                            $"msg=\"{e.Message}\" action=stash_not_noted");
            }
        }

        private static void NoteStash(AbstractCreature self, WorldCoordinate den, AbstractCreature carried)
        {
            FoxCritob.VariantIdFor(self.creatureTemplate.type);
        }
    }
}
