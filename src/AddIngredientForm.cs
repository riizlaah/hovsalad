using HovSalad.Models;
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

namespace HovSalad
{
    public partial class AddIngredientForm : Form
    {
        private readonly HovSaladContext dbc;
        private readonly OrderItem item;
        public AddIngredientForm(OrderItem item, HovSaladContext dbc)
        {
            this.dbc = dbc;
            this.item = item;
            InitializeComponent();
            categories.DataSource = dbc.Category.Include(c => c.Ingredients).ToList();
            categories.DisplayMember = "Name";
            ingredients.DisplayMember = "Name";
            categories.SelectedIndex = 0;
        }

        public Category? GetCategory()
        {
            return (Category?)categories.SelectedItem;
        }

        public Ingredient? GetIngredient()
        {
            return (Ingredient?)ingredients.SelectedItem;
        }

        private void onSubmit(object sender, EventArgs e)
        {
            var ingredient = GetIngredient();
            if (ingredient == null)
            {
                MessageBox.Show("Please select an ingredient");
                return;
            }
            item.ItemIngredients.Add(new ItemIngredient
            {
                Ingredient = ingredient,
                IngredientId = ingredient.Id,
                Quantity = (int)quantity.Value,
            });
            DialogResult = DialogResult.OK;
        }

        private void onCategoryChanged(object sender, EventArgs e)
        {
            var category = GetCategory();
            if (category == null) return;
            ingredients.DataSource = category.Ingredients;

        }
    }
}
