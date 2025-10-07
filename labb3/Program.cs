// Step 2
// Reflection:
//  - We cannot use "Use" (Weapon) OR "Open" (Map) as there properties are defined in their own classes
//    whereas Inventory.Get() only assures us we'll be getting an IItem which only defines "Name"
//  - The advantage is that we can handle multiple different classes / object as long as they subscribe to
//    a certain interface/def. The issue is that we lose the class specific functions and properties when we "reduce"
//    to the interface "type" 
var Step2Inventory = new Inventory<IItem>();
var Step2Weapon = new Weapon();
Step2Weapon.Name = "Very dangerous nuke machine gun death gun";
var Step2Map = new Map();
Step2Map.Name = "How2find sala";

Step2Inventory.Add(Step2Weapon);
Step2Inventory.Add(Step2Map);

var Step2InventoryItemsAsString = string.Join(',', Step2Inventory.GetInventoryList());
Console.WriteLine($"Step 2 inv:\n{Step2InventoryItemsAsString}");

// Step 3
// Reflection:
//  - The benefits of using separate inventories for Weapon and Map are that the methods defined within them
//    will be accessible whereas on the previous step we could only call what IItem assures us is there.
//    The downside is that our inventory can now only hold Maps OR Weapons. Not possible to hold both
int ItemsOfEachToGenerate = 5;

var Step3InventoryWeapon = new Inventory<Weapon>();
Helpers.GenerateWeapons(ItemsOfEachToGenerate).ForEach(Step3InventoryWeapon.Add);

var Step3InventoryMap = new Inventory<Map>();
Helpers.GenerateMaps(ItemsOfEachToGenerate).ForEach(Step3InventoryMap.Add);

for (int i = 0; i < ItemsOfEachToGenerate; i++)
{
    Step3InventoryWeapon.Prev();
    Step3InventoryWeapon.GetCurrent().Use();

    Step3InventoryMap.Next();
    Step3InventoryMap.GetCurrent().Open();
}

// Challange
var KeyInventory = new Inventory<Key>();
var key = new Key() { Name = "really amazing key stg" };
KeyInventory.Add(key);
KeyInventory.GetCurrent().Unlock();

// PROVIDED CODE
interface IItem
{
    string Name { get; }
}

class Weapon : IItem
{
    public string Name { get; set; }

    public void Use()
        => Console.WriteLine($"Using {Name}.");
}

class Map : IItem
{
    public string Name { get; set; }

    public void Open()
        => Console.WriteLine($"Opening {Name}.");
}

// STEP 1
class Inventory<T> where T : IItem
{
    private int InventoryPointer = 0;
    private List<T> InventoryItems = new();

    public T GetCurrent()
        => InventoryItems[InventoryPointer];
    public string GetCurrentName()
        => GetCurrent().Name;
    public List<string> GetInventoryList()
        => [.. InventoryItems.Select(item => item.Name)];
    public void Add(T Item)
        => InventoryItems.Add(Item);
    public void Next()
        => InventoryPointer = (InventoryPointer + 1) % InventoryItems.Count;
    public void Prev()
    {
        if (InventoryPointer == 0)
            InventoryPointer = InventoryItems.Count - 1;
        else
            InventoryPointer -= 1;
    }
    public void RemoveItem(T Item)
    {
        InventoryItems.Remove(Item);

        // Recalc InventoryPointer in case pointer was last item AND last item was removed
        // assignment doc did not specify desired behaviour so im taking some liberties lol
        InventoryPointer %= InventoryItems.Count;
    }
}


// Helper funcs
class Helpers
{
    private static Random rng = new();

    private static string RandomFrom(string[] array)
        => array[rng.Next(array.Length)];

    private static string GenerateName(string[] Prefixes, string[] Types, string[] Suffixes, string format)
    {
        string prefix = RandomFrom(Prefixes);
        string type = RandomFrom(Types);
        string suffix = RandomFrom(Suffixes);

        return string.Format(format, prefix, type, suffix);
    }

    public static List<T> GenerateItems<T>(
        int Count,
        string[] Prefixes,
        string[] Types,
        string[] Suffixes,
        Func<string, T> CreateItem,
        string NameFormat = "{0} {1} of {2}"
        ) where T : IItem
    {
        var items = new List<T>();
        for (int i = 0; i < Count; i++)
        {
            string GeneratedName = GenerateName(Prefixes, Types, Suffixes, NameFormat);
            items.Add(CreateItem(GeneratedName));
        }
        return items;
    }
    public static List<Weapon> GenerateWeapons(int Count)
    {
        string[] WeaponPrefixes = ["amazing", "scary", "horrendus", "bloody", "tantalizing", "bussin'"];
        string[] WeaponTypes = ["cleaver", "sword", "hatchet", "nuke", "machinegun", "blaster"];
        string[] WeaponSuffix = ["doom", "gloom", "death", "scary scary"];

        return GenerateItems(Count, WeaponPrefixes, WeaponTypes, WeaponSuffix, name => new Weapon() { Name = name });
    }

    public static List<Map> GenerateMaps(int Count)
    {
        string[] MapPrefixes = ["fantasic", "really helpfull", "glorious", "skibbidy", "enchanted"];
        string[] MapTypes = ["map", "scroll", "guide"];
        string[] MapSuffix = ["sala", "uppsala", "enköping", "virserum", "sotkcholm", "göteborg", "sala 2"];

        return GenerateItems(Count, MapPrefixes, MapTypes, MapSuffix, name => new Map() { Name = name }, "{0} {1} over {2}");
    }
}

// Challanges
class Key : IItem
{
    public string Name { get; set; }

    public void Unlock()
    {
        Console.WriteLine($"Unlocking with {Name}");
    }
}