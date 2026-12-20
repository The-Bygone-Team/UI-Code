using UnityEngine;

namespace UIStuff.LanternMice
{
    sealed class FurLanternMouse : LanternMouse
    {
        private const int DarkAfterHit = 120;
        private int hitTimer;

        public FurLanternMouse(AbstractCreature abstractCreature, World world) : base(abstractCreature, world) { }

        public bool Threatened => AI.behavior == MouseAI.Behavior.Flee || hitTimer > 0;

        public override void InitiateGraphicsModule() => graphicsModule ??= new FurLanternMouseGraphics(this);

        public override void Update(bool eu)
        {
            base.Update(eu);
            if (hitTimer > 0) hitTimer--;
        }

        public override void Violence(BodyChunk source, Vector2? directionAndMomentum, BodyChunk hitChunk, PhysicalObject.Appendage.Pos hitAppendage, DamageType type, float damage, float stunBonus)
        {
            base.Violence(source, directionAndMomentum, hitChunk, hitAppendage, type, damage, stunBonus);
            hitTimer = DarkAfterHit;
        }
    }
}
