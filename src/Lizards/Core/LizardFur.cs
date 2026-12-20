using LizardCosmetics;
using RWCustom;
using UIStuff.Creatures;
using UnityEngine;

namespace UIStuff.Lizards
{
    sealed class LizardFur : Template, IFurBody
    {
        private const float NeckLength = 0.2f;

        private readonly CreatureFur fur;

        public LizardFur(LizardGraphics lGraphics, int startSprite, FurSettings set) : base(lGraphics, startSprite)
        {
            fur = new CreatureFur(set, lGraphics.lizard.abstractCreature.ID.RandomSeed);
            numberOfSprites = fur.SpriteCount;
            spritesOverlap = SpritesOverlap.BodySurface;
        }

        public void FurAnchor(float along, float around, float timeStacker, out Vector2 root, out Vector2 outward, out Vector2 back)
        {
            LizardGraphics.LizardSpineData spine = lGraphics.SpinePosition(along, timeStacker);
            back = spine.dir;
            CreatureFur.WrapAround(spine.pos, spine.rad, back, around, spine.depthRotation, out root, out outward);
            if (along < NeckLength)
                outward -= Custom.DegToVec(lGraphics.HeadRotation(timeStacker)) * (2f * Mathf.Pow(1f - along / NeckLength, 2f));
        }

        public override void Update() => fur.Update(this, lGraphics.showDominance);

        public override void Reset() => fur.Reset(this);

        public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam) => fur.InitiateSprites(sLeaser.sprites, startSprite);

        public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos) =>
            fur.DrawSprites(sLeaser.sprites, startSprite, this, timeStacker, camPos, Color.white);
    }
}
