using System;
using System.IO;
using System.Xml.Serialization;

namespace OfflineStickyNotes
{
    internal static class NoteStore
    {
        private static readonly string DataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OfflineStickyNotes");

        private static readonly string DataFile = Path.Combine(DataDirectory, "notes.xml");

        public static NoteCollection Load()
        {
            if (!File.Exists(DataFile))
                return new NoteCollection();

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(NoteCollection));
                using (FileStream stream = new FileStream(DataFile, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    NoteCollection collection = serializer.Deserialize(stream) as NoteCollection;
                    if (collection == null || collection.Notes == null)
                        return new NoteCollection();

                    return collection;
                }
            }
            catch
            {
                // Preserve a damaged file for manual recovery instead of overwriting it.
                try
                {
                    string damagedFile = DataFile + ".damaged-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                    File.Move(DataFile, damagedFile);
                }
                catch
                {
                    // The app can still start with an empty collection.
                }

                return new NoteCollection();
            }
        }

        public static void Save(NoteCollection collection)
        {
            if (collection == null)
                throw new ArgumentNullException("collection");

            Directory.CreateDirectory(DataDirectory);
            string temporaryFile = DataFile + ".tmp";
            XmlSerializer serializer = new XmlSerializer(typeof(NoteCollection));

            using (FileStream stream = new FileStream(temporaryFile, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                serializer.Serialize(stream, collection);
            }

            if (File.Exists(DataFile))
            {
                try
                {
                    File.Replace(temporaryFile, DataFile, null);
                }
                catch
                {
                    File.Copy(temporaryFile, DataFile, true);
                    File.Delete(temporaryFile);
                }
            }
            else
            {
                File.Move(temporaryFile, DataFile);
            }
        }
    }
}
