using System;

namespace GildedRoseKata.Updaters
{
    public class AgedBrieUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            item.SellIn--;
            var increaseBy = item.SellIn < 0 ? 2 : 1;
            item.Quality = Math.Min(50, item.Quality + increaseBy);
        }
    }
}