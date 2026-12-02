using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FolderRename.Renaming;

namespace FolderRename
{
    /// <summary>
    /// Toplu değişimden önce eski ve yeni adları yan yana gösterir.
    /// Engelleyen bir sorun varsa listeler ve onay düğmesini kapatır.
    /// </summary>
    public sealed class PreviewDialog : Form
    {
        private const int ColumnWidth = 360;

        public PreviewDialog(IReadOnlyCollection<RenameOperation> operations, IReadOnlyCollection<string> errors)
        {
            Text = "Önizleme - " + operations.Count + " dosya";
            Size = new Size(800, 520);
            MinimumSize = new Size(500, 300);
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;

            var list = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
            };
            list.Columns.Add("Eski ad", ColumnWidth);
            list.Columns.Add("Yeni ad", ColumnWidth);

            list.BeginUpdate();
            foreach (var operation in operations)
            {
                var item = new ListViewItem(RenamePlanner.GetFileName(operation.Source));
                item.SubItems.Add(RenamePlanner.GetFileName(operation.Target));
                list.Items.Add(item);
            }
            list.EndUpdate();

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Padding = new Padding(6),
            };
            var cancel = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, AutoSize = true };
            var confirm = new Button
            {
                Text = "Adları değiştir",
                DialogResult = DialogResult.OK,
                AutoSize = true,
                Enabled = errors.Count == 0,
            };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(confirm);
            AcceptButton = confirm;
            CancelButton = cancel;

            Controls.Add(list);
            if (errors.Count > 0)
                Controls.Add(CreateErrorBox(errors));
            Controls.Add(buttons);
        }

        private static Control CreateErrorBox(IEnumerable<string> errors)
        {
            return new TextBox
            {
                Dock = DockStyle.Top,
                Height = 110,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                ForeColor = Color.DarkRed,
                Text = "Değişim yapılamaz, önce şunları düzeltin:\r\n" + string.Join("\r\n", errors),
            };
        }
    }
}
