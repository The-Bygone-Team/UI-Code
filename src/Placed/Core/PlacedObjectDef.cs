using System;

namespace UIStuff.Placed
{
    abstract class PlacedObjectDef
    {
        public abstract string Name { get; }

        protected abstract Pom.Pom.ManagedField[] Fields { get; }

        protected abstract Type ObjectType { get; }

        public virtual string AtlasPath => null;

        public virtual void Register() => Pom.Pom.RegisterFullyManagedObjectType(Fields, ObjectType, Name, "UIStuff");
    }
}
