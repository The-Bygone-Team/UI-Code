using RWCustom;
using UnityEngine;

namespace UIStuff.Creatures
{
    interface IFurBody
    {
        void FurAnchor(float along, float around, float timeStacker, out Vector2 root, out Vector2 outward, out Vector2 back);
    }

    sealed class CreatureFur
    {
        private readonly FurSettings set;
        private readonly float length;
        private readonly float[] along, around, lie;
        private const float RaiseSpeed = 1f / 60f;

        private readonly Vector2[] offset, lastOffset, vel;
        private float raise;

        public int SpriteCount => set.Count;

        public CreatureFur(FurSettings set, int seed)
        {
            this.set = set;
            length = set.Load().sourcePixelSize.y;
            along = new float[set.Count];
            around = new float[set.Count];
            lie = new float[set.Count];
            offset = new Vector2[set.Count];
            lastOffset = new Vector2[set.Count];
            vel = new Vector2[set.Count];

            Random.State state = Random.state;
            Random.InitState(seed);
            for (int i = 0; i < set.Count; i++)
            {
                along[i] = set.Along(set.Count - 1 - i);
                around[i] = set.Around();
                lie[i] = set.LieAt();
            }
            Random.state = state;
        }

        public static void WrapAround(Vector2 center, float rad, Vector2 back, float around, float facing, out Vector2 root, out Vector2 outward)
        {
            Vector2 side = Vector2.Perpendicular(back);
            float across = Mathf.Sin(around + Mathf.Asin(Mathf.Clamp(facing, -1f, 1f)));
            root = center + side * (across * rad);
            outward = Vector2.Lerp(back, side * Mathf.Sign(across), Mathf.Abs(across));
        }

        private Vector2 RestOffset(int i, IFurBody body)
        {
            body.FurAnchor(along[i], around[i], 1f, out _, out Vector2 outward, out Vector2 back);
            return Vector2.Lerp(outward, back, Mathf.Pow(lie[i], Mathf.Lerp(1f, 15f, raise))).normalized * length;
        }

        public void Update(IFurBody body, float raised = 0f)
        {
            raise = Mathf.MoveTowards(raise, raised, RaiseSpeed);
            for (int i = 0; i < set.Count; i++)
            {
                Vector2 target = RestOffset(i, body);
                lastOffset[i] = offset[i];
                vel[i] = (vel[i] + (target - offset[i]) * Mathf.Lerp(0.1f, 0.5f, set.Stiffness)) * 0.7f;
                vel[i] += Custom.RNV() * (raise * Random.value * 2f);
                offset[i] = (offset[i] + vel[i]).normalized * length;
            }
        }

        public void Reset(IFurBody body)
        {
            for (int i = 0; i < set.Count; i++)
            {
                offset[i] = lastOffset[i] = RestOffset(i, body);
                vel[i] = Vector2.zero;
            }
        }

        public void InitiateSprites(FSprite[] sprites, int start)
        {
            for (int i = 0; i < set.Count; i++)
                sprites[start + i] = new FSprite(set.Element) { anchorY = 0f };
        }

        public void DrawSprites(FSprite[] sprites, int start, IFurBody body, float timeStacker, Vector2 camPos, Color color)
        {
            for (int i = 0; i < set.Count; i++)
            {
                body.FurAnchor(along[i], around[i], timeStacker, out Vector2 root, out Vector2 outward, out Vector2 back);
                Vector2 dir = Vector2.Lerp(lastOffset[i], offset[i], timeStacker);
                FSprite sprite = sprites[start + i];
                sprite.SetPosition(root - camPos);
                sprite.rotation = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
                sprite.scaleX = Mathf.Sign(back.x * outward.y - back.y * outward.x);
                sprite.color = color;
            }
        }
    }
}
