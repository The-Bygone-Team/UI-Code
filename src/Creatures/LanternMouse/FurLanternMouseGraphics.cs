using System;
using UIStuff.Creatures;
using UnityEngine;

namespace UIStuff.LanternMice
{
    sealed class FurLanternMouseGraphics : MouseGraphics, IFurBody
    {
        public static readonly Color LitBody = new Color(204f / 255f, 245f / 255f, 1f);
        private static readonly Color DarkBody = new Color(15f / 255f, 30f / 255f, 37f / 255f);
        private static readonly Color DarkFurTint = new Color(DarkBody.r / LitBody.r, DarkBody.g / LitBody.g, DarkBody.b / LitBody.b);
        private static readonly Color DarkEyeRing = new Color(0f, 215f / 255f, 1f);
        private const float LightsOutSpeed = 0.1f;
        private const float BodyShare = 0.43f;
        private const float TailRad = 1.5f;

        private static readonly FurSettings Fur = new FurSettings
        {
            Element = "atlases/mousefur",
            Count = 110, Start = 0f, End = 1f, BellyDensity = 0.2f,
            Lie = 0.9f, LieVariation = 0.3f, Stiffness = 0.35f,
        };

        private readonly CreatureFur fur;
        private float lightsOut, lastLightsOut;

        public FurLanternMouseGraphics(PhysicalObject ow) : base(ow)
        {
            fur = new CreatureFur(Fur, mouse.abstractCreature.ID.RandomSeed);
            fur.Reset(this);
        }

        private FurLanternMouse FurMouse => (FurLanternMouse)mouse;

        public void FurAnchor(float along, float around, float timeStacker, out Vector2 root, out Vector2 outward, out Vector2 back)
        {
            bool onBody = along < BodyShare;
            Vector2 rear = ChunkPos(1, timeStacker);
            Vector2 a = onBody ? ChunkPos(0, timeStacker) : rear;
            Vector2 b = onBody ? rear : Vector2.Lerp(tail.lastPos, tail.pos, timeStacker);
            float t = onBody ? along / BodyShare : (along - BodyShare) / (1f - BodyShare);
            float rad = onBody ? Mathf.Lerp(mouse.bodyChunks[0].rad, mouse.bodyChunks[1].rad, t) : Mathf.Lerp(mouse.bodyChunks[1].rad, TailRad, t);
            back = (b - a).normalized;
            float facing = -Mathf.Lerp(lastProfileFac, profileFac, timeStacker);
            CreatureFur.WrapAround(Vector2.Lerp(a, b, t), rad, back, around, facing, out root, out outward);
        }

        private Vector2 ChunkPos(int chunk, float timeStacker) => Vector2.Lerp(mouse.bodyChunks[chunk].lastPos, mouse.bodyChunks[chunk].pos, timeStacker);

        public override void Update()
        {
            base.Update();
            lastLightsOut = lightsOut;
            lightsOut = Mathf.MoveTowards(lightsOut, FurMouse.Threatened ? 1f : 0f, LightsOutSpeed);
            if (lightSource != null) lightSource.setAlpha *= 1f - lightsOut;
            fur.Update(this);
        }

        public override void Reset()
        {
            base.Reset();
            fur?.Reset(this);
        }

        public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
        {
            base.InitiateSprites(sLeaser, rCam);
            Array.Resize(ref sLeaser.sprites, TotalSprites + fur.SpriteCount);
            fur.InitiateSprites(sLeaser.sprites, TotalSprites);
            AddToContainer(sLeaser, rCam, null);
        }

        public override void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
        {
            base.AddToContainer(sLeaser, rCam, newContatiner);
            newContatiner ??= rCam.ReturnFContainer("Midground");
            for (int i = TotalSprites; i < sLeaser.sprites.Length; i++)
                newContatiner.AddChild(sLeaser.sprites[i]);
            for (int i = EyeASprite(0); i < TotalSprites; i++)
                sLeaser.sprites[i].MoveToFront();
        }

        public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
        {
            base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
            float dark = Mathf.Max(Mathf.Lerp(lastLightsOut, lightsOut, timeStacker), 1f - Battery);
            Recolour(sLeaser.sprites, dark);
            fur.DrawSprites(sLeaser.sprites, TotalSprites, this, timeStacker, camPos, Color.Lerp(Color.white, DarkFurTint, dark));
        }

        private void Recolour(FSprite[] sprites, float dark)
        {
            Color body = Color.Lerp(LitBody, DarkBody, dark);
            sprites[HeadSprite].color = body;
            for (int i = 0; i < 2; i++)
            {
                sprites[BodySprite(i)].color = body;
                sprites[EyeASprite(i)].color = Color.Lerp(sprites[EyeASprite(i)].color, DarkEyeRing, dark);
                sprites[EyeBSprite(i)].color = Color.Lerp(sprites[EyeBSprite(i)].color, Color.white, dark);
                for (int j = 0; j < 2; j++)
                {
                    sprites[LimbSprite(i, j)].color = body;
                    sprites[BackSpotSprite(i, j)].color = body;
                }
            }
        }
    }
}
