using System;
using System.Linq;
using RWCustom;
using UnityEngine;

namespace UIStuff.Placed
{
    sealed class MossDef : PlacedDecorationDef
    {
        public override string Name => "Moss";
        public override string AtlasPath => "atlases/pillow_moss";
        protected override Type ObjectType => typeof(Moss);
    }

    sealed class Moss : PlacedDecoration
    {
        private readonly Vector2[] Positions;
        private readonly float[] Sizes;
        private readonly float[] Rotations;

        public Moss(Room room, PlacedObject pObj) : base(room, pObj)
        {
            var spread = new SlimeMold.CosmeticSlimeMold(room, pObj.pos, Radius, false);
            Positions = spread.positions;
            Sizes = spread.rads;
            Rotations = new float[Positions.Length];
            for (int i = 0; i < Positions.Length; i++)
            {
                Vector2 away = AwayFromWall(Positions[i]);
                Vector2 tile = room.MiddleOfTile(Positions[i] + away);
                Room.SlopeDirection slope = room.IdentifySlope(tile);
                if (slope != Room.SlopeDirection.Broken)
                {
                    bool right = slope == Room.SlopeDirection.UpRight || slope == Room.SlopeDirection.DownRight;
                    bool up = slope == Room.SlopeDirection.UpRight || slope == Room.SlopeDirection.UpLeft;
                    away = new Vector2(right ? 1f : -1f, up ? 1f : -1f).normalized;
                    Positions[i] -= away * Vector2.Dot(Positions[i] - tile, away);
                }
                Rotations[i] = Custom.VecToDeg(away);
            }
        }

        public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
        {
            sLeaser.sprites = new FSprite[Positions.Length];
            for (int i = 0; i < Positions.Length; i++)
            {
                int piece = (int)Custom.LerpMap(Sizes[i], 0.75f, 4.5f, 1f, 6.99f);
                sLeaser.sprites[i] = new FSprite("PillowMoss_" + piece) { anchorY = 0f, rotation = Rotations[i] };
            }
            AddToContainer(sLeaser, rCam, null);
        }

        public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
        {
            for (int i = 0; i < Positions.Length; i++)
                sLeaser.sprites[i].SetPosition(Positions[i] - camPos);
            base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        }

        private Vector2 AwayFromWall(Vector2 pos) => Custom.fourDirections.Select(d => d.ToVector2())
            .FirstOrDefault(d => room.GetTile(pos - d).Solid && !room.GetTile(pos + d).Solid);
    }
}
