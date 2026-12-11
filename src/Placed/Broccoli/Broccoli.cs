using RWCustom;
using UnityEngine;

namespace UIStuff.Placed
{
    sealed class BroccoliDef : PlacedFoodDef
    {
        public static readonly AbstractPhysicalObject.AbstractObjectType Type = new("Broccoli", true);

        public override string Name => "Broccoli";
        public override AbstractPhysicalObject.AbstractObjectType ItemType => Type;
        public override int FoodPoints => 1;
        public override int Bites => 4;
        protected override int DefaultMinCycles => 3;
        protected override int DefaultMaxCycles => 6;
        public override string AtlasPath => "atlases/broccoli_moss";
        public override string IconPath => "icon/broccoli_moss_icon";

        public override PhysicalObject Realize(PlacedFoodAbstract abstr) => new Broccoli(abstr);
    }

    sealed class Broccoli : SlimeMold, IDrawable
    {
        public Broccoli(PlacedFoodAbstract abstr) : base(abstr) => bites = abstr.Def.Bites;

        public new void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
        {
            sLeaser.sprites = new[] { new FSprite("BroccoliMoss_World") { scale = 1.5f } };
            AddToContainer(sLeaser, rCam, null);
        }

        public new void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
        {
            int total = ((PlacedFoodAbstract)abstractPhysicalObject).Def.Bites;
            bool untouched = grabbedBy.Count == 0 && bites == total;
            sLeaser.sprites[0].element = Futile.atlasManager.GetElementWithName(untouched ? "BroccoliMoss_World" : "BroccoliMoss_" + Mathf.Min(total - bites + 1, total));
            sLeaser.sprites[0].SetPosition(Vector2.Lerp(firstChunk.lastPos, firstChunk.pos, timeStacker) - camPos);
            sLeaser.sprites[0].rotation = Custom.VecToDeg(Vector3.Slerp(lastRotation, rotation, timeStacker));
            if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
        }

        public new void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette) { }

        public new void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContainer)
        {
            newContainer ??= rCam.ReturnFContainer("Items");
            foreach (FSprite sprite in sLeaser.sprites)
            {
                sprite.RemoveFromContainer();
                newContainer.AddChild(sprite);
            }
        }
    }
}
