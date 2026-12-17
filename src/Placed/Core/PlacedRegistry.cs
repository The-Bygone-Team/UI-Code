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

        public static void LoadAtlases()
        {
            foreach (PlacedObjectDef def in All)
                if (def.AtlasPath != null) Futile.atlasManager.LoadAtlas(def.AtlasPath);
        }
    }
}
