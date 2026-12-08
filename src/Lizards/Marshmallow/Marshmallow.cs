namespace MotherMod.Lizards
{
    //WIP proof of concept for lizard core
    sealed class Marshmallow : CustomLizard
    {
        public Marshmallow(AbstractCreature abstractCreature, World world) : base(abstractCreature, world) { }

        public override void InitiateGraphicsModule() => graphicsModule ??= new MarshmallowGraphics(this);
    }

    sealed class MarshmallowGraphics : CustomLizardGraphics
    {
        public MarshmallowGraphics(PhysicalObject ow) : base(ow) { }

        protected override int? AddCosmetics(int num) => num;
    }
}
