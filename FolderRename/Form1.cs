using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FolderRename.Renaming;

namespace FolderRename
{
    public partial class Form1 : Form
    {
        private const string HelpCaption = "Nedir ?";
        private const string SuccessMessage = "Dosya isimleri başarılı bir şekilde değiştirildi.";
        private const string WebSiteUrl = "http://semihcelikol.com";
        private const string ContactMail = "mailto:semihcelikol@outlook.com";

        private readonly Dictionary<CheckBox, Panel> modePanels;

        /// <summary>Geri alınabilecek son değişim; henüz değişim yapılmadıysa null.</summary>
        private List<RenameOperation> lastOperations;

        public Form1()
        {
            InitializeComponent();

            modePanels = new Dictionary<CheckBox, Panel>
            {
                { checkBoxManuel, panelManuel },
                { checkBoxManuel2, panelManuel2 },
                { checkBoxAutoChange1, panelAuto1 },
                { checkBoxAutoChange2, panelAuto2 },
                { checkBoxAutoChange3, panelAuto3 },
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            checkBoxManuel.Checked = true;
            UpdateModePanels();
        }

        #region Mod seçimi

        private void modeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            UpdateModePanels();
        }

        /// <summary>
        /// Bir mod seçiliyken diğer modların panelleri kapatılır; böylece aynı anda tek mod seçilebilir.
        /// </summary>
        private void UpdateModePanels()
        {
            CheckBox selected = modePanels.Keys.FirstOrDefault(checkBox => checkBox.Checked);

            foreach (var pair in modePanels)
                pair.Value.Enabled = selected == null || pair.Key == selected;
        }

        #endregion

        #region Dosya listesi

