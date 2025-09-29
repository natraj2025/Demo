using System;
using System.Linq;
using MenuCartApp.Models;
using MenuCartApp.Services;

namespace MenuCartApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Menu Cart Application ===\n");

            // Initialize services
            var menuService = new MenuService();
            var userService = new UserService();
            var cartService = new CartService(menuService);

            // Get or create a user
            Console.Write("Enter your name: ");
            string userName = Console.ReadLine();

            var user = userService.GetUserByName(userName);
            if (user == null)
            {
                user = userService.CreateUser(userName);
                Console.WriteLine($"Welcome, {user.UserName}! (User ID: {user.UserId})");
            }
            else
            {
                Console.WriteLine($"Welcome back, {user.UserName}! (User ID: {user.UserId})");
            }

            bool continueShopping = true;

            while (continueShopping)
            {
                Console.WriteLine("\n=== MAIN MENU ===");
                Console.WriteLine("1. View all menu items");
                Console.WriteLine("2. View menu items by category");
                Console.WriteLine("3. View cart");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option (1-4): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DisplayAllMenuItems(menuService, cartService, user.UserId);
                        break;

                    case "2":
                        DisplayMenuItemsByCategory(menuService, cartService, user.UserId);
                        break;

                    case "3":
                        DisplayCart(cartService, user.UserId);
                        break;

                    case "4":
                        continueShopping = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }

            Console.WriteLine("\nThank you for using Menu Cart Application!");
        }

        static void DisplayAllMenuItems(MenuService menuService, CartService cartService, int userId)
        {
            Console.WriteLine("\n=== ALL MENU ITEMS ===");

            var menuItems = menuService.GetAllMenuItems();

            if (!menuItems.Any())
            {
                Console.WriteLine("No menu items available.");
                return;
            }

            foreach (var item in menuItems)
            {
                Console.WriteLine($"ID: {item.MenuItemId}");
                Console.WriteLine($"Name: {item.Name}");
                Console.WriteLine($"Price: ${item.Price:F2}");
                Console.WriteLine($"Category: {item.Category}");
                Console.WriteLine($"Free Delivery: {item.FreeDelivery}");
                Console.WriteLine($"Launched: {item.DateOfLaunch.ToShortDateString()}");
                Console.WriteLine("---");
            }

            Console.Write("Enter the ID of the item you want to add to cart (or 0 to go back): ");
            if (int.TryParse(Console.ReadLine(), out int itemId) && itemId > 0)
            {
                if (cartService.AddToCart(userId, itemId))
                {
                    Console.WriteLine("Item added to cart successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to add item to cart. Item may not exist.");
                }
            }
        }

        static void DisplayMenuItemsByCategory(MenuService menuService, CartService cartService, int userId)
        {
            Console.WriteLine("\n=== MENU CATEGORIES ===");

            var categories = menuService.GetCategories();

            if (!categories.Any())
            {
                Console.WriteLine("No categories available.");
                return;
            }

            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i]}");
            }

            Console.Write("Choose a category (1-{0}) or 0 to go back: ", categories.Count);

            if (int.TryParse(Console.ReadLine(), out int categoryChoice) && categoryChoice > 0 && categoryChoice <= categories.Count)
            {
                string selectedCategory = categories[categoryChoice - 1];
                var menuItems = menuService.GetMenuItemsByCategory(selectedCategory);

                Console.WriteLine($"\n=== {selectedCategory.ToUpper()} ITEMS ===");

                foreach (var item in menuItems)
                {
                    Console.WriteLine($"ID: {item.MenuItemId}");
                    Console.WriteLine($"Name: {item.Name}");
                    Console.WriteLine($"Price: ${item.Price:F2}");
                    Console.WriteLine($"Free Delivery: {item.FreeDelivery}");
                    Console.WriteLine("---");
                }

                Console.Write("Enter the ID of the item you want to add to cart (or 0 to go back): ");
                if (int.TryParse(Console.ReadLine(), out int itemId) && itemId > 0)
                {
                    if (cartService.AddToCart(userId, itemId))
                    {
                        Console.WriteLine("Item added to cart successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Failed to add item to cart. Item may not exist.");
                    }
                }
            }
        }

        static void DisplayCart(CartService cartService, int userId)
        {
            Console.WriteLine("\n=== YOUR CART ===");

            var cartItems = cartService.GetCartMenuItems(userId);
            var itemCount = cartService.GetCartItemCount(userId);
            var total = cartService.GetCartTotal(userId);

            if (!cartItems.Any())
            {
                Console.WriteLine("Your cart is empty.");
            }
            else
            {
                Console.WriteLine($"Items in cart: {itemCount}");
                Console.WriteLine("Items:");

                foreach (var item in cartItems)
                {
                    Console.WriteLine($"- {item.Name}: ${item.Price:F2}");
                }

                Console.WriteLine($"Total: ${total:F2}");

                Console.WriteLine("\nCart Options:");
                Console.WriteLine("1. Clear cart");
                Console.WriteLine("2. Back to main menu");
                Console.Write("Choose an option (1-2): ");

                string ?cartChoice = Console.ReadLine();

                if (cartChoice == "1")
                {
                    cartService.ClearCart(userId);
                    Console.WriteLine("Cart cleared.");
                }
            }
        }
    }
}
