using HovSalad.Models;
using Microsoft.EntityFrameworkCore;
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

namespace HovSalad
{
    public partial class OrderForm : Form
    {
        private bool postSubmit { get; set; } = false;
        private List<OrderItem> orderItems = new List<OrderItem>();
        private readonly HovSaladContext dbc;
        private Ingredient lettuce;
        private Ingredient rice;
        //private Dictionary<string, Ingredient>
        public OrderForm()
        {
            dbc = new HovSaladContext();
            lettuce = dbc.Ingredient.Include(i => i.Category).First(i => i.Name == "Lettuce");
            rice = dbc.Ingredient.Include(i => i.Category).First(i => i.Name == "Rice");
            InitializeComponent();
            Helper.LockWindow(this);
            Helper.GenTableCols(orderItemsTable, ["No", "Type", "Quantity", "Price"], ["No", "ItemType", "Quantity", "TotalPrice"]);
            orderItemsTable.Columns.Add(new DataGridViewButtonColumn
            {
                HeaderText = "",
                Text = "Remove",
                UseColumnTextForButtonValue = true,
            });
            orderItemsTable.Columns[2].DefaultCellStyle.BackColor = Color.LightYellow;
            orderItemsTable.Columns[2].ReadOnly = false;
            Helper.GenTableCols(ingredientTable, ["Category", "Name", "Quantity", "Price", "Sub Total"], ["CategoryName", "IngredientName", "Quantity", "IngredientPrice", "TotalPrice"]);
            ingredientTable.Columns.Add(new DataGridViewButtonColumn
            {
                HeaderText = "",
                Text = "Remove",
                UseColumnTextForButtonValue = true,
            });
            ingredientTable.Columns[2].DefaultCellStyle.BackColor = Color.LightYellow;
            ingredientTable.Columns[2].ReadOnly = false;
            ingredientTable.ReadOnly = false;
            orderItemsTable.ReadOnly = false;
            orderItemsTable.DataSourceChanged += (s, e) =>
            {
                RefreshPrice();
            };
            orderItemsTable.CellValueChanged += (s, e) =>
            {
                orderItemsTable.Refresh();
                RefreshPrice();
            };
            ingredientTable.DataSourceChanged += (s, e) =>
            {
                RefreshPrice();
            };
            ingredientTable.CellValueChanged += (s, e) =>
            {
                ingredientTable.Refresh();
                orderItemsTable.Refresh();
                RefreshPrice();
            };
            orderCodeLb.Hide();
            RefreshOrderItems();
        }
        private void RefreshOrderItems()
        {
            orderItemsTable.DataSource = new List<OrderItem>(orderItems);
            RefreshPrice();
            RefreshIngredients();
        }

        private void RefreshIngredients()
        {
            var item = GetSelectedOrderItem();
            if (item == null)
            {
                ingredientTable.DataSource = null;
                return;
            }
            ingredientTable.DataSource = new List<ItemIngredient>(item.ItemIngredients);
            RefreshPrice();
        }

