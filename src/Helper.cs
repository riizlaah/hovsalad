using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PC_25
{
    public class Helper
    {

        public static void generateTableColumns(DataGridView table, string[] headers, string[] binders)
        {
            table.AutoGenerateColumns = false;
            for (var i = 0; i < headers.Length; i++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.Name = headers[i];
                col.HeaderText = headers[i];
                col.DataPropertyName = binders[i];
                col.ReadOnly = true;
                table.Columns.Add(col);
            }
        }
    }
}
