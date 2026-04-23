using PC_25.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PC_25.Forms
{
    public partial class ViewOrder : Form
    {
        private readonly CustomerOrder ord;
        private readonly Form1 mainW;
        private List<ItemIngredient> ingredientsData;
        public ViewOrder(CustomerOrder custOrd, Form1 m)
        {
            ord = custOrd;
            mainW = m;
            InitializeComponent();
            Helper.generateTableColumns(orderItems, new[] { "Type", "Quantity", "Price" }, new[] { "itemType", "quantity", "Price" });
            orderItems.DataSource = ord.OrderItems.ToList();
            Helper.generateTableColumns(ingredients, new[] { "Category", "Name", "Quantity", "Price", "Subtotal" }, new[] { "Category", "Name", "quantity", "Price", "Subtotal" });
            total.Text = $"Total : {ord.totalPrice:Rp#,##0;(Rp#,##0);Rp0}";
            orderCode.Text = $"Order Code : {ord.customerOrderCode}";
            custName.Text = ord.customerName;
        }

        public void RefreshIngredients()
        {
            if (GetSelected() == null)
            {
                ingredients.DataSource = null;
                return;
            }
            ingredients.DataSource = new List<ItemIngredient>(ingredientsData);
        }

        private OrderItem GetSelected()
        {
            if(orderItems.SelectedCells.Count == 0) return null;
            return orderItems.SelectedCells[0].OwningRow.DataBoundItem as OrderItem;
        }

        private void onOrderItemCellClicked(object sender, DataGridViewCellEventArgs e)
        {
            if(e == null) return;
            ingredientsData = GetSelected().ItemIngredients.ToList();
            RefreshIngredients();
        }

        private void onBack(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            mainW.Show();
        }
    }
}
