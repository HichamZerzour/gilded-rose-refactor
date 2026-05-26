using System.Collections.Generic;

namespace GildedRoseKata.Updaters
{
    public static class ItemUpdaterFactory
    {
        private static readonly Dictionary<string, IItemUpdater> _updaters =
            new Dictionary<string, IItemUpdater>
            {
                { "Aged Brie",                                    new AgedBrieUpdater() },
                { "Backstage passes to a TAFKAL80ETC concert",    new BackstagePassUpdater() },
                { "Sulfuras, Hand of Ragnaros",                   new SulfurasUpdater() },
                { "Conjured Mana Cake",                           new ConjuredItemUpdater() },
            };

        private static readonly IItemUpdater _default = new NormalItemUpdater();

        public static IItemUpdater For(Item item)
            => _updaters.TryGetValue(item.Name, out var updater) ? updater : _default;
    }
}