        private void RefreshPrice()
        {
            var total = orderItems.Sum(oi => oi.TotalPrice);
            priceLb.Text = total.ToString("Rp#,##0;(Rp#,##0);Rp0");
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (orderItems.Count == 0) return;
            e.Cancel = MessageBox.Show("Are you sure?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.No;
        }

        private void onAddSalad(object sender, EventArgs e)
        {
            orderItems.Add(new OrderItem
            {
                ItemType = "Salad",
                ItemIngredients = new List<ItemIngredient>
                {
                    new ItemIngredient
                    {
                        Ingredient = lettuce,
                        IngredientId = lettuce.Id,
                    },
                }
            });
            RefreshOrderItems();
        }

        private void onAddProtein(object sender, EventArgs e)
        {
            orderItems.Add(new OrderItem
            {
                ItemType = "Protein Bowl",
                ItemIngredients = new List<ItemIngredient>
                {
                    new ItemIngredient
                    {
                        Ingredient = rice,
                        IngredientId = rice.Id,
                    },
                }
            });
            RefreshOrderItems();
        }

        private OrderItem? GetSelectedOrderItem()
        {
            if (orderItemsTable.CurrentRow == null) return null;
            return orderItemsTable.CurrentRow.DataBoundItem as OrderItem;
        }

        private ItemIngredient? GetSelectedIngredientItem()
        {
            if (ingredientTable.CurrentRow == null) return null;
            return ingredientTable.CurrentRow.DataBoundItem as ItemIngredient;
        }

        private void onAddIngredient(object sender, EventArgs e)
        {
            var item = GetSelectedOrderItem();
            if (item == null)
            {
                MessageBox.Show("Please select an item");
                return;
            }
            var dialog = new AddIngredientForm(item, dbc);
            dialog.ShowDialog();
            RefreshIngredients();
        }

        private bool IsValidSalad(OrderItem item)
        {
            return item.ItemIngredients.Any(ii => ii.Ingredient.Category.Name == "Vegetable") && item.ItemIngredients.Any(ii => ii.Ingredient.Category.Name == "Dressing");
        }

        private bool IsValidProtein(OrderItem item)
        {
            return item.ItemIngredients.Any(ii => ii.Ingredient.Category.Name == "Protein") && item.ItemIngredients.Any(ii => ii.Ingredient.Category.Name == "Topping");
        }

        private void onSubmit(object sender, EventArgs e)
        {
            if (postSubmit)
            {
                Close();
                return;
            }
            if (customerName.Text.Trim() == "")
            {
                MessageBox.Show("Customer name is required");
                return;
            }
            if (orderItems.Count == 0)
            {
                MessageBox.Show("Order items can't be empty");
                return;
            }
            if (orderItems.Any(oi => oi.ItemIngredients.Count == 0))
            {
                MessageBox.Show("There is one order item that doesn't have ingredient");
                return;
            }
            if (orderItems.Where(oi => oi.ItemType == "Salad").Any(oi => !IsValidSalad(oi)))
            {
                MessageBox.Show("There is one order item that isn't a valid salad");
                return;
            }
            if (orderItems.Where(oi => oi.ItemType == "Protein Bowl").Any(oi => !IsValidProtein(oi)))
            {
                MessageBox.Show("There is one order item that isn't a valid protein bowl");
                return;
            }
            var code = $"{DateTime.Now:yyMMdd-HHmmss}-{Helper.RandStr(6)}";
            var custOrder = new CustomerOrder
            {
                CustomerName = customerName.Text.Trim(),
                Code = code,
                OrderItems = orderItems,
            };
            dbc.CustomerOrder.Add(custOrder);
            dbc.SaveChanges();
            postSubmit = true;
            orderItemsTable.Columns[2].ReadOnly = true;
            orderItemsTable.Columns[2].DefaultCellStyle.BackColor = Color.White;
            orderItemsTable.Columns.RemoveAt(4);
            ingredientTable.Columns[2].ReadOnly = true;
            ingredientTable.Columns[2].DefaultCellStyle.BackColor = Color.White;
            ingredientTable.Columns.RemoveAt(5);
            orderCodeLb.Text = $"Order Code: {code}";
            customerName.ReadOnly = true;
            orderCodeLb.Show();
            addSalad.Hide();
            addProteinBowl.Hide();
            addIngredients.Hide();
            submitBtn.Text = "Back to Home";
            ingredientTable.ReadOnly = true;
            orderItemsTable.ReadOnly = true;
        }

        private void onOrderItemCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;
            RefreshIngredients();
            if (e.ColumnIndex == 4)
            {
                var item = GetSelectedOrderItem();
                if (item == null) return;
                orderItems.Remove(item);
                RefreshOrderItems();
            }
        }

        private void onOrderItemCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex > -1)
            {
                e.Value = e.RowIndex + 1;
            }
        }

        private void onIngredientCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 5 && e.RowIndex > -1)
            {
                var item = GetSelectedOrderItem();
                if (item == null) return;
                var ii = GetSelectedIngredientItem();
                if (ii == null) return;
                item.ItemIngredients.Remove(ii);
                RefreshIngredients();
            }
        }

        private void onOrderItemCellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                var val = e.Value ?? "";
                if (!int.TryParse(val.ToString(), out int qty))
                {
                    MessageBox.Show("Order Item quantity not valid");
                    e.Value = 1;
                    e.ParsingApplied = true;
                    return;
                }
                if (qty <= 0)
                {
                    MessageBox.Show("Order Item quantity not valid");
                    e.Value = 1;
                }
                else
                {
                    e.Value = qty;
                }
                e.ParsingApplied = true;
            }
        }

        private void onIngredientCellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                var val = e.Value ?? "";
                if (!int.TryParse(val.ToString(), out int qty))
                {
                    MessageBox.Show("Order Item quantity not valid");
                    e.Value = 1;
                    e.ParsingApplied = true;
                    return;
                }
                if (qty <= 0)
                {
                    MessageBox.Show("Order Item quantity not valid");
                    e.Value = 1;
                }
                else
                {
                    e.Value = qty;
                }
                e.ParsingApplied = true;
            }
        }
    }
}
