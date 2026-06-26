using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HovSalad
{
    internal class Helper
    {
        public static void GenTableCols(DataGridView table, string[] headers, string[] bindings)
        {
            table.AutoGenerateColumns = false;
            table.RowHeadersVisible = false;
            for (var i = 0; i < headers.Length; i++)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    HeaderText = headers[i],
                    Name = headers[i],
                    DataPropertyName = bindings[i],
                    ReadOnly = true
                };
                table.Columns.Add(col);
            }
        }

        public static void LockWindow(Form window)
        {
            window.MaximizeBox = false;
            window.MinimizeBox = false;
            window.MaximumSize = window.Size;
            window.MinimumSize = window.Size;
        }

        public static string RandStr(int len)
        {
            var chars = "01234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var str = "";
            var rand = new Random();
            for(var i = 0; i < len; i++)
            {
                str += chars[rand.Next(chars.Length - 1)];
            }
            return str;
        }
    }
}
