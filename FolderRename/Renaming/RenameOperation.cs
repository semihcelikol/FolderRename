using System;

namespace FolderRename.Renaming
{
    /// <summary>
    /// Tek bir dosyanın eski tam yolundan yeni tam yoluna taşınmasını tanımlar.
    /// </summary>
    public sealed class RenameOperation
    {
        public RenameOperation(string source, string target)
        {
            Source = source;
            Target = target;
        }

        public string Source { get; }

        public string Target { get; }

        /// <summary>
        /// Yeni ad eskisiyle birebir aynıysa dosyaya dokunmaya gerek yoktur.
        /// Yalnızca büyük/küçük harf farkı olan adlar değişiklik sayılır.
        /// </summary>
        public bool IsUnchanged => string.Equals(Source, Target, StringComparison.Ordinal);

        public RenameOperation Reverse() => new RenameOperation(Target, Source);
    }
}
