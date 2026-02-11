using System;
using System.Collections.Generic;
using UnityEngine;

namespace BizTycoon.Unity.UI
{
    public class ScreenRouter : MonoBehaviour
    {
        [SerializeField] private List<ScreenRoute> routes = new List<ScreenRoute>();
        [SerializeField] private string defaultScreen = "home";

        private readonly Dictionary<string, GameObject> routeLookup = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

        private void Awake()
        {
            routeLookup.Clear();
            foreach (var route in routes)
            {
                if (route == null || string.IsNullOrWhiteSpace(route.id) || route.root == null)
                {
                    continue;
                }

                routeLookup[route.id] = route.root;
            }

            if (!string.IsNullOrWhiteSpace(defaultScreen))
            {
                Show(defaultScreen);
            }
        }

        public void Show(string id)
        {
            foreach (var entry in routeLookup)
            {
                entry.Value.SetActive(entry.Key.Equals(id, StringComparison.OrdinalIgnoreCase));
            }
        }

        [Serializable]
        private class ScreenRoute
        {
            public string id = string.Empty;
            public GameObject root;
        }
    }
}

