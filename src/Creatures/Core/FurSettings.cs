using UnityEngine;

namespace UIStuff.Creatures
{
    sealed class FurSettings
    {
        public string Element;
        public int Count;
        public float Start, End;
        public float BellyDensity;
        public float Lie;
        public float LieVariation;
        public float Stiffness;

        public FAtlasElement Load()
        {
            Futile.atlasManager.LoadImage(Element);
            return Futile.atlasManager.GetElementWithName(Element);
        }

        public float Along(int i) => Mathf.Lerp(Start, End, Mathf.Clamp01((i + Random.Range(-0.4f, 0.4f)) / (Count - 1)));

        public float Around()
        {
            float r = Random.Range(-1f, 1f);
            return Mathf.PI * Mathf.Sign(r) * Mathf.Pow(Mathf.Abs(r), 2f - BellyDensity);
        }

        public float LieAt() => Mathf.Clamp01(Lie + Random.Range(-LieVariation, LieVariation));
    }
}
