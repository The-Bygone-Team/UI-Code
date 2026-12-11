using System;
using System.Linq;
using Fisobs.Core;
using Fisobs.Items;
using Fisobs.Properties;
using Fisobs.Sandbox;
using UnityEngine;
using ManagedData = Pom.Pom.ManagedData;

namespace UIStuff.Placed
{
    abstract class PlacedFoodDef : PlacedObjectDef
    {
        public abstract AbstractPhysicalObject.AbstractObjectType ItemType { get; }
        public abstract int FoodPoints { get; }
        public abstract int Bites { get; }
        protected abstract int DefaultMinCycles { get; }
        protected abstract int DefaultMaxCycles { get; }

        public virtual string AtlasPath => null;

        public virtual string IconPath => null;

        public abstract PhysicalObject Realize(PlacedFoodAbstract abstr);

        protected override Pom.Pom.ManagedField[] Fields => new Pom.Pom.ManagedField[]
        {
            new Pom.Pom.IntegerField("minCycles", 0, 50, DefaultMinCycles),
            new Pom.Pom.IntegerField("maxCycles", 0, 50, DefaultMaxCycles),
        };

        protected override Type ObjectType => typeof(PlacedFoodSpawner);

        public override void Register()
        {
            base.Register();
            Content.Register(new PlacedFoodFisob(this));
        }
    }

    sealed class PlacedFoodFisob : Fisob
    {
        private readonly PlacedFoodDef def;

        public PlacedFoodFisob(PlacedFoodDef def) : base(def.ItemType) => this.def = def;

        public override void LoadResources(RainWorld rainWorld)
        {
            if (def.AtlasPath != null) Futile.atlasManager.LoadAtlas(def.AtlasPath);
            if (def.IconPath == null) return;
            Futile.atlasManager.LoadImage(def.IconPath);
            Icon = new SimpleIcon(def.IconPath, Color.white);
        }

        private static readonly PlacedFoodProperties properties = new();

        public override ItemProperties Properties(PhysicalObject forObject) => properties;

        public override AbstractPhysicalObject Parse(World world, EntitySaveData saveData, SandboxUnlock unlock)
        {
            string[] p = saveData.CustomData.Split(';');
            return new PlacedFoodAbstract(world, def, saveData.Pos, saveData.ID, int.Parse(p[0]), int.Parse(p[1])) { isConsumed = true };
        }
    }

    sealed class PlacedFoodProperties : ItemProperties
    {
        public override void Grabability(Player player, ref Player.ObjectGrabability grabability) => grabability = Player.ObjectGrabability.OneHand;
    }

    sealed class PlacedFoodAbstract : AbstractConsumable
    {
        public readonly PlacedFoodDef Def;

        public PlacedFoodAbstract(World world, PlacedFoodDef def, WorldCoordinate pos, EntityID id, int originRoom, int placedObjectIndex)
            : base(world, def.ItemType, null, pos, id, originRoom, placedObjectIndex, null) => Def = def;

        public override void Realize()
        {
            base.Realize();
            realizedObject ??= Def.Realize(this);
        }

        public override string ToString() => this.SaveToString($"{originRoom};{placedObjectIndex}");
    }

    sealed class PlacedFoodSpawner : UpdatableAndDeletable
    {
        public PlacedFoodSpawner(Room room, PlacedObject pObj)
        {
            Destroy();
            if (!room.abstractRoom.firstTimeRealized) return;

            int index = room.roomSettings.placedObjects.IndexOf(pObj);
            if (room.game.session is StoryGameSession story && story.saveState.ItemConsumed(room.world, false, room.abstractRoom.index, index)) return;

            var def = PlacedRegistry.All.OfType<PlacedFoodDef>().First(d => d.Name == pObj.type.value);
            var data = (ManagedData)pObj.data;
            var abstr = new PlacedFoodAbstract(room.world, def, room.GetWorldCoordinate(pObj.pos), room.game.GetNewID(), room.abstractRoom.index, index)
            {
                minCycles = data.GetValue<int>("minCycles"),
                maxCycles = data.GetValue<int>("maxCycles"),
                isConsumed = false,
            };
            room.abstractRoom.AddEntity(abstr);
        }
    }
}
