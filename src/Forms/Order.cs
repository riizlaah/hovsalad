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
    public partial class Order : Form
    {
        private readonly HovSalad dbc;
        private readonly Form1 mainW;
        private List<OrderItem> orders = new List<OrderItem>();
        private List<ItemIngredient> ingredientsData;
        bool hasSubmitted = false;
        public Order(HovSalad c, Form1 m)
        {
            dbc = c;
            mainW = m;
            InitializeComponent();
            Helper.generateTableColumns(orderItems, new[] { "No", "Type", "Quantity", "Price" }, new[] { "no", "itemType", "quantity", "Price" });
            var rmBtn = new DataGridViewButtonColumn();
            rmBtn.Text = "Remove";
            rmBtn.UseColumnTextForButtonValue = true;
            rmBtn.Name = "Remove";
            orderItems.Columns.Add(rmBtn);
            Helper.generateTableColumns(ingredients, new[] { "Category", "Name", "Quantity", "Price", "Subtotal" }, new[] { "Category", "Name", "quantity", "Price", "Subtotal" });
            var rmBtn2 = new DataGridViewButtonColumn();
            rmBtn2.Text = "Remove";
            rmBtn2.UseColumnTextForButtonValue = true;
            rmBtn2.Name = "Remove";
            ingredients.Columns.Add(rmBtn2);
            orderItems.Columns[2].ReadOnly = false;
            orderItems.Columns[2].DefaultCellStyle.BackColor = Color.LightYellow;
            ingredients.Columns[2].ReadOnly = false;
            ingredients.Columns[2].DefaultCellStyle.BackColor = Color.LightYellow;
        }

        public void RefreshOrders()
        {
            orderItems.DataSource = new List<OrderItem>(orders);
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

        private void onAddSalad(object sender, EventArgs e)
        {
            var item = new OrderItem
            {
                itemType = "Salad",
                quantity = 1,
            };
            item.ItemIngredients.Add(new ItemIngredient
            {
                quantity = 1,
                Ingredient = dbc.Ingredients.Include("Category").First(i => i.ingredientName == "Lettuce")
            });
            orders.Add(item);
            RefreshOrders();
            onOrderItemCellClicked(null, null);
        }

        private void onAddProteinBowl(object sender, EventArgs e)
        {
            var item = new OrderItem
            {
                itemType = "Protein Bowl",
                quantity = 1,
            };
            item.ItemIngredients.Add(new ItemIngredient
            {
                quantity = 1,
                Ingredient = dbc.Ingredients.Include("Category").First(i => i.ingredientName == "Rice")
            });
            orders.Add(item);
            RefreshOrders();
            onOrderItemCellClicked(null, null);
        }

        private OrderItem GetSelected()
        {
            if(orderItems.SelectedCells.Count == 0) return null;
            return orderItems.SelectedCells[0].OwningRow.DataBoundItem as OrderItem;
        }

        private void onAddIngredients(object sender, EventArgs e)
        {
            var selected = GetSelected();
            if(selected == null) return;
            var dialog = new AddIngredient(selected, dbc);
            var res = dialog.ShowDialog();
            dialog.ingChanged += (s, e2) =>
            {
                //RefreshOrders();
            };
            ingredientsData = selected.ItemIngredients.ToList();
            RefreshIngredients();
            //RefreshIngredients();
            //RefreshOrders();
        }

        private void onSubmit(object sender, EventArgs e)
        {
            if(custName.Text.Trim() == "")
            {
                MessageBox.Show("Customer name required");
                return;
            }
            if(orders.Count == 0)
            {
                MessageBox.Show("Order can't be empty");
                return;
            }
            if (orders.Any(o => o.ItemIngredients.Count == 0))
            {
                MessageBox.Show("Item Ingredients can't be empty");
                return;
            }
            if(orders.Where(o => o.itemType == "Salad").Any(o => !SaladValid(o)))
            {
                MessageBox.Show("A salad must contains at least one vegetables and dressing");
                return;
            }
            if(orders.Where(o => o.itemType == "Protein Bowl").Any(o => !ProteinBowlValid(o)))
            {
                MessageBox.Show("A Protein Bowl must contains at least one protein and topping");
                return;
            }
            if(orders.Any(o => o.quantity < 1))
            {
                MessageBox.Show("There's an order item quantity that is not valid");
                return;
            }
            if(orders.Any(o => o.ItemIngredients.Any(ii => ii.quantity < 1)))
            {
                MessageBox.Show("There's an item ingredient quantity that is not valid");
                return;
            }
            var order = new CustomerOrder
            {
                customerName = custName.Text,
                OrderItems = orders,
                totalPrice = GetTotal(),
                customerOrderCode = GenerateCustomerOrderCode(),
                orderDate = DateTime.Now,
            };
            dbc.CustomerOrders.Add(order);
            dbc.SaveChanges();
            hasSubmitted = true;
            var w = new ViewOrder(order, mainW);
            w.Show();
            Close();
        }

        private decimal GetTotal()
        {
            return orders.Sum(o => o.quantity * o.ItemIngredients.Sum(ii => ii.Subtotal));
        }

        private string GenerateCustomerOrderCode()
        {
            var rand = new Random();
            var str = "ABCDEFGHIJKLMNOPQRSTUVWXYZ01234567890";
            var str2 = "";
            for(var i = 0; i < 6; i++)
            {
                str2 += str[rand.Next(str.Length)];
            }
            return DateTime.Now.ToString("yyMMdd-HHmmss-") + str2;
        }

        private bool SaladValid(OrderItem item)
        {
            return item.ItemIngredients.Any(ii => ii.Ingredient.Category.categoryName == "Vegetable") && item.ItemIngredients.Any(ii => ii.Ingredient.Category.categoryName == "Dressing");
        }

        private bool ProteinBowlValid(OrderItem item)
        {
            return item.ItemIngredients.Any(ii => ii.Ingredient.Category.categoryName == "Protein") && item.ItemIngredients.Any(ii => ii.Ingredient.Category.categoryName == "Topping");
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (hasSubmitted) return;
            if(orders.Count > 0)
            {
                var res = MessageBox.Show("Are you sure? All data you have changed will be lost", "Confirmation", MessageBoxButtons.OKCancel);
                if (res == DialogResult.Cancel) {
                    e.Cancel = true;
                    return;
                }
            }
            mainW.Show();
        }

        private void onOrderItemCellClicked(object sender, DataGridViewCellEventArgs e)
        {
            if(e == null) return;
            updateTotal();
            Debug.WriteLine(orderItems.Columns[e.ColumnIndex].Index);
            if (orderItems.Columns[e.ColumnIndex].Index == 4 && GetSelected() != null)
            {
                orders.RemoveAt(e.RowIndex);
                RefreshOrders();
                RefreshIngredients();
                return;
            }
            ingredientsData = GetSelected().ItemIngredients.ToList();
            RefreshIngredients();
        }

        private ItemIngredient GetSelectedIng()
        {
            if(ingredients.SelectedCells.Count == 0) return null;
            return ingredients.SelectedCells[0].OwningRow.DataBoundItem as ItemIngredient;
        }

        private void onIngredientClicked(object sender, DataGridViewCellEventArgs e)
        {
            updateTotal();
            Debug.WriteLine(GetSelectedIng());
            if (ingredients.Columns[e.ColumnIndex].Index == 5 && GetSelectedIng() != null)
            {
                GetSelected().ItemIngredients.Remove(GetSelectedIng());
                ingredientsData = GetSelected().ItemIngredients.ToList();
                RefreshIngredients();
                RefreshOrders();
                return;
            }
        }

        private void updateTotal()
        {
            total.Text = $"{GetTotal():Rp#,##0;(Rp#,##0);Rp0}";
        }

        private void onOrderItemsDSChanged(object sender, EventArgs e)
        {
            updateTotal();
        }

        private void onIngredientsDSChanged(object sender, EventArgs e)
        {
            updateTotal();
        }

        private void onOrderItemsCellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            if(int.TryParse(e.Value.ToString(), out int value))
            {
                e.Value = value < 1 ? 1 : value;
            } else
            {
                e.Value = 1;
            }
            e.ParsingApplied = true;
        }

        private void onIngredientsCellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            if (int.TryParse(e.Value.ToString(), out int value))
            {
                e.Value = value < 1 ? 1 : value;
            }
            else
            {
                e.Value = 1;
            }
            e.ParsingApplied = true;
        }

        private void onCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if(e.ColumnIndex == 0)
            {
                e.Value = e.RowIndex + 1;
            }
        }

        private void onOrderItemsCellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            updateTotal();
        }

        private void onIngredientsCellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            updateTotal();
        }
    }
}
