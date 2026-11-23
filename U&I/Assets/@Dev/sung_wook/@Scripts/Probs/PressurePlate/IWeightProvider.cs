using System.Collections.Generic;
using UnityEngine;

namespace sung_wook
{
    public interface IWeightProvider
    {
        int GetWeightIn(Bounds area);
    }

    public static class WeightProviders
    {
        private static readonly List<IWeightProvider> Providers = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Providers.Clear();
        }

        public static void Register(IWeightProvider provider)
        {
            if (provider != null && !Providers.Contains(provider)) Providers.Add(provider);
        }

        public static void Unregister(IWeightProvider provider)
        {
            Providers.Remove(provider);
        }

        public static int GetWeightIn(Bounds area)
        {
            int total = 0;
            foreach (var provider in Providers) total += provider.GetWeightIn(area);
            return total;
        }
    }
}
