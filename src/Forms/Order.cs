using HovSalad2.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HovSalad2.Forms
{
    public partial class Order : Form
    {
        private readonly HovSaladContext dbc;
        private readonly Main mainWindow;
        private List<OrderItem> orderItems = new List<OrderItem>();
        public Order(HovSaladContext ctx, Main mw)
        {
            dbc = ctx;
            mainWindow = mw;
            InitializeComponent();
            Helper.SetupWindow(this);
            Helper.GenerateTableColumns(orderItemsTable, ["No", "Type", "Quantity", "Price"], ["No", "ItemType", "Quantity", "PriceStr"]);
            Helper.GenerateTableColumns(ingredientsTable, ["Category", "Name", "Quantity", "Price", "Sub Total"], ["CategoryName", "IngredientName", "Quantity", "Price", "Subtotal"]);
            var rmCol1 = new DataGridViewButtonColumn
            {
                Text = "Remove",
                //Name = "Remove",
                UseColumnTextForButtonValue = true
            };
            var rmCol2 = new DataGridViewButtonColumn
            {
                Text = "Remove",
                //Name = "Remove",
                UseColumnTextForButtonValue = true
            };
            orderItemsTable.Columns.Add(rmCol1);
            ingredientsTable.Columns.Add(rmCol2);
            orderItemsTable.Columns[2].DefaultCellStyle.BackColor = SystemColors.Info;
            orderItemsTable.Columns[2].ReadOnly = false;
            ingredientsTable.Columns[2].DefaultCellStyle.BackColor = SystemColors.Info;
            ingredientsTable.Columns[2].ReadOnly = false;
            orderCodeLb.Hide();
        }

        private decimal CalculateTotalPrice()
        {
            var total = orderItems.Sum(o => o.GetTotalPrice());
            totalPriceLb.Text = $"{total:Rp#,##0;(Rp#,##0);Rp0}";
            return total;
        }

        private void RefreshOrders()
        {
            orderItemsTable.DataSource = new List<OrderItem>(orderItems);
            RefreshIngredients();
        }

        private OrderItem? GetSelected()
        {
            if (orderItemsTable.SelectedCells.Count == 0) return null;
            return orderItemsTable.CurrentRow.DataBoundItem as OrderItem;
        }

        private void RefreshIngredients()
        {
            ingredientsTable.DataSource = GetSelected()?.ItemIngredients.ToList();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (submitBtn.Text != "Submit") return;
            if (orderItems.Count == 0) return;
            var res = MessageBox.Show("Are you sure want to leave? This order won't be saved", "Confirmation", MessageBoxButtons.YesNo);
            e.Cancel = res == DialogResult.No;
        }

        protected override void OnClosed(EventArgs e)
        {
            mainWindow.Show();
        }

        private void onAddSalad(object sender, EventArgs e)
        {
            var item = new OrderItem
            {
                ItemType = "Salad",
                Quantity = 1,
            };
            var ing = dbc.Ingredients.Include(i => i.Category).First(i => i.IngredientName == "Lettuce");
            item.ItemIngredients.Add(new ItemIngredient
            {
                IngredientId = ing.IngredientId,
                Ingredient = ing,
                Quantity = 1
            });
            orderItems.Add(item);
            RefreshOrders();
        }

        private void onAddProteinBowl(object sender, EventArgs e)
        {
            var item = new OrderItem
            {
                ItemType = "Protein Bowl",
                Quantity = 1,
            };
            var ing = dbc.Ingredients.Include(i => i.Category).First(i => i.IngredientName == "Rice");
            item.ItemIngredients.Add(new ItemIngredient
            {
                IngredientId = ing.IngredientId,
                Ingredient = ing,
                Quantity = 1
            });
            orderItems.Add(item);
            RefreshOrders();
        }

        private void onAddIngredients(object sender, EventArgs e)
        {
            if (GetSelected() == null) return;
            var window = new AddIngredient(dbc, GetSelected());
            var res = window.ShowDialog();
            if (res == DialogResult.OK)
            {
                RefreshIngredients();
                orderItemsTable.Refresh();
            }
        }

        private void onSubmit(object sender, EventArgs e)
        {
            if(submitBtn.Text != "Submit")
            {
                Close();
                return;
            }
            if(customerName.Text.Trim() == "")
            {
                MessageBox.Show("Customer name is required");
                return;
            }
            if (orderItems.Count == 0)
            {
                MessageBox.Show("Order item can't be empty");
                return;
            }
            if(orderItems.Where(o => o.ItemType == "Salad").Any(o => !IsSaladValid(o)))
            {
                MessageBox.Show("There's a not valid Salad order");
                return;
            }
            if (orderItems.Where(o => o.ItemType == "Protein Bowl").Any(o => !IsProteinBowlValid(o)))
            {
                MessageBox.Show("There's a not valid Protein Bowl order");
                return;
            }
            var order = new CustomerOrder
            {
                CustomerName = customerName.Text,
                OrderDate = DateTime.Now,
                CustomerOrderCode = Helper.GenerateOrderCode(),
                TotalPrice = CalculateTotalPrice()
            };
            dbc.CustomerOrders.Add(order);
            dbc.SaveChanges();
            orderCodeLb.Text = $"Order Code: {order.CustomerOrderCode}";
            orderCodeLb.Show();
            submitBtn.Text = "Back to Home";
            addSaladBtn.Hide();
            addProteinBowlBtn.Hide();
            addIngredientBtn.Hide();
            customerName.ReadOnly = true;
            orderItemsTable.Columns.RemoveAt(4);
            orderItemsTable.ReadOnly = true;
            ingredientsTable.Columns.RemoveAt(5);
            ingredientsTable.ReadOnly = true;
        }

        private bool IsSaladValid(OrderItem item)
        {
            return item.ItemIngredients.Any(ii => ii.CategoryName == "Vegetable") && item.ItemIngredients.Any(ii => ii.CategoryName == "Dressing");
        }

        private bool IsProteinBowlValid(OrderItem item)
        {
            return item.ItemIngredients.Any(ii => ii.CategoryName == "Protein") && item.ItemIngredients.Any(ii => ii.CategoryName == "Topping");
        }
        private void onOrderItemsDSChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }

        private void onIngredientsDSChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }

        private void onOrderItemsCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                e.Value = e.RowIndex + 1;
            }
        }

        private void onOrderItemsCellClicked(object sender, DataGridViewCellEventArgs e)
        {
            CalculateTotalPrice();
            RefreshIngredients();
            if (GetSelected() == null) return;
            if (e.ColumnIndex != 4)
            {
                return;
            }
            orderItems.RemoveAt(e.RowIndex);
            RefreshOrders();
            CalculateTotalPrice();
        }

        private void onIngredientsCellClicked(object sender, DataGridViewCellEventArgs e)
        {
            CalculateTotalPrice();
            if (GetSelected() == null) return;
            var item = ingredientsTable.SelectedCells[0].OwningRow.DataBoundItem as ItemIngredient;
            if (item == null) return;
            if (e.ColumnIndex != 5) return;
            GetSelected().ItemIngredients.Remove(item);
            RefreshIngredients();
            CalculateTotalPrice();
            orderItemsTable.Refresh();
        }

        private void onOrderItemsCellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex != 2) return;
            var validInt = int.TryParse(e.FormattedValue.ToString(), out int val);
            if (!validInt)
            {
                e.Cancel = true;
            }
            else
            {
                if (val < 1)
                {
                    e.Cancel = true;
                }
            }
        }

        private void onIngredientCellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex != 2) return;
            var validInt = int.TryParse(e.FormattedValue.ToString(), out int val);
            if (!validInt)
            {
                e.Cancel = true;
            }
            else
            {
                if (val < 1)
                {
                    e.Cancel = true;
                }
            }
        }

        private void onOrderItemCellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            orderItemsTable.Refresh();
            CalculateTotalPrice();
        }

        private void onIngredientCellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            ingredientsTable.Refresh();
            orderItemsTable.Refresh();
            CalculateTotalPrice();
        }
    }
}
