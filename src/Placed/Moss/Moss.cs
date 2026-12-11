using System;
using UnityEngine;

namespace UIStuff.Placed
{
    sealed class MossDef : PlacedDecorationDef
    {
        public override string Name => "Moss";
        protected override Type ObjectType => typeof(Moss);
    }

    sealed class Moss : PlacedDecoration
    {
        private static readonly Color Green = new(0.3f, 1f, 0.1f);

        private readonly Vector2[] Positions;
        private readonly float[] Sizes;

        public Moss(Room room, PlacedObject pObj) : base(room, pObj)
        {
            var spread = new SlimeMold.CosmeticSlimeMold(room, pObj.pos, Radius, false);
            Positions = spread.positions;
            Sizes = spread.rads;
        }

        public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
        {
            sLeaser.sprites = new FSprite[Positions.Length];
            for (int i = 0; i < Positions.Length; i++)
                sLeaser.sprites[i] = new FSprite("BroccoliMoss_World"); // TEMP: Broccoli sprite
            AddToContainer(sLeaser, rCam, null);
        }

        public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
        {
            for (int i = 0; i < Positions.Length; i++)
                sLeaser.sprites[i].SetPosition(Positions[i] - camPos);
            base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        }

        public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
        {
            // foreach (FSprite sprite in sLeaser.sprites) sprite.color = Green;
        }
    }
}
