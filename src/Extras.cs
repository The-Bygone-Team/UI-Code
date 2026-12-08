using System;
using System.Security.Permissions;
using UIStuff;

#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

internal static class Extras
{
    private static bool _initialized;

    public static void WrapInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
    {
        orig(self);
        try
        {
            if (!_initialized)
            {
                _initialized = true;
                Plugin.LoadResources(self);
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }
}
