using HovSalad2.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HovSalad2.Forms
{
    public partial class AddIngredient : Form
    {
        private readonly HovSaladContext dbc;
        private readonly OrderItem orderItem;

        public AddIngredient(HovSaladContext ctx, OrderItem ord)
        {
            dbc = ctx;
            orderItem = ord;
            InitializeComponent();
            DialogResult = DialogResult.Cancel;
            Helper.SetupWindow(this);
            categories.DisplayMember = "CategoryName";
            ingredients.DisplayMember = "IngredientName";
            categories.DataSource = dbc.Categories.ToList();
            categories.SelectedIndex = 0;
            //ingredients.DataSource = dbc.Ingredients
        }

        private void onCategoryChanged(object sender, EventArgs e)
        {
            var selectedCategory = (categories.SelectedItem as Category)?.CategoryId ?? 0;
            ingredients.DataSource = dbc.Ingredients.Include(i => i.Category).Where(i => i.CategoryId == selectedCategory).ToList();
        }

        private void onSubmit(object sender, EventArgs e)
        {
            if(quantity.Value < 1)
            {
                MessageBox.Show("Quantity must be more than zero");
                return;
            }
            var ing = ingredients.SelectedItem as Ingredient;
            if(ing != null)
            {
                orderItem.AddIngredient(ing, Convert.ToInt32(quantity.Value));
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            MessageBox.Show("Ingredient must be selected");
            return;
        }
    }
}
