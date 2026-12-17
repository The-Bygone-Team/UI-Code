using UnityEngine;

namespace UIStuff.LongLegs
{
    sealed class BabyLongLegsAI : ArtificialIntelligence, IUseARelationshipTracker
    {
        private int newIdlePosCounter;

        public BabyLongLegs babyLongLegs => creature.realizedCreature as BabyLongLegs;

        public BabyLongLegsAI(AbstractCreature creature, World world) : base(creature, world)
        {
            babyLongLegs.AI = this;
            AddModule(new StandardPather(this, world, creature));
            AddModule(new Tracker(this, 10, 10, 250, 0.25f, 50, 1, 1));
            AddModule(new RainTracker(this));
            AddModule(new DenFinder(this, creature));
            AddModule(new ThreatTracker(this, 3));
            AddModule(new PreyTracker(this, 5, 1.1f, 60f, 800f, 0.75f));
            AddModule(new RelationshipTracker(this, tracker));
            AddModule(new UtilityComparer(this));
            utilityComparer.AddComparedModule(threatTracker, null, 1f, 1.1f);
            utilityComparer.AddComparedModule(preyTracker, null, 1f, 1f);
            utilityComparer.AddComparedModule(rainTracker, null, 1f, 1f);
        }

        public override void Update()
        {
            AIModule module = utilityComparer.HighestUtility() > 0.01f ? utilityComparer.HighestUtilityModule() : null;

            if (module is ThreatTracker)
            {
                creature.abstractAI.SetDestination(threatTracker.FleeTo(creature.pos, 1, 30, true));
            }
            else if (module is PreyTracker && preyTracker.MostAttractivePrey != null)
            {
                creature.abstractAI.SetDestination(preyTracker.MostAttractivePrey.BestGuessForPosition());
            }
            else if (module is RainTracker && denFinder.GetDenPosition().HasValue)
            {
                creature.abstractAI.SetDestination(denFinder.GetDenPosition().Value);
            }
            else if (module == null)
            {
                newIdlePosCounter--;
                if (newIdlePosCounter < 1 || !pathFinder.CoordinateReachableAndGetbackable(pathFinder.GetDestination))
                {
                    var pos = new WorldCoordinate(creature.pos.room, Random.Range(0, babyLongLegs.room.TileWidth), Random.Range(0, babyLongLegs.room.TileHeight), -1);
                    if (pathFinder.CoordinateReachableAndGetbackable(pos))
                    {
                        creature.abstractAI.SetDestination(pos);
                        newIdlePosCounter = Random.Range(300, 2000);
                    }
                }
            }

            base.Update();
        }

        public override Tracker.CreatureRepresentation CreateTrackerRepresentationForCreature(AbstractCreature otherCreature)
        {
            if (otherCreature.creatureTemplate.smallCreature)
                return new Tracker.SimpleCreatureRepresentation(tracker, otherCreature, 0f, forgetWhenNotVisible: false);
            return new Tracker.ElaborateCreatureRepresentation(tracker, otherCreature, 1f, 3);
        }

        AIModule IUseARelationshipTracker.ModuleToTrackRelationship(CreatureTemplate.Relationship relationship)
            => relationship.type == CreatureTemplate.Relationship.Type.Eats ? preyTracker
             : relationship.type == CreatureTemplate.Relationship.Type.Afraid ? threatTracker
             : null;

        RelationshipTracker.TrackedCreatureState IUseARelationshipTracker.CreateTrackedCreatureState(RelationshipTracker.DynamicRelationship rel) => null;

        CreatureTemplate.Relationship IUseARelationshipTracker.UpdateDynamicRelationship(RelationshipTracker.DynamicRelationship dRelation)
            => StaticRelationship(dRelation.trackerRep.representedCreature);

        public override bool WantToStayInDenUntilEndOfCycle()
            => utilityComparer.HighestUtilityModule() is RainTracker || creature.world.rainCycle.TimeUntilRain < 40;
    }
}
