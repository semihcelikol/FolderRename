using System.IO;

namespace FolderRename.Renaming
{
    /// <summary>
    /// Uzantısıyla birlikte dosya adını ve sıra numarasını alıp yeni dosya adını üretir.
    /// </summary>
    public delegate string NameRule(string fileName, int number);

    /// <summary>
    /// Toplu değişim modlarının ad üretme kuralları. Uzantı her kuralda korunur.
    /// </summary>
    public static class RenameRules
    {
        /// <summary>dosya.jpg → 1dosya.jpg</summary>
        public static string AddPrefix(string fileName, int number)
        {
            return number + fileName;
        }

        /// <summary>dosya.jpg → dosya1.jpg</summary>
        public static string AddSuffix(string fileName, int number)
        {
            return Path.GetFileNameWithoutExtension(fileName) + number + Path.GetExtension(fileName);
        }

        /// <summary>dosya.jpg → 1.jpg</summary>
        public static string NumberOnly(string fileName, int number)
        {
            return number + Path.GetExtension(fileName);
        }

        /// <summary>dosya.jpg → AA_1.jpg (taban ad "AA", ayraç "_")</summary>
        public static NameRule Template(string baseName, string separator)
        {
            return (fileName, number) => baseName + separator + number + Path.GetExtension(fileName);
        }
    }
}
