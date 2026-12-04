namespace UIStuff.Fox
{
    internal static class FoxFault
    {
        internal static void Warn(string msg)
        {
            Plugin.LogSource?.LogWarning("[Fox] " + msg);
        }
    }
}
