namespace Homework3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Category fastFood = new Category(1, "Fast Food", "Yemek");
            Category dessert = new Category(2, "Dessert", "Yemek");

            Dish burger = new Dish(1, "Yemek", 7.5, fastFood);
            Dish fries = new Dish(2, "Yemek", 3.5, fastFood);
            Dish cake = new Dish(3, "Yemek", 5.0, dessert);

            Restaurant restoran = new Restaurant("House", "Baku");

            restoran[0] = burger;
            restoran[1] = fries;
            restoran[2] = cake;

            Console.WriteLine("MENYU:");
            for (int i = 0; i < restoran.MenuCount; i++)
            {
                Console.WriteLine($"{restoran[i].Name} - {restoran[i].Price} AZN ({restoran[i].Category.Name})");
            }

            Order order1 = new Order(1);
            order1[0] = restoran[0];
            order1[1] = restoran[2];

            restoran.AddOrder(order1);

            Order order2 = new Order(2);
            order2[0] = restoran[1];
            restoran.AddOrder(order2);

            Console.WriteLine("\nSifaris:");
            for (int i = 0; i < restoran.OrderCount; i++)
            {
                Order o = restoran.GetOrderById(i + 1);
                Console.WriteLine($"Sifaris {o.Id}: Toplam {o.TotalAmount} AZN");
            }

            Console.WriteLine("\nFast Food :");
            Dish[] result = restoran.FindDishesByCategory(fastFood);
            for (int i = 0; i < result.Length && result[i] != null; i++)
            {
                Console.WriteLine(result[i].Name);
            }
        }
    }

    class Category
    {
        public int Id { get; }
        public string Name { get; }
        public string Description { get; set; }

        public Category(int id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }
    }

    class Dish
    {
        public int Id { get; }
        public string Name { get; }
        public double Price { get; }
        public Category Category { get; }

        public Dish(int id, string name, double price, Category category)
        {
            Id = id;
            Name = name;
            Price = price;
            Category = category;
        }
    }

    class Order
    {
        private Dish[] dishes = new Dish[10];
        public int Id { get; }
        public double TotalAmount { get; private set; }

        public Order(int id)
        {
            Id = id;
        }

        public Dish this[int index]
        {
            get { return dishes[index]; }
            set
            {
                dishes[index] = value;
                TotalAmount += value.Price;
            }
        }

        public Dish[] GetAllDishes()
        {
            return dishes;
        }
    }

    class Restaurant
    {
        private Dish[] menu = new Dish[50];
        private Order[] orders = new Order[50];

        public string Name { get; }
        public string Address { get; }

        public int MenuCount { get; private set; }
        public int OrderCount { get; private set; }

        public Restaurant(string name, string address)
        {
            Name = name;
            Address = address;
        }

        public Dish this[int index]
        {
            get { return menu[index]; }
            set
            {
                menu[index] = value;
                MenuCount++;
            }
        }

        public Dish[] FindDishesByCategory(Category category)
        {
            Dish[] found = new Dish[MenuCount];
            int count = 0;

            for (int i = 0; i < MenuCount; i++)
            {
                if (menu[i] != null && menu[i].Category.Id == category.Id)
                {
                    found[count++] = menu[i];
                }
            }
            return found;
        }

        public void AddOrder(Order order)
        {
            orders[OrderCount++] = order;
        }

        public Order GetOrderById(int id)
        {
            for (int i = 0; i < OrderCount; i++)
            {
                if (orders[i] != null && orders[i].Id == id)
                    return orders[i];
            }
            return null;
        }
    }
}
}
