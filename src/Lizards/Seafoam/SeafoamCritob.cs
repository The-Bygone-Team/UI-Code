using Fisobs.Creatures;
using RWCustom;
using UnityEngine;
using CreatureType = CreatureTemplate.Type;

namespace UIStuff.Lizards
{
    sealed class SeafoamCritob : LizardCritob
    {
        public static readonly CreatureType SeafoamLizard = new CreatureType("SeafoamLizard", true);
        public SeafoamCritob()
            : base(SeafoamLizard, "Seafoam Lizard", iconColor: new Color(0.31f, 0.87f, 0.7f))

        {
            On.LizardAI.LurkTracker.LurkPosScore += OnLurkPosScore;
        }

        public override CreatureType BaseBreed => CreatureType.RedLizard;

        public override LizardTrait Traits => LizardTrait.Swimmer | LizardTrait.SwimmerLurkAI | LizardTrait.Red;
        protected override void ConfigureBreed(LizardBreedParams p)
        {
            p.bodySizeFac = 1.4f;
            p.bodyMass = 6.2f;
            p.bodyStiffnes = 0.5f;
            p.baseSpeed = 8f;
            p.smoothenLegMovement = false;
            p.terrainSpeeds[1] = new LizardBreedParams.SpeedMultiplier(1f, 1f, 0.8f, 1.7f);
            p.terrainSpeeds[3] = new LizardBreedParams.SpeedMultiplier(0.8f, 1f, 0.8f, 1.7f);
            p.terrainSpeeds[4] = new LizardBreedParams.SpeedMultiplier(0.7f, 1f, 1f, 1f);
            p.floorLeverage = 7f;
            p.neckStiffness = 0.8f;
            p.noGripSpeed = 0.05f;
            p.stepLength = 0.6f;
            p.limbSpeed = 3f;
            p.limbQuickness = 0.3f;
            p.limbGripDelay = 1;
            p.idleCounterSubtractWhenCloseToIdlePos = 100;
            p.tongue = false;

        }
        public override CreatureTemplate CreateTemplate()
        {
            CreatureTemplate baseTemplate = StaticWorld.GetCreatureTemplate(BaseBreed);

            CreatureTemplate t = LizardBreeds.BreedTemplate(
                BaseBreed,
                StaticWorld.GetCreatureTemplate(CreatureType.LizardTemplate),
                StaticWorld.GetCreatureTemplate(CreatureType.PinkLizard),
                StaticWorld.GetCreatureTemplate(CreatureType.BlueLizard),
                StaticWorld.GetCreatureTemplate(CreatureType.GreenLizard));

            t.type = Type;
            t.name = Type.value;

            t.doPreBakedPathing = false;
            t.preBakedPathingAncestor = baseTemplate.doPreBakedPathing ? baseTemplate : baseTemplate.preBakedPathingAncestor;

            t.canSwim = true;
            t.waterRelationship = CreatureTemplate.WaterRelationship.Amphibious;
            t.waterVision = 1f;
            t.throughSurfaceVision = 0.5f;

            var p = (LizardBreedParams)t.breedParameters;
            p.template = Type;

            ConfigureBreed(p);

            ConfigureTemplate(t);
            return t;
        }
        public override void EstablishRelationships()
        {
            //To do...
        }
        public override Creature CreateRealizedCreature(AbstractCreature acrit) => new Seafoam(acrit, acrit.world);

        private float OnLurkPosScore(On.LizardAI.LurkTracker.orig_LurkPosScore orig, LizardAI.LurkTracker self, WorldCoordinate testLurkPos)
        {
            if (self.lizard.Template.type == SeafoamLizard)
            {
                if (!self.lizard.room.aimap.TileAccessibleToCreature(testLurkPos.Tile, self.lizard.Template))
                {
                    return -100000f;
                }
                if (self.lizard.room.GetTile(testLurkPos).Terrain == Room.Tile.TerrainType.Slope)
                {
                    return -100000f;
                }
                if (testLurkPos.room != self.lizard.abstractCreature.pos.room)
                {
                    return -100000f;
                }
                if (!self.AI.pathFinder.CoordinateReachable(testLurkPos) || !self.AI.pathFinder.CoordinatePossibleToGetBackFrom(testLurkPos))
                {
                    return -100000f;
                }
                float num = 0f;
                //Swimmer
                if (self.lizard.room.aimap.getTerrainProximity(testLurkPos) > 2)
                {
                    return -100000f;
                }
                num = 40f / Mathf.Max(1f, (float)(Mathf.Abs(self.lizard.room.defaultWaterLevel - testLurkPos.y) - 5));
                if (testLurkPos.y < self.lizard.room.defaultWaterLevel)
                {
                    num *= 5f;
                }
                else
                {
                    num /= 5f;
                }
                if (testLurkPos.y < self.lizard.room.defaultWaterLevel - 10)
                {
                    num -= Custom.LerpMap((float)testLurkPos.y, (float)(self.lizard.room.defaultWaterLevel - 10), (float)(self.lizard.room.defaultWaterLevel - 40), 0f, 100f);
                }
                if (self.lizard.room.aimap.getAItile(testLurkPos).acc == AItile.Accessibility.Floor)
                {
                    num += 20f;
                }

                int visibility = self.lizard.room.aimap.getAItile(testLurkPos).visibility;
                num -= (float)visibility / 1000f;
                for (int i = 0; i < 8; i++)
                {
                    if (self.lizard.room.VisualContact(testLurkPos.Tile, testLurkPos.Tile + Custom.eightDirections[i] * 10))
                    {
                        num += (float)self.lizard.room.aimap.getAItile(testLurkPos.Tile + Custom.eightDirections[i] * 10).visibility / 8000f;
                    }
                }
                if (self.lizard.room.aimap.getAItile(testLurkPos).narrowSpace)
                {
                    num -= 10000f;
                }
                for (int j = 0; j < self.AI.tracker.CreaturesCount; j++)
                {
                    if (self.AI.tracker.GetRep(j).BestGuessForPosition().room == testLurkPos.room && !self.AI.tracker.GetRep(j).representedCreature.creatureTemplate.smallCreature && self.AI.tracker.GetRep(j).dynamicRelationship.currentRelationship.type != CreatureTemplate.Relationship.Type.Eats && self.AI.tracker.GetRep(j).BestGuessForPosition().Tile.FloatDist(testLurkPos.Tile) < 20f && self.AI.tracker.GetRep(j).representedCreature.creatureTemplate.bodySize >= self.lizard.Template.bodySize * 0.8f)
                    {
                        num += self.AI.tracker.GetRep(j).BestGuessForPosition().Tile.FloatDist(testLurkPos.Tile) / 10f;
                    }
                }
                return num;
            }
            return orig(self, testLurkPos);
        }
    }
}