        private void btnFileSelect_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog(this) == DialogResult.OK)
                AddToFileList(openFileDialog1.FileNames);
        }

        /// <summary>Listede zaten olan dosyalar ikinci kez eklenmez.</summary>
        private void AddToFileList(IEnumerable<string> paths)
        {
            var existing = new HashSet<string>(listBoxFirstFile.Items.Cast<string>(), StringComparer.OrdinalIgnoreCase);

            listBoxFirstFile.BeginUpdate();
            foreach (string path in paths.Where(existing.Add))
                listBoxFirstFile.Items.Add(path);
            listBoxFirstFile.EndUpdate();
        }

        private void listBoxFirstFile_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxFirstFile.SelectedIndex == -1)
                return;

            lblWarning.Visible = false;

            string path = (string)listBoxFirstFile.SelectedItem;
            txtManuel.Text = Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
            txtManuelExtension.Text = Path.GetExtension(path);
        }

        private void listBoxFirstFile_KeyDown(object sender, KeyEventArgs e)
        {
            bool isRemoveKey = e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back;
            if (isRemoveKey && listBoxFirstFile.SelectedIndex != -1)
                listBoxFirstFile.Items.RemoveAt(listBoxFirstFile.SelectedIndex);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            listBoxFirstFile.Items.Clear();
            listBoxChangeFile.Items.Clear();
            txtManuel.Clear();
            txtManuelExtension.Clear();
            txtManuel2.Clear();
            txtManuelExtension2.Clear();
            cbAutoChange1.Text = string.Empty;
            cbAutoChange2.Text = string.Empty;
            cbAutoChange3.Text = string.Empty;
            cbManuel2Change.Text = string.Empty;
        }

        #endregion

        #region Ad değiştirme

        private void btnChange_Click(object sender, EventArgs e)
        {
            try
            {
                if (checkBoxManuel.Checked)
                    RenameSelectedFile();
                else if (checkBoxManuel2.Checked)
                    RenameAllFiles(RenameRules.Template(txtManuel2.Text, txtManuelExtension2.Text), cbManuel2Change);
                else if (checkBoxAutoChange1.Checked)
                    RenameAllFiles(RenameRules.AddPrefix, cbAutoChange1);
                else if (checkBoxAutoChange2.Checked)
                    RenameAllFiles(RenameRules.AddSuffix, cbAutoChange2);
                else if (checkBoxAutoChange3.Checked)
                    RenameAllFiles(RenameRules.NumberOnly, cbAutoChange3);
                else
                    MessageHelper.ShowError("Önce bir değişim türü seçin.");
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.Message);
            }
        }

        /// <summary>
        /// Manuel değişim: listede seçili tek dosyayı yazılan ada çevirir ve sıradaki dosyayı seçer.
        /// Tek tek hızlı ilerlemek için önizleme açılmaz; yine de aynı doğrulamadan geçer.
        /// </summary>
        private void RenameSelectedFile()
        {
            int selectedIndex = listBoxFirstFile.SelectedIndex;
            if (selectedIndex == -1)
            {
                lblWarning.Text = "SEÇİM YAPMADINIZ";
                lblWarning.Visible = true;
                return;
            }

            string source = (string)listBoxFirstFile.SelectedItem;
            var operation = new RenameOperation(
                source, RenamePlanner.ResolveTarget(source, txtManuel.Text + txtManuelExtension.Text));

            if (operation.IsUnchanged)
            {
                MessageHelper.ShowError("Yeni ad eskisiyle aynı.");
                return;
            }

            var operations = new List<RenameOperation> { operation };
            List<string> errors = RenamePlanner.Validate(operations);
            if (errors.Count > 0)
            {
                MessageHelper.ShowError(string.Join("\n", errors));
                return;
            }

            Apply(operations);

            listBoxFirstFile.Items.RemoveAt(selectedIndex);
            if (listBoxFirstFile.Items.Count > 0)
            {
                listBoxFirstFile.SelectedIndex = Math.Min(selectedIndex, listBoxFirstFile.Items.Count - 1);
            }
            else
            {
                txtManuel.Clear();
                txtManuelExtension.Clear();
            }
        }

        /// <summary>
        /// Toplu değişim: listedeki tüm dosyalara kuralı uygular, önizlemede onaylanırsa değiştirir.
        /// </summary>
        private void RenameAllFiles(NameRule rule, ComboBox startNumberBox)
        {
            if (listBoxFirstFile.Items.Count == 0)
            {
                MessageHelper.ShowError("Önce adını değiştirmek istediğiniz dosyaları seçin.");
                return;
            }

            int startNumber;
            if (!int.TryParse(startNumberBox.Text, NumberStyles.None, CultureInfo.InvariantCulture, out startNumber))
            {
                MessageHelper.ShowError("Başlangıç sayısı 0 veya daha büyük bir tam sayı olmalı.");
                return;
            }

            List<RenameOperation> operations = RenamePlanner.Build(listBoxFirstFile.Items.Cast<string>(), startNumber, rule);
            if (operations.Count == 0)
            {
                MessageHelper.ShowInfo("Seçilen kurala göre adı değişecek dosya yok.");
                return;
            }

            using (var preview = new PreviewDialog(operations, RenamePlanner.Validate(operations)))
            {
                if (preview.ShowDialog(this) != DialogResult.OK)
                    return;
            }

            Apply(operations);

            listBoxFirstFile.Items.Clear();
            startNumberBox.Text = string.Empty;
            MessageHelper.ShowInfo(SuccessMessage);
        }

        /// <summary>
        /// Denetlenmiş işlemleri uygular ve geri alınabilmeleri için saklar.
        /// Hata olursa dosyalar eski adlarına döndürülmüş olarak istisna yukarı iletilir.
        /// </summary>
        private void Apply(List<RenameOperation> operations)
        {
            RenameExecutor.Execute(operations);

            lastOperations = operations;
            btnUndo.Enabled = true;

            listBoxChangeFile.BeginUpdate();
            foreach (var operation in operations)
                listBoxChangeFile.Items.Add(operation.Target);
            listBoxChangeFile.EndUpdate();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            List<RenameOperation> reverse = lastOperations.Select(operation => operation.Reverse()).ToList();

            List<string> errors = RenamePlanner.Validate(reverse);
            if (errors.Count > 0)
            {
                MessageHelper.ShowError("Son işlem geri alınamıyor:\n" + string.Join("\n", errors));
                return;
            }

            try
            {
                RenameExecutor.Execute(reverse);
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.Message);
                return;
            }

            listBoxChangeFile.BeginUpdate();
            foreach (var operation in lastOperations)
                listBoxChangeFile.Items.Remove(operation.Target);
            listBoxChangeFile.EndUpdate();
            AddToFileList(lastOperations.Select(operation => operation.Source));

            lastOperations = null;
            btnUndo.Enabled = false;
            MessageHelper.ShowInfo("Son işlem geri alındı.");
        }

        #endregion

        #region Yardım ve menü

        private void btnManuelInfo_Click(object sender, EventArgs e)
        {
            MessageHelper.ShowInfo("Örneğin Dosya ismi: AA, Ayraç: _ ve Başlangıç sayısı: 1 ise AA_1, AA_2.. şeklinde ilerleyerek tüm isimleri değiştirir.", HelpCaption);
        }

        private void btnInformatin1_Click(object sender, EventArgs e)
        {
            MessageHelper.ShowInfo("Seçtiğiniz dosyaların başına, seçtiğiniz sayıdan başlayarak sıralı sayı ekler.\n\nÖrneğin 1'i seçtiniz ve 10 dosyanız var: 1dosya, 2dosya, 3dosya... 10dosya.", HelpCaption);
        }

        private void btnInformatin2_Click(object sender, EventArgs e)
        {
            MessageHelper.ShowInfo("Seçtiğiniz dosyaların sonuna (uzantıdan önce), seçtiğiniz sayıdan başlayarak sıralı sayı ekler.\n\nÖrneğin 1'i seçtiniz ve 10 dosyanız var: dosya1, dosya2, dosya3... dosya10.", HelpCaption);
        }

        private void btnInformatin3_Click(object sender, EventArgs e)
        {
            MessageHelper.ShowInfo("Seçilen dosyaların mevcut adını siler, uzantıyı koruyarak seçtiğiniz sayıdan başlayan sıralı sayı yazar.\n\nÖrneğin 1'i seçtiniz ve 10 dosyanız var: 1, 2, 3... 10.", HelpCaption);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageHelper.ShowInfo("Ücretsiz dosya isimlerini değiştirme programıdır.\nVersion 05\nsemihcelikol.com", "HAKKINDA");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabelWebUrl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(WebSiteUrl);
        }

        private void outlookLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(ContactMail);
        }

        #endregion
    }
}
