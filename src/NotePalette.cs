using System.Drawing;

namespace OfflineStickyNotes
{
    internal sealed class NoteColor
    {
        public string Name;
        public Color Body;
        public Color Header;
        public Color Text;

        public NoteColor(string name, Color body, Color header, Color text)
        {
            Name = name;
            Body = body;
            Header = header;
            Text = text;
        }
    }

    internal static class NotePalette
    {
        private static readonly NoteColor[] Colors = new NoteColor[]
        {
            new NoteColor("Yellow", Color.FromArgb(255, 247, 190), Color.FromArgb(246, 222, 130), Color.FromArgb(65, 57, 34)),
            new NoteColor("Pink", Color.FromArgb(255, 225, 233), Color.FromArgb(246, 190, 207), Color.FromArgb(75, 43, 55)),
            new NoteColor("Blue", Color.FromArgb(222, 241, 255), Color.FromArgb(180, 218, 246), Color.FromArgb(39, 57, 73)),
            new NoteColor("Green", Color.FromArgb(225, 245, 218), Color.FromArgb(190, 224, 175), Color.FromArgb(44, 66, 39)),
            new NoteColor("Lavender", Color.FromArgb(239, 230, 255), Color.FromArgb(210, 192, 242), Color.FromArgb(57, 48, 73))
        };

        public static NoteColor Get(string name)
        {
            int i;
            for (i = 0; i < Colors.Length; i++)
            {
                if (string.Equals(Colors[i].Name, name, System.StringComparison.OrdinalIgnoreCase))
                    return Colors[i];
            }
            return Colors[0];
        }

        public static NoteColor[] GetAll()
        {
            return (NoteColor[])Colors.Clone();
        }
    }
}
