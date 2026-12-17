namespace UIStuff.LongLegs
{
    internal static class BabyLongLegsHooks
    {
        public static void Install()
        {
            On.Spider.SpiderMass.Merge += (orig, self, other) =>
            {
                if (self.spiders.Exists(s => s is BabyLongLegs) || other.spiders.Exists(s => s is BabyLongLegs)) return;
                orig(self, other);
            };

            On.Spider.Crawl += (orig, self) =>
            {
                if (self is BabyLongLegs babyLongLegs) babyLongLegs.FollowAI();
                else orig(self);
            };

            On.Player.Grabability += (orig, self, obj) =>
                obj is BabyLongLegs ? Player.ObjectGrabability.OneHand : orig(self, obj);

            On.SlugcatStats.NourishmentOfObjectEaten += (orig, slugcat, eaten) =>
            {
                int food = orig(slugcat, eaten);
                return eaten is BabyLongLegs && food != -1 ? BabyLongLegs.QuarterPips : food;
            };
        }
    }
}
