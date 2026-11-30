using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace STP.Presentation.UI
{
    /// <summary>Resolves named controls once while they still belong to their original view.</summary>
    internal sealed class ProductionUiElements
    {
        private readonly VisualElement root;
        private readonly string missing;
        private readonly Dictionary<string,VisualElement> elements = new Dictionary<string,VisualElement>(StringComparer.Ordinal);

        internal ProductionUiElements(VisualElement root, string missing)
        {
            this.root = root;
            this.missing = missing;
        }

        internal T Require<T>(string name) where T : VisualElement
        {
            if (elements.TryGetValue(name, out var previous) && previous is T cached &&
                cached.name == name && root.Contains(cached)) return cached;
            var element = root.Q<T>(name) ?? throw new InvalidOperationException(missing + name);
            elements[name] = element;
            return element;
        }
    }
}
