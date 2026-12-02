using System.Windows.Forms;

namespace FolderRename
{
    internal static class MessageHelper
    {
        private const string InfoCaption = "Bilgi";
        private const string ErrorCaption = "Hata";

        public static void ShowInfo(string message, string caption = InfoCaption)
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
