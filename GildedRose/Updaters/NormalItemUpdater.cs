using System;

namespace GildedRoseKata.Updaters
{
    public class NormalItemUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            item.SellIn--;
            var degradeBy = item.SellIn < 0 ? 2 : 1;
            item.Quality = Math.Max(0, item.Quality - degradeBy);
        }
    }
}