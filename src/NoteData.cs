using System.Collections.Generic;
using System.Xml.Serialization;

namespace OfflineStickyNotes
{
    [XmlRoot("StickyNotes")]
    public class NoteCollection
    {
        [XmlElement("Note")]
        public List<NoteData> Notes { get; set; }

        public NoteCollection()
        {
            Notes = new List<NoteData>();
        }
    }

    public class NoteData
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public string ColorName { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public bool AlwaysOnTop { get; set; }

        public NoteData()
        {
            Id = System.Guid.NewGuid().ToString("N");
            Text = string.Empty;
            ColorName = "Yellow";
            X = 120;
            Y = 120;
            Width = 320;
            Height = 290;
            AlwaysOnTop = true;
        }
    }
}
