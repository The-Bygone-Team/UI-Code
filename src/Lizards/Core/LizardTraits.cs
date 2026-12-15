using System;
using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using CreatureType = CreatureTemplate.Type;

namespace UIStuff.Lizards
{
    [Flags]
    enum LizardTrait
    {
        None = 0,
        WhiteCamo = 1 << 0,
        WhiteLurkAI = 1 << 1,
        ZoopTongue = 1 << 2,
        Swimmer = 1 << 3,
        SwimmerLurkAI = 1 << 4,
        Red = 1 << 5,
    }

    // Please add to this when implementing an existing lizards ability, makes it easier to make new ones.
    internal static class LizardTraits
    {
        public static void Install()
        {
            // White camo
            new ILHook(typeof(Lizard).GetProperty("VisibilityBonus").GetGetMethod(), il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo));
            new ILHook(typeof(LizardGraphics).GetProperty("HeadColor1", BindingFlags.Instance | BindingFlags.NonPublic).GetGetMethod(true), il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo));
            new ILHook(typeof(LizardGraphics).GetProperty("HeadColor2", BindingFlags.Instance | BindingFlags.NonPublic).GetGetMethod(true), il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo));
            IL.LizardGraphics.Update           += il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo);
            IL.LizardGraphics.DrawSprites      += il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo);
            IL.LizardGraphics.ApplyPalette     += il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo);
            IL.LizardGraphics.BodyColor        += il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo);
            IL.LizardGraphics.DynamicBodyColor += il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo);
            IL.LizardCosmetics.LongBodyScales.DrawSprites  += il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo);
            IL.LizardCosmetics.LongBodyScales.ApplyPalette += il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo);
            IL.LizardCosmetics.BumpHawk.DrawSprites        += il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo);
            IL.LizardCosmetics.LongHeadScales.ctor         += il => Patch(il, "WhiteLizard", LizardTrait.WhiteCamo);

            // White lurk AI
            IL.LizardAI.ctor += il => Patch(il, "WhiteLizard", LizardTrait.WhiteLurkAI);

            // Zoop tongue (lizard also needs p.tongue = true in ConfigureBreed)
            IL.LizardTongue.ctor    += il => Patch(il, "ZoopLizard", LizardTrait.ZoopTongue);
            IL.Lizard.GrabInanimate += il => Patch(il, "ZoopLizard", LizardTrait.ZoopTongue);
            // Swimmers
            new ILHook(typeof(Lizard).GetMethod("get_Swimmer"), il => Patch(il, "Salamander", LizardTrait.Swimmer));
            IL.LizardAI.ctor += il => Patch(il, "Salamander", LizardTrait.SwimmerLurkAI); 
            IL.LizardAI.DetermineBehavior += il => Patch(il, "RedLizard", LizardTrait.Red);
        }

        private static void Patch(ILContext il, string typeField, LizardTrait trait)
        {
            var c = new ILCursor(il);
            while (c.TryGotoNext(MoveType.After, i => i.MatchLdsfld(out var f) && f.Name == typeField))
            {
                if (c.Next.MatchCall(out var call) && (call.Name == "op_Equality" || call.Name == "op_Inequality"))
                {
                    c.Emit(OpCodes.Ldc_I4, (int)trait);
                    c.Next.Operand = il.Import(typeof(LizardTraits).GetMethod(call.Name == "op_Equality" ? nameof(Is) : nameof(IsNot)));
                }
            }
        }

        public static bool Is(CreatureType actual, CreatureType wanted, int trait)
        {
            if (actual == wanted) return true;
            foreach (LizardCritob c in LizardRegistry.All)
                if (c.Type == actual) return (c.Traits & (LizardTrait)trait) != 0;
            return false;
        }

        public static bool IsNot(CreatureType actual, CreatureType wanted, int trait) => !Is(actual, wanted, trait);
    }
}
