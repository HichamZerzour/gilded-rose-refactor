using System;

namespace GildedRoseKata.Updaters
{
    public class ConjuredItemUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            item.SellIn--;
            var degradeBy = item.SellIn < 0 ? 4 : 2;
            item.Quality = Math.Max(0, item.Quality - degradeBy);
        }
    }
}