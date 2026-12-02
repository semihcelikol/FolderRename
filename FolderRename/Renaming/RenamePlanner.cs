using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FolderRename.Renaming
{
    /// <summary>
    /// Yeni adları diske dokunmadan hesaplar ve uygulanabilir olup olmadıklarını denetler.
    /// </summary>
    public static class RenamePlanner
    {
        private static readonly char[] InvalidFileNameChars = Path.GetInvalidFileNameChars();

        // Path.GetFileName/GetDirectoryName geçersiz karakterde hata fırlattığı için yollar burada elle bölünür;
        // kullanıcının yazdığı hatalı ad böylece çökme yerine anlaşılır bir doğrulama mesajına dönüşür.
        private static readonly char[] DirectorySeparators = { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };

        private static readonly HashSet<string> ReservedNames = new HashSet<string>(
            new[] { "CON", "PRN", "AUX", "NUL" }
                .Concat(Enumerable.Range(1, 9).Select(i => "COM" + i))
                .Concat(Enumerable.Range(1, 9).Select(i => "LPT" + i)),
            StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Dosyaları sırayla dolaşıp her birine <paramref name="startNumber"/>'dan başlayan numarayla
        /// <paramref name="rule"/>'u uygular. Yeni dosya, eskisiyle aynı klasörde kalır.
        /// </summary>
        public static List<RenameOperation> Build(IEnumerable<string> files, int startNumber, NameRule rule)
        {
            return files
                .Select((file, index) => new RenameOperation(
                    file,
                    GetDirectory(file) + rule(GetFileName(file), startNumber + index)))
                .Where(operation => !operation.IsUnchanged)
                .ToList();
        }

        /// <summary>
        /// Kullanıcının yazdığı yeni ad klasör içermiyorsa dosya kendi klasöründe kalır.
        /// </summary>
        public static string ResolveTarget(string source, string newPath)
        {
            return newPath.IndexOfAny(DirectorySeparators) >= 0 ? newPath : GetDirectory(source) + newPath;
        }

        public static string GetFileName(string path)
        {
            return path.Substring(path.LastIndexOfAny(DirectorySeparators) + 1);
        }

        /// <summary>Sondaki ayraç dahil klasör yolu; klasör yoksa boş metin.</summary>
        private static string GetDirectory(string path)
        {
            return path.Substring(0, path.LastIndexOfAny(DirectorySeparators) + 1);
        }

        /// <summary>
        /// İşlemlerden herhangi biri dosya kaybına ya da yarım kalmış bir değişime yol açacaksa
        /// nedenlerini döner. Boş liste, işlemlerin güvenle uygulanabileceği anlamına gelir.
        /// </summary>
        public static List<string> Validate(IReadOnlyCollection<RenameOperation> operations)
        {
            var errors = new List<string>();
            var sources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var targets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var operation in operations)
            {
                if (!sources.Add(operation.Source))
                    errors.Add("Aynı dosya listede birden fazla kez var: " + operation.Source);

                if (!File.Exists(operation.Source))
                    errors.Add("Dosya bulunamadı: " + operation.Source);

                string nameError = GetFileNameError(GetFileName(operation.Target));
                if (nameError != null)
                    errors.Add(nameError + ": " + operation.Target);

                if (!targets.Add(operation.Target))
                    errors.Add("Birden fazla dosya aynı ada çıkıyor: " + operation.Target);
            }

            if (errors.Count > 0)
                return errors;

            foreach (var operation in operations)
            {
                string targetDirectory = GetDirectory(operation.Target);
                if (!Directory.Exists(targetDirectory))
                    errors.Add("Hedef klasör yok: " + targetDirectory);

                // Hedefte duran dosya bu işlemde başka bir ada taşınıyorsa sorun yoktur; değilse üzerine yazılırdı.
                bool targetOccupied = File.Exists(operation.Target) || Directory.Exists(operation.Target);
                if (targetOccupied && !sources.Contains(operation.Target))
                    errors.Add("Bu adda bir dosya zaten var: " + operation.Target);
            }

            return errors;
        }

        private static string GetFileNameError(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "Dosya adı boş olamaz";

            if (fileName.IndexOfAny(InvalidFileNameChars) >= 0)
                return "Dosya adında geçersiz karakter var";

            if (fileName.EndsWith(" ", StringComparison.Ordinal) || fileName.EndsWith(".", StringComparison.Ordinal))
                return "Dosya adı boşluk veya nokta ile bitemez";

            if (ReservedNames.Contains(fileName.Split('.')[0]))
                return "Windows bu dosya adını kullanmaya izin vermez";

            return null;
        }
    }
}
