using System.Collections.Generic;
using Xunit;
using GildedRoseKata;


namespace GildedRoseTests
{
    public class GildedRoseTest
    {
        // ── Helpers ──────────────────────────────────────────────────────────

        private static Item CreateItem(string name, int sellIn, int quality)
            => new Item { Name = name, SellIn = sellIn, Quality = quality };

        private static Item UpdateAndGet(string name, int sellIn, int quality)
        {
            var item = CreateItem(name, sellIn, quality);
            var app = new GildedRose(new List<Item> { item });
            app.UpdateQuality();
            return item;
        }

        // ── Normal Items ─────────────────────────────────────────────────────

        [Fact]
        public void NormalItem_QualityDegradesByOne_BeforeSellDate()
        {
            var item = UpdateAndGet("Normal Item", sellIn: 10, quality: 20);
            Assert.Equal(19, item.Quality);
        }

        [Fact]
        public void NormalItem_SellInDecreasesBy1()
        {
            var item = UpdateAndGet("Normal Item", sellIn: 10, quality: 20);
            Assert.Equal(9, item.SellIn);
        }

        [Fact]
        public void NormalItem_QualityDegradesByTwo_AfterSellDate()
        {
            var item = UpdateAndGet("Normal Item", sellIn: 0, quality: 20);
            Assert.Equal(18, item.Quality);
        }

        [Fact]
        public void NormalItem_QualityNeverNegative()
        {
            var item = UpdateAndGet("Normal Item", sellIn: 5, quality: 0);
            Assert.Equal(0, item.Quality);
        }

        [Fact]
        public void NormalItem_QualityNeverNegative_AfterSellDate()
        {
            var item = UpdateAndGet("Normal Item", sellIn: 0, quality: 0);
            Assert.Equal(0, item.Quality);
        }

        // ── Aged Brie ────────────────────────────────────────────────────────

        [Fact]
        public void AgedBrie_QualityIncreasesBy1_BeforeSellDate()
        {
            var item = UpdateAndGet("Aged Brie", sellIn: 10, quality: 20);
            Assert.Equal(21, item.Quality);
        }

        [Fact]
        public void AgedBrie_QualityIncreasesBy2_AfterSellDate()
        {
            var item = UpdateAndGet("Aged Brie", sellIn: 0, quality: 20);
            Assert.Equal(22, item.Quality);
        }

        [Fact]
        public void AgedBrie_QualityNeverExceeds50()
        {
            var item = UpdateAndGet("Aged Brie", sellIn: 10, quality: 50);
            Assert.Equal(50, item.Quality);
        }

        [Fact]
        public void AgedBrie_QualityNeverExceeds50_AfterSellDate()
        {
            var item = UpdateAndGet("Aged Brie", sellIn: 0, quality: 49);
            Assert.Equal(50, item.Quality);
        }

        // ── Sulfuras ─────────────────────────────────────────────────────────

        [Fact]
        public void Sulfuras_QualityNeverChanges()
        {
            var item = UpdateAndGet("Sulfuras, Hand of Ragnaros", sellIn: 10, quality: 80);
            Assert.Equal(80, item.Quality);
        }

        [Fact]
        public void Sulfuras_SellInNeverChanges()
        {
            var item = UpdateAndGet("Sulfuras, Hand of Ragnaros", sellIn: 10, quality: 80);
            Assert.Equal(10, item.SellIn);
        }

        // ── Backstage Passes ─────────────────────────────────────────────────

        [Fact]
        public void BackstagePass_QualityIncreasesBy1_WhenSellInAbove10()
        {
            var item = UpdateAndGet("Backstage passes to a TAFKAL80ETC concert", sellIn: 15, quality: 20);
            Assert.Equal(21, item.Quality);
        }

        [Fact]
        public void BackstagePass_QualityIncreasesBy2_WhenSellIn10OrLess()
        {
            var item = UpdateAndGet("Backstage passes to a TAFKAL80ETC concert", sellIn: 10, quality: 20);
            Assert.Equal(22, item.Quality);
        }

        [Fact]
        public void BackstagePass_QualityIncreasesBy3_WhenSellIn5OrLess()
        {
            var item = UpdateAndGet("Backstage passes to a TAFKAL80ETC concert", sellIn: 5, quality: 20);
            Assert.Equal(23, item.Quality);
        }

        [Fact]
        public void BackstagePass_QualityDropsToZero_AfterConcert()
        {
            var item = UpdateAndGet("Backstage passes to a TAFKAL80ETC concert", sellIn: 0, quality: 20);
            Assert.Equal(0, item.Quality);
        }

        [Fact]
        public void BackstagePass_QualityNeverExceeds50()
        {
            var item = UpdateAndGet("Backstage passes to a TAFKAL80ETC concert", sellIn: 5, quality: 49);
            Assert.Equal(50, item.Quality);
        }

        // ── Conjured ─────────────────────────────────────────────────────────

        [Fact]
        public void ConjuredItem_QualityDegradesByTwo_BeforeSellDate()
        {
            var item = UpdateAndGet("Conjured Mana Cake", sellIn: 10, quality: 20);
            Assert.Equal(18, item.Quality);
        }

        [Fact]
        public void ConjuredItem_QualityDegradesByFour_AfterSellDate()
        {
            var item = UpdateAndGet("Conjured Mana Cake", sellIn: 0, quality: 20);
            Assert.Equal(16, item.Quality);
        }

        [Fact]
        public void ConjuredItem_QualityNeverNegative()
        {
            var item = UpdateAndGet("Conjured Mana Cake", sellIn: 5, quality: 1);
            Assert.Equal(0, item.Quality);
        }
    }
}