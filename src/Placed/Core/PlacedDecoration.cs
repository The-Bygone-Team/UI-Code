using UnityEngine;
using ManagedData = Pom.Pom.ManagedData;

namespace UIStuff.Placed
{
    abstract class PlacedDecorationDef : PlacedObjectDef
    {
        protected override Pom.Pom.ManagedField[] Fields => new Pom.Pom.ManagedField[]
        {
            new Pom.Pom.Vector2Field("radius", new Vector2(60f, 0f), Pom.Pom.Vector2Field.VectorReprType.circle),
        };
    }

    abstract class PlacedDecoration : UpdatableAndDeletable, IDrawable
    {
        public readonly PlacedObject PObj;

        public float Radius => ((ManagedData)PObj.data).GetValue<Vector2>("radius").magnitude;

        protected PlacedDecoration(Room room, PlacedObject pObj)
        {
            this.room = room;
            PObj = pObj;
        }

        public abstract void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam);

        public virtual void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
        {
            if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
        }

        public virtual void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette) { }

        public virtual void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContainer)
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
