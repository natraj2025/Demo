using System;
using System.Collections.Generic;
using System.Linq;
using MenuCartApp.Models;

namespace MenuCartApp.Services
{
    public class CartService
    {
        private List<Cart> _cartItems;
        private MenuService _menuService;

        public CartService(MenuService menuService)
        {
            _cartItems = new List<Cart>();
            _menuService = menuService;
        }

        public List<Cart> GetCartItems(int userId)
        {
            return _cartItems.Where(cart => cart.UserId == userId).ToList();
        }

        public bool AddToCart(int userId, int menuItemId)
        {
            // Check if menu item exists and is active
            var menuItem = _menuService.GetMenuItemById(menuItemId);
            if (menuItem == null)
            {
                return false;
            }

            // Check if item already exists in cart
            var existingCartItem = _cartItems.FirstOrDefault(cart =>
                cart.UserId == userId && cart.MenuItemId == menuItemId);

            if (existingCartItem != null)
            {
                // Item already in cart - you could increment quantity here if needed
                return true;
            }

            // Add new item to cart
            var cartItem = new Cart
            {
                CartId = _cartItems.Count > 0 ? _cartItems.Max(c => c.CartId) + 1 : 1,
                UserId = userId,
                MenuItemId = menuItemId
            };

            _cartItems.Add(cartItem);
            return true;
        }

        public bool RemoveFromCart(int userId, int menuItemId)
        {
            var cartItem = _cartItems.FirstOrDefault(cart =>
                cart.UserId == userId && cart.MenuItemId == menuItemId);

            if (cartItem != null)
            {
                _cartItems.Remove(cartItem);
                return true;
            }

            return false;
        }

        public void ClearCart(int userId)
        {
            _cartItems.RemoveAll(cart => cart.UserId == userId);
        }

        public decimal GetCartTotal(int userId)
        {
            var cartItems = GetCartItems(userId);
            decimal total = 0;

            foreach (var cartItem in cartItems)
            {
                var menuItem = _menuService.GetMenuItemById(cartItem.MenuItemId);
                if (menuItem != null)
                {
                    total += menuItem.Price;
                }
            }

            return total;
        }

        public int GetCartItemCount(int userId)
        {
            return _cartItems.Count(cart => cart.UserId == userId);
        }

        public List<MenuItem> GetCartMenuItems(int userId)
        {
            var cartItems = GetCartItems(userId);
            var menuItems = new List<MenuItem>();

            foreach (var cartItem in cartItems)
            {
                var menuItem = _menuService.GetMenuItemById(cartItem.MenuItemId);
                if (menuItem != null)
                {
                    menuItems.Add(menuItem);
                }
            }

            return menuItems;
        }
    }
}
