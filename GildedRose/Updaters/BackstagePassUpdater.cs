using System;

namespace GildedRoseKata.Updaters
{
    public class BackstagePassUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            item.SellIn--;

            if (item.SellIn < 0)
            {
                item.Quality = 0;
                return;
            }

            var increaseBy = item.SellIn < 5 ? 3
                           : item.SellIn < 10 ? 2
                           : 1;

            item.Quality = Math.Min(50, item.Quality + increaseBy);
        }
    }
}