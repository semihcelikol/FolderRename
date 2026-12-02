using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FolderRename.Renaming
{
    /// <summary>
    /// Denetlenmiş işlemleri "ya hepsi ya hiçbiri" mantığıyla uygular.
    /// </summary>
    public static class RenameExecutor
    {
        private const string TemporaryFilePrefix = "~FolderRename_";
        private const string TemporaryFileExtension = ".tmp";

        /// <summary>
        /// Dosyalar önce geçici adlara, sonra hedef adlarına taşınır. Böylece birbirinin adını alan
        /// dosyalar (1→2, 2→1 gibi) ve yalnızca harf büyüklüğü değişen adlar sorunsuz değişir.
        /// Herhangi bir adım başarısız olursa tüm dosyalar eski adlarına döndürülür ve hata fırlatılır.
        /// </summary>
        public static void Execute(IReadOnlyList<RenameOperation> operations)
        {
            var temporaryPaths = operations.Select(operation => CreateTemporaryPath(operation.Source)).ToList();
            int movedToTemporary = 0;
            int movedToTarget = 0;

            try
            {
                for (; movedToTemporary < operations.Count; movedToTemporary++)
                    File.Move(operations[movedToTemporary].Source, temporaryPaths[movedToTemporary]);

                for (; movedToTarget < operations.Count; movedToTarget++)
                    File.Move(temporaryPaths[movedToTarget], operations[movedToTarget].Target);
            }
            catch (Exception ex)
            {
                string rollbackError = Rollback(operations, temporaryPaths, movedToTemporary, movedToTarget);
                string message = rollbackError == null
                    ? "Değişim yarıda kesildi, tüm dosyalar eski adlarına döndürüldü.\n\n" + ex.Message
                    : "Değişim yarıda kesildi ve bazı dosyalar eski adlarına döndürülemedi.\n\n"
                      + ex.Message + "\n\n" + rollbackError;
                throw new IOException(message, ex);
            }
        }

        private static string Rollback(
            IReadOnlyList<RenameOperation> operations,
            IReadOnlyList<string> temporaryPaths,
            int movedToTemporary,
            int movedToTarget)
        {
            var failures = new List<string>();

            // Hedefe ulaşan dosyalar önce geçici adlarına alınır ki eski adlar boşalsın.
            for (int i = movedToTarget - 1; i >= 0; i--)
                TryMove(operations[i].Target, temporaryPaths[i], failures);

            for (int i = movedToTemporary - 1; i >= 0; i--)
                TryMove(temporaryPaths[i], operations[i].Source, failures);

            return failures.Count == 0 ? null : string.Join("\n", failures);
        }

        private static void TryMove(string from, string to, ICollection<string> failures)
        {
            try
            {
                File.Move(from, to);
            }
            catch (Exception ex)
            {
                failures.Add(from + " → " + to + ": " + ex.Message);
            }
        }

        private static string CreateTemporaryPath(string source)
        {
            string fileName = TemporaryFilePrefix + Guid.NewGuid().ToString("N") + TemporaryFileExtension;
            return Path.Combine(Path.GetDirectoryName(source), fileName);
        }
    }
}
