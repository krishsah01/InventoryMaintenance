using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryMaintenance
{
    // Encapsulation: InvItem bundles item data (ItemNo, Description, Price) with behavior (GetDisplayText)
    // behind public properties. The internal state is accessed and modified only through these properties,
    // allowing validation or logic to be centralized and consumers to interact with a clear, consistent API.
    public class InvItem
    {
        public int ItemNo { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        // Krish Sah
        public string GetDisplayText()
        {
            var displayText = $"{ItemNo} {Description} {Price}";
            return displayText;
        }

        // Krish Sah
        // Constructor: Initializes a new InvItem with default values (0, empty string, 0m). Useful when
        // you want to create an object first and set properties later.
        public InvItem()
        {
            ItemNo = 0;
            Description = "";
            Price = 0;
        }

        // Krish Sah
        // Constructor: Initializes a new InvItem with the provided item number, description, and price.
        // This allows creating a fully configured object in a single step.
        public InvItem(int itemNo, string description, decimal price)
        {
            ItemNo = itemNo;
            Description = description;
            Price = price;

        }
    }
}
