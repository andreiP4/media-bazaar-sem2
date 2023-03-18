using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary;

namespace MediaBazaarWebsite.Pages
{
    public class StockData
    {
        public List<StockItem> Items { get; set; }
    }
    public class StockItem
    {
        public string Company { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Type { get; set; }
        public int inStock { get; set; }
    }


    public class Stock : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchType { get; set; }

        public List<StockItem> Results { get; set; } = new List<StockItem>();

        public void OnGet()
        {
            var data = GetStockData();

            if (!string.IsNullOrEmpty(SearchString))
            {
                if (SearchType == "Company")
                {
                    Results = data.Items.Where(i => i.Company.ToLower().Contains(SearchString.ToLower())).ToList();
                }
                else if (SearchType == "Type")
                {
                    Results = data.Items.Where(i => i.Type.ToLower().Contains(SearchString.ToLower())).ToList();
                }
            }
            if (Results.Count == 0)
            {
                Results = data.Items;
            }
        }

        private StockData GetStockData()
        {
            var data = new StockData
            {
                Items = new List<StockItem>
            {
                new StockItem { Company = "Apple", Name = "iPhone 13", Price = 1000M, Type = "Technology", inStock = 15 },
                new StockItem { Company = "Apple", Name = "Apple Watch 7", Price = 650M, Type = "Technology", inStock = 5},
                new StockItem { Company = "Samsung", Name = "Samsung Smart Fridge", Price = 500M, Type = "Consumer Electronics", inStock = 2 },
                new StockItem { Company = "Samsung", Name = "Samsung S23 Ultra", Price = 1200M, Type= "Technology", inStock = 30},
                new StockItem { Company = "Asus", Name = "Asus Gaming Laptop", Price = 1850M, Type = "Consumer Electronics", inStock = 1},
                new StockItem { Company = "Asus", Name = "Asus Monitor 240hz", Price = 450M, Type = "Consumer Electronics", inStock = 1},
                new StockItem { Company = "HAMA", Name = "HDMI Cable", Price = 10M, Type = "Wire and cables", inStock = 45},
                new StockItem { Company = "HAMA", Name = "USB Type-C Cable", Price = 3M, Type = "Wire and cables", inStock = 28}
            }
            };

            return data;
        }

    }
}