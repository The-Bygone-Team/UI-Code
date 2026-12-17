using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace UIStuff.LongLegs
{
    sealed class BabyLongLegsGraphics : SpiderGraphics, DaddyGraphics.IHaveRotGraphics
    {
        private const float VisualScale = 0.45f;

        private const float LegScale = 1f;

        private const int SpiderSprites = 17;

        private readonly DaddyGraphics.Eye[] eyes;
        private readonly Vector2[] eyeOffsets;

        private BabyLongLegs babyLongLegs => owner as BabyLongLegs;

        public DaddyLongLegs.IHaveRotParts RotPartsOwner => babyLongLegs;
        public bool ApplyPaletteInDraw => false;
        public float BumpSize => Mathf.Min(1f, VisualScale);
        public float Digesting => babyLongLegs.RotDigesting ? 1f : 0f;
        public DaddyTentacle[] Tentacles => babyLongLegs.RotTentacles;
        public DaddyGraphics.Eye[] Eyes => eyes;

        public BabyLongLegsGraphics(PhysicalObject ow) : base(ow)
        {
            limbLength *= LegScale;

            float bodyRad = 9f * VisualScale;
            eyes = new DaddyGraphics.Eye[Random.Range(3, 7)];
            eyeOffsets = new Vector2[eyes.Length];
            int sprite = SpiderSprites;
            for (int i = 0; i < eyes.Length; i++)
            {
                float rad = i == 0 ? bodyRad : 2f + Random.value * bodyRad * 1.1f;
                eyeOffsets[i] = i == 0 ? Vector2.zero : Random.insideUnitCircle * bodyRad * 0.8f;
                eyes[i] = new DaddyGraphics.Eye(this, this, i, rad, HDmode: false, sprite);
                sprite += eyes[i].sprites;
            }
        }

        public override void Update()
        {
            base.Update();
            foreach (DaddyGraphics.Eye eye in eyes) eye.Update();
        }

        public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
        {
            base.InitiateSprites(sLeaser, rCam);
            sLeaser.sprites[0].isVisible = false;
            for (int i = 1; i < SpiderSprites; i++) sLeaser.sprites[i].scaleX *= LegScale;

            DaddyGraphics.Eye last = eyes[eyes.Length - 1];
            Array.Resize(ref sLeaser.sprites, last.firstSprite + last.sprites);
            foreach (DaddyGraphics.Eye eye in eyes) eye.InitiateSprites(sLeaser, rCam);
            AddToContainer(sLeaser, rCam, null);
        }

        public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
        {
            base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
            foreach (DaddyGraphics.Eye eye in eyes) eye.DrawSprite(sLeaser, rCam, timeStacker, camPos);
        }

        public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
        {
            base.ApplyPalette(sLeaser, rCam, palette);
            foreach (DaddyGraphics.Eye eye in eyes) eye.ApplyPalette(sLeaser, rCam, palette);
        }

        public Color RotBodyColor() => BabyLongLegs.RotColor;

        public Color EyeBulbColor(int index) => BabyLongLegs.RotColor;

        public Vector2 EyePosition(int index, float timeStacker)
        {
            Vector2 pos = Vector2.Lerp(babyLongLegs.mainBodyChunk.lastPos, babyLongLegs.mainBodyChunk.pos, timeStacker);
            Vector2 dir = Vector3.Slerp(lastBodyDir, bodyDir, timeStacker);
            return pos + dir * eyeOffsets[index].y + new Vector2(-dir.y, dir.x) * eyeOffsets[index].x;
        }

        public Vector2 EyePushOutFromPos(int index, float timeStacker)
            => Vector2.Lerp(babyLongLegs.mainBodyChunk.lastPos, babyLongLegs.mainBodyChunk.pos, timeStacker);

        public float TubeRadius(DaddyGraphics.DaddyTubeGraphic tube) => 0f;
        public Color TubeEffectColor(DaddyGraphics.DaddyTubeGraphic tube) => default;
        public Color TubeBumpColor(DaddyGraphics.DaddyTubeGraphic tube) => default;
        public Vector2 TubeDeadLegPushOutFromPos(DaddyGraphics.DaddyTubeGraphic tube) => default;
        public void TentOwnerFeelSomethingWithTentacle(Tracker.CreatureRepresentation creatureRep, Vector2 feelPos) { }
    }
}
