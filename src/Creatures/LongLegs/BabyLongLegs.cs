using System;
using System.Collections.Generic;
using RWCustom;
using UnityEngine;

namespace UIStuff.LongLegs
{
    sealed class BabyLongLegs : Spider, DaddyLongLegs.IHaveRotParts, IPlayerEdible
    {
        private sealed class EatObject
        {
            public readonly BodyChunk chunk;
            public readonly float distance;
            public float progression;

            public EatObject(BodyChunk chunk, float distance)
            {
                this.chunk = chunk;
                this.distance = distance;
            }
        }

        public static readonly Color RotColor = new Color(15f / 255f, 8f / 255f, 8f / 255f);
        public static readonly Color MarkingColor = new Color(55f / 255f, 38f / 255f, 21f / 255f);

        public const int QuarterPips = 1;

        public BabyLongLegsAI AI;
        public int eyesClosed;

        private int digestingCounter;
        private readonly List<EatObject> eatObjects = new List<EatObject>();

        public DaddyGraphics.IHaveRotGraphics RotGraphicsOwner => graphicsModule as BabyLongLegsGraphics;
        public DaddyTentacle[] RotTentacles => Array.Empty<DaddyTentacle>();
        public ArtificialIntelligence RotAI => AI;
        public Vector2 RotMoveDirection => mainBodyChunk.vel.normalized;
        public bool RotSizeClass => false;
        public Color RotEyeColor => MarkingColor;
        public int RotEyesClose => eyesClosed;
        public bool RotDigesting => eatObjects.Count > 0;
        public int RotStuckCounter => 0;

        public BabyLongLegs(AbstractCreature abstractCreature, World world)
            : base(abstractCreature, world)
        {
            iVars.size = 1f;
            bodyChunks[0].rad = 5f;
            bodyChunks[0].mass = 0.05f;
        }

        private int bites = 2;
        public int BitesLeft => bites;
        public int FoodPoints => 0;
        public bool Edible => true;
        public bool AutomaticPickUp => false;

        public void BitByPlayer(Grasp grasp, bool eu)
        {
            bites--;
            if (!dead) Die();
            room.PlaySound(bites == 0 ? SoundID.Slugcat_Final_Bite_Fly : SoundID.Slugcat_Bite_Fly, mainBodyChunk);
            mainBodyChunk.MoveFromOutsideMyUpdate(eu, grasp.grabber.mainBodyChunk.pos);
            if (bites < 1)
            {
                (grasp.grabber as Player).ObjectEaten(this);
                grasp.Release();
                Destroy();
            }
        }

        public void ThrowByPlayer() { }

        public override void InitiateGraphicsModule() => graphicsModule ??= new BabyLongLegsGraphics(this);

        public override void Update(bool eu)
        {
            base.Update(eu);
            if (room == null) return;

            if (digestingCounter > 0)
            {
                digestingCounter--;
                if (digestingCounter > 30) eyesClosed = Math.Max(10, eyesClosed);
                stun = Math.Max(10, stun);
            }
            if (eyesClosed > 0) eyesClosed--;
            Eat(eu);
            if (!Consious) return;

            Creature prey = AI.preyTracker.MostAttractivePrey?.representedCreature.realizedCreature;
            if (prey != null && prey.room == room && eatObjects.Count == 0 && digestingCounter == 0
                && Custom.DistLess(mainBodyChunk.pos, prey.mainBodyChunk.pos, mainBodyChunk.rad + prey.mainBodyChunk.rad + 4f))
            {
                eatObjects.Add(new EatObject(prey.mainBodyChunk, Vector2.Distance(mainBodyChunk.pos, prey.mainBodyChunk.pos)));
                room.PlaySound(SoundID.Bro_Digestion_Init, mainBodyChunk);
            }

            AI.Update();
        }

        internal void FollowAI()
        {
            if (!room.IsPositionInsideBoundries(room.GetTilePosition(mainBodyChunk.pos)))
            {
                Die();
                return;
            }

            MovementConnection con = (AI.pathFinder as StandardPather).FollowPath(room.GetWorldCoordinate(mainBodyChunk.pos), true);
            if (con == default) return;

            if (con.type == MovementConnection.MovementType.ShortCut || con.type == MovementConnection.MovementType.NPCTransportation)
            {
                enteringShortCut = con.StartTile;
                if (con.type == MovementConnection.MovementType.NPCTransportation) NPCTransportationDestination = con.destinationCoord;
                lastShortCut = con;
                followingConnection = default;
                return;
            }

            followingConnection = con;
            Move(con);
        }

        private void Eat(bool eu)
        {
            Vector2 middle = mainBodyChunk.pos;
            for (int n = eatObjects.Count - 1; n >= 0; n--)
            {
                EatObject e = eatObjects[n];
                PhysicalObject owner = e.chunk.owner;
                if (e.progression > 1f)
                {
                    if (owner is Creature crit)
                    {
                        digestingCounter = (int)Custom.LerpMap(crit.Template.bodySize, 0.2f, 5f, 50f, 1100f);
                        AI.tracker.ForgetCreature(crit.abstractCreature);
                    }
                    owner.Destroy();
                    eatObjects.RemoveAt(n);
                    continue;
                }

                eyesClosed = Math.Max(eyesClosed, 15);
                if (owner.collisionLayer != 0) owner.ChangeCollisionLayer(0);
                if (owner is Creature c) c.enteringShortCut = null;

                float last = e.progression;
                e.progression += 0.0125f;
                if (last <= 0.5f && e.progression > 0.5f)
                {
                    (owner as Creature)?.Die();
                    for (int i = 0; i < owner.bodyChunkConnections.Length; i++)
                        owner.bodyChunkConnections[i].type = BodyChunkConnection.Type.Pull;
                }

                float dist = e.distance * (1f - e.progression);
                e.chunk.vel *= 0f;
                e.chunk.MoveFromOutsideMyUpdate(eu, middle + (e.chunk.pos - middle).normalized * dist);
                for (int i = 0; i < owner.bodyChunks.Length; i++)
                {
                    owner.bodyChunks[i].vel *= 1f - e.progression;
                    owner.bodyChunks[i].MoveFromOutsideMyUpdate(eu, Vector2.Lerp(owner.bodyChunks[i].pos, middle + (owner.bodyChunks[i].pos - middle).normalized * dist, e.progression));
                }
                if (owner.graphicsModule?.bodyParts != null)
                {
                    for (int i = 0; i < owner.graphicsModule.bodyParts.Length; i++)
                    {
                        owner.graphicsModule.bodyParts[i].vel *= 1f - e.progression;
                        owner.graphicsModule.bodyParts[i].pos = Vector2.Lerp(owner.graphicsModule.bodyParts[i].pos, middle, e.progression);
                    }
                }
            }
        }

        public override void Die()
        {
            eatObjects.Clear();
            base.Die();
        }
    }
}
