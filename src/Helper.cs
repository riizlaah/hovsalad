using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HovSalad2
{
    public class Helper
    {
        public static void GenerateTableColumns(DataGridView table, string[] headers, string[] bindings)
        {
            table.AutoGenerateColumns = false;
            for (var i = 0; i < headers.Length; i++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.HeaderText = headers[i];
                col.Name = headers[i];
                col.DataPropertyName = bindings[i];
                col.ReadOnly = true;
                table.Columns.Add(col);
            }
        }

        public static void SetupWindow(Form window)
        {
            window.MaximumSize = window.Size;
            window.MinimumSize = window.Size;
            window.MinimizeBox = false;
            window.MaximizeBox = false;
        }

        public static string GenerateOrderCode(int lastLength = 6)
        {
            var rand = new Random();
            var letters = "1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var str = "";
            for(var i = 0; i < 6; i++)
            {
                str += letters[rand.Next(letters.Length)];
            }
            return DateTime.Now.ToString("yyMMdd-HHmmss-") + str;
        }
    }
}
