namespace MotherMod.Lizards
{
    abstract class CustomLizard : Lizard
    {
        protected CustomLizard(AbstractCreature abstractCreature, World world) : base(abstractCreature, world) { }

        public override void InitiateGraphicsModule() => graphicsModule ??= new CustomLizardGraphics(this);
    }
}
