using System;
using System.Collections.Generic;
using System.Linq;
using MenuCartApp.Models;

namespace MenuCartApp.Services
{
    public class MenuService
    {
        private List<MenuItem> _menuItems;

        public MenuService()
        {
            _menuItems = new List<MenuItem>();
            InitializeMenuItems();
        }

        private void InitializeMenuItems()
        {
            // Sample menu items for demonstration
            _menuItems.Add(new MenuItem
            {
                MenuItemId = 1,
                Name = "Margherita Pizza",
                Price = 12.99m,
                Active = "Yes",
                DateOfLaunch = DateTime.Now.AddDays(-30),
                Category = "Main Course",
                FreeDelivery = "No"
            });

            _menuItems.Add(new MenuItem
            {
                MenuItemId = 2,
                Name = "Caesar Salad",
                Price = 8.99m,
                Active = "Yes",
                DateOfLaunch = DateTime.Now.AddDays(-15),
                Category = "Appetizer",
                FreeDelivery = "Yes"
            });

            _menuItems.Add(new MenuItem
            {
                MenuItemId = 3,
                Name = "Chocolate Brownie",
                Price = 5.99m,
                Active = "Yes",
                DateOfLaunch = DateTime.Now.AddDays(-7),
                Category = "Dessert",
                FreeDelivery = "No"
            });
        }

        public List<MenuItem> GetAllMenuItems()
        {
            return _menuItems.Where(item => item.Active == "Yes").ToList();
        }

        public MenuItem GetMenuItemById(int id)
        {
            return _menuItems.FirstOrDefault(item => item.MenuItemId == id && item.Active == "Yes");
        }

        public List<MenuItem> GetMenuItemsByCategory(string category)
        {
            return _menuItems.Where(item => item.Category == category && item.Active == "Yes").ToList();
        }

        public List<string> GetCategories()
        {
            return _menuItems.Where(item => item.Active == "Yes")
                           .Select(item => item.Category)
                           .Distinct()
                           .ToList();
        }

        public void AddMenuItem(MenuItem item)
        {
            item.MenuItemId = _menuItems.Count > 0 ? _menuItems.Max(i => i.MenuItemId) + 1 : 1;
            _menuItems.Add(item);
        }

        public void UpdateMenuItem(MenuItem item)
        {
            var existingItem = _menuItems.FirstOrDefault(i => i.MenuItemId == item.MenuItemId);
            if (existingItem != null)
            {
                existingItem.Name = item.Name;
                existingItem.Price = item.Price;
                existingItem.Active = item.Active;
                existingItem.DateOfLaunch = item.DateOfLaunch;
                existingItem.Category = item.Category;
                existingItem.FreeDelivery = item.FreeDelivery;
            }
        }

        public void DeleteMenuItem(int id)
        {
            var item = _menuItems.FirstOrDefault(i => i.MenuItemId == id);
            if (item != null)
            {
                item.Active = "No"; // Soft delete
            }
        }
    }
}
