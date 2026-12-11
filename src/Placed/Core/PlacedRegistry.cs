namespace UIStuff.Placed
{
    internal static class PlacedRegistry
    {
        public static readonly PlacedObjectDef[] All =
        {
            new BroccoliDef(),
            new MossDef(),
        };

        public static void RegisterAll()
        {
            foreach (PlacedObjectDef def in All) def.Register();
        }
    }
}
