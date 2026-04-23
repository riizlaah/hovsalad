using PC_25.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PC_25.Forms
{
    public partial class AddIngredient : Form
    {
        OrderItem item;
        HovSalad dbc;
        public EventHandler ingChanged;
        public AddIngredient(OrderItem i, HovSalad c)
        {
            item = i;
            InitializeComponent();
            this.dbc = c;
            category.DataSource = dbc.Categories.ToList();
            category.DisplayMember = "categoryName";
            category.SelectedIndex = 0;
            ingredientNames.DisplayMember = "ingredientName";
            onCategoryChanged(null, null);
        }

        private void onSubmit(object sender, EventArgs e)
        {
            var ingredient = ingredientNames.SelectedItem as Ingredient;
            if (ingredient == null) return;
            item.ItemIngredients.Add(new ItemIngredient
            {
                Ingredient = ingredient,
                ingredientID = ingredient.ingredientID,
                quantity = Convert.ToInt32(quantity.Value)
            });
            ingChanged?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void onCategoryChanged(object sender, EventArgs e)
        {
            var selected = category.SelectedItem as Category;
            ingredientNames.DataSource = dbc.Ingredients.Where(ing => ing.categoryID == selected.categoryID).ToList();
        }
    }
}
