using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;

namespace dungeon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game dungeon = new Game();
            dungeon.PlayGame();
        }
    }

    class Game
    {
        private const int STARTING_HEALTH = 100;
        public void PlayGame()
        {
            String command = "";
            Boolean gameOver = false;

            // initialising the game
            Console.WriteLine("Welcome Message...");
            Room startRoom = new Room("You are in the starting cave.");
            Room lavaRoom = new Room("You are in a dark cave with a glowing river of lava.");
            FoodItem apple = new FoodItem("apple", "a beautiful rosy red apple, it looks delicious.", 10);
            FoodItem redApple = new FoodItem("apple", "a beautiful rosy red apple, it looks delicious.", 10);
            Item stoneApple = new Item("apple", "a beautiful apple made of stone.");
            Item water = new Item("water", "Everian, the best!.");
            Item glass = new Item("glass", "glassy glass.");
            DragonCreature dragon = new DragonCreature();

            startRoom.AddConnection(new Connection(startRoom, lavaRoom, "north"));
            lavaRoom.AddConnection(new Connection(lavaRoom, startRoom, "south"));
            startRoom.AddItem(apple);
            startRoom.AddItem(glass);
            lavaRoom.AddCreature(dragon);

            Player pc = new Player(STARTING_HEALTH);
            pc.SetLocation(startRoom);
            pc.AddItem(redApple);
            pc.AddItem(stoneApple);

            // play the game
            while (!gameOver)
            {
                Console.WriteLine();
                Console.Write("What would you like to do? ");
                command = Console.ReadLine();
                gameOver = pc.DoCommand(command);
            }

            // finish off nicely and close down
            Console.WriteLine("Thank you for playing Dungeon! See you again soon, brave dungeoneer.");

            Console.ReadLine();
        }
    }

    class Player
    {
        // attributes/properties
        private int Health;
        private Room Location;
        private List<Item> Inventory = new List<Item>();
        private Dictionary<string, int> SpellBook = new Dictionary<string, int> { { "frostbolt", 50 }, { "lightning", 80 } };
        private Random random;

        public Player(int health)
        {
            Health = health;
            random = new Random();
        }
        public void AddItem(Item item)
        {
            Inventory.Add(item);
        }

        public int GetHealth()
        {
            return Health;
        }
        public void SetHealth(int health)
        {
            Health = health;
        }
        public Room GetLocation()
        {
            return Location;
        }
        public void SetLocation(Room location)
        {
            Location = location;
            Console.WriteLine(Location.GetDescription());

        }
        // other methods
        public int AdjustHealth(int health)
        {
            Health += health;
            return Health;
        }
        public Boolean DoCommand(String command)
        {
            if (command == "QUIT")
            {
                return true;
            }

            List<String> instructions = command.Split(' ').ToList();

            switch (instructions[0])
            {
                case "look":
                    Console.WriteLine(Location.GetDescription());
                    break;
                case "health":
                case "h":
                    Console.WriteLine($"You have {Health} health.");
                    break;
                case "move":
                case "go":
                    if (instructions.Count <= 1)
                    {
                        Console.WriteLine("Move where?");
                    }
                    else
                    {
                        Move(instructions[1]);
                    }
                    break;
                case "get":
                case "take":
                    Inventory.Add(Location.RemoveItem(instructions[1]));
                    break;
                case "drop":
                    string itemToDrop = instructions[1];
                    Item droppedItem = null;

                    foreach (Item item in Inventory)
                    {
                        if (item.GetName() == itemToDrop)
                        {
                            droppedItem = item;
                        }
                    }
                    if (droppedItem != null)
                    {
                        Inventory.Remove(droppedItem);
                        Location.AddItem(droppedItem);
                    }
                    else
                    {
                        Console.WriteLine("You don't have a " + itemToDrop);
                    }
                    break;
                case "attack":
                    Creature deadCreature = null;
                    foreach (Creature creature in Location.GetCreatures())
                    {
                        if (creature.GetName() == instructions[1])
                        {
                            int damage = random.Next(1, 100);
                            bool dead = creature.TakeDamage(damage);
                            if (dead)
                            {
                                Console.WriteLine($"Your attack killed the {creature.GetName()}");
                                deadCreature = creature;
                            }
                            else
                            {
                                Console.WriteLine($"Your attack caused the {creature.GetName()} to lose {damage} health.");
                                int damageTaken = creature.GetAttackDamage();
                                Console.WriteLine($"{creature.GetName()} attacks you and causes {damageTaken} damage.");
                                Health -= damageTaken;
                                if (Health < 0)
                                {
                                    Console.WriteLine("You die.");
                                    return true;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                        }
                    }
                    if (deadCreature != null)
                    {
                        Location.RemoveCreature(deadCreature);
                    }
                    break;
                case "cast":
                    if (instructions.Count < 3)
                    {
                        Console.WriteLine("Cast which spell at which target?");
                    }
                    else
                    {
                        string spell = instructions[1];
                        string target = instructions[2];
                        Creature creatureToRemove = null;

                        if (SpellBook.ContainsKey(spell))
                        {
                            foreach (Creature creature in Location.GetCreatures())
                            {
                                if (creature.GetName() == target)
                                {
                                    bool dead = creature.TakeSpellDamage(spell, SpellBook[spell]);
                                    if (dead)
                                    {
                                        Console.WriteLine($"Your {spell} killed the {creature.GetName()}");
                                        creatureToRemove = creature;
                                    }
                                    else
                                    {
                                        Health -= creature.GetAttackDamage();
                                        if (Health < 0)
                                        {
                                            Console.WriteLine("You die.");
                                            return true;
                                        }
                                        else
                                        {
                                            return false;
                                        }
                                    }
                                }
                            }
                            if (creatureToRemove != null)
                            {
                                Location.RemoveCreature(creatureToRemove);
                            }
                        }
                        else
                        {
                            Console.WriteLine("You don't know that spell!");
                        }
                    }
                    break;
                case "examine":
                    if (instructions.Count <= 1)
                    {
                        Console.WriteLine("Examine what?");
                    }
                    else
                    {
                        for (int i = 0; i < Inventory.Count; i++)
                        {
                            if (instructions[1] == Inventory[i].GetName())
                            {
                                Console.WriteLine(Inventory[i].GetDescription());
                            }
                        }

                    }

                    break;
                case "eat":
                    if (instructions.Count <= 1)
                    {
                        Console.WriteLine("Eat what?");
                    }
                    else
                    {
                        Eat(instructions[1]);
                    }

                    break;
                case "inventory":
                    String items = "\n";

                    if (Inventory.Count > 0)
                    {
                        if (Inventory.Count == 1)
                        {
                            items += $"You have the following item: {Inventory[0].GetName()}.";
                        }
                        else
                        {
                            items += $"You have the following items: {Inventory[0].GetName()}";
                            for (int i = 1; i < Inventory.Count - 1; i++)
                            {
                                items += ", " + Inventory[i].GetName();
                            }
                            items += $" and {Inventory[Inventory.Count - 1].GetName()}.";
                        }
                    }
                    else
                    {
                        items += "You aren't carrying anything.";
                    }
                    Console.WriteLine(items);
                    break;
                default:
                    Console.WriteLine("You can't do that!");
                    break;
            }

            return false; // they didn't quit
        }
        private void Move(String direction)
        {
            List<String> exits = Location.GetDirections();
            Boolean directionFound = false;

            for (int i = 0; i < exits.Count; i++)
            {
                if (direction == exits[i])
                {
                    directionFound = true;
                    if (!Location.GetConnections()[i].GoThrough(this, direction))
                    {
                        Console.WriteLine($"You can't go {direction}");
                    }
                }
            }

            if (!directionFound)
            {
                Console.WriteLine($"There is no exit to the {direction}");
            }
        }
        private void Eat(string food)
        {
            int foodPosition;

            for (foodPosition = 0; foodPosition < Inventory.Count; foodPosition++)
            {
                if (Inventory[foodPosition].GetName() == food)
                {
                    Health += Inventory[foodPosition].GetHeals();
                    Inventory.RemoveAt(foodPosition);
                    break;
                }
            }
        }
    }

    class Creature
    {
        private string Name;
        private int Health;
        protected Random random;

        public Creature(string name, int health)
        {
            Name = name;
            Health = health;
            random = new Random();
        }

        public virtual int GetAttackDamage()
        {
            return (random.Next(1, 10));
        }
        public int GetHealth()
        {
            return Health;
        }
        public string GetName()
        {
            return Name;
        }
        public void SetHealth(int amount)
        {
            Health = amount;
        }
        public bool TakeDamage(int damage)
        {
            Health -= damage;
            if (Health <= 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public virtual bool TakeSpellDamage(string spell, int damage)
        {
            Console.WriteLine($"{Name} takes {damage} from {spell}");

            return TakeDamage(damage);
        }
    }

    class DragonCreature : Creature
    {
        public DragonCreature() : base("dragon", 100) { }

        public override int GetAttackDamage()
        {
            if (random.Next(1, 3) == 1)
            {
                Console.WriteLine("The dragon engulfs you with his fiery breath");
                return 9999999;
            }
            else
            {
                return base.GetAttackDamage();
            }
        }
        public override bool TakeSpellDamage(string spell, int damage)
        {
            if (spell == "frostbolt")
            {
                return true;
            }
            else
            {
                return base.TakeSpellDamage(spell, damage);
            }
        }
    }

    class Connection
    {
        private Room RoomFrom;
        private Room RoomTo;
        private String Direction;

        public Connection(Room roomFrom, Room roomTo, String direction)
        {
            RoomFrom = roomFrom;
            RoomTo = roomTo;
            Direction = direction;
        }
        public Boolean GoThrough(Player player, String direction)
        {
            if ((player.GetLocation() == RoomFrom) && (direction == Direction))
            {
                player.SetLocation(RoomTo);
                return true;
            }
            else
            {
                return false;
            }
        }
        public String GetDirection()
        {
            return Direction;
        }
    }

    class Item
    {
        protected String Name;
        protected String Description;

        public Item(String name, String description)
        {
            Name = name;
            Description = description;
        }
        public virtual int GetHeals()
        {
            return 0;
        }
        public String GetName()
        {
            return Name;
        }
        public void SetName(String name)
        {
            Name = name;
        }
        public String GetDescription()
        {
            return Description;
        }
        public void SetDescription(String description)
        {
            Description = description;
        }
    }

    class FoodItem : Item
    {
        private int HealAmount;
        public FoodItem(String name, String description, int heals) : base(name, description)
        {
            HealAmount = heals;
        }
        public override int GetHeals()
        {
            return HealAmount;
        }
    }

    class Room
    {
        private String Description;
        private List<Item> Contents = new List<Item>();
        private List<Creature> Creatures = new List<Creature>();
        private List<Connection> Connections = new List<Connection>();

        public Room(String description)
        {
            Description = description;
        }
        public void AddItem(Item item)
        {
            Contents.Add(item);
        }
        public void AddCreature(Creature creature)
        {
            Creatures.Add(creature);
        }
        public List<Creature> GetCreatures()
        {
            return Creatures;
        }
        public void RemoveCreature(Creature creature)
        {
            Creatures.Remove(creature);
        }
        public Item RemoveItem(String name)
        {
            foreach (Item item in Contents)
            {
                if (item.GetName() == name)
                {
                    Contents.Remove(item);
                    return item;
                }
            }

            return null;
        }
        public void AddConnection(Connection connection)
        {
            Connections.Add(connection);
        }
        public List<String> GetDirections()
        {
            // This returns the directions for each Connection in index order according to the Connections List
            List<String> directions = new List<String>();

            foreach (Connection connection in Connections)
            {
                directions.Add(connection.GetDirection());
            }

            return directions;
        }

        public List<Connection> GetConnections()
        {
            return Connections;
        }
        public String GetDescription()
        {
            String items = "\n";
            if (Contents.Count > 0)
            {
                if (Contents.Count == 1)
                {
                    items += $"You can see the following item: {Contents[0].GetName()}.";
                }
                else
                {
                    items += $"You can see the following items: {Contents[0].GetName()}";
                    for (int i = 1; i < Contents.Count - 1; i++)
                    {
                        items += ", " + Contents[i].GetName();
                    }
                    items += $" and {Contents[Contents.Count - 1].GetName()}.";
                }
            }
            else
            {
                items = "";
            }

            String creatures = "\n";
            if (Creatures.Count > 0)
            {
                if (Creatures.Count == 1)
                {
                    creatures += $"You can see the following creature: {Creatures[0].GetName()}.";
                }
                else
                {
                    creatures += $"You can see the following creatures: {Creatures[0].GetName()}";
                    for (int i = 1; i < Creatures.Count - 1; i++)
                    {
                        creatures += ", " + Creatures[i].GetName();
                    }
                    creatures += $" and {Creatures[Creatures.Count - 1].GetName()}.";
                }
            }
            else
            {
                creatures = "";
            }

            String exits = "\n";
            if (Connections.Count > 0)
            {
                if (Connections.Count == 1)
                {
                    exits += $"There is an exit to the {Connections[0].GetDirection()}.";
                }
                else
                {
                    exits += $"There are exits to the {Connections[0].GetDirection()}";
                    for (int i = 1; i < Connections.Count - 1; i++)
                    {
                        exits += ", " + Connections[i].GetDirection();
                    }
                    exits += $" and {Connections[Connections.Count - 1].GetDirection()}.";
                }
            }
            else
            {
                exits += "There are no visible exits.";
            }

            return Description + items + creatures + exits;
        }
        public List<Item> GetContents()
        {
            return Contents;
        }
        public void SetDescription(String description)
        {
            Description = description;
        }
    }
}
