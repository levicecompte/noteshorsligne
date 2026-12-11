using System;
using System.Drawing;
using System.Windows.Forms;

namespace OfflineStickyNotes
{
    internal sealed class NoteForm : Form
    {
        private readonly NoteData _data;
        private readonly Panel _header;
        private readonly Panel _body;
        private readonly Panel _footer;
        private readonly TextBox _editor;
        private readonly Label _caption;
        private readonly Label _saveStatus;
        private readonly Label _resizeGrip;
        private readonly Button _newButton;
        private readonly Button _colorButton;
        private readonly Button _pinButton;
        private readonly Button _hideButton;
        private readonly ContextMenuStrip _noteMenu;
        private readonly ContextMenuStrip _colorMenu;
        private readonly ToolStripMenuItem _pinMenuItem;
        private readonly Timer _saveTimer;
        private readonly ToolTip _toolTip;
        private bool _dragging;
        private Point _dragStart;
        private Point _formStart;
        private bool _resizing;
        private Point _resizeStart;
        private Size _sizeStart;

        public event EventHandler NoteChanged;
        public event EventHandler NewNoteRequested;
        public event EventHandler HideRequested;
        public event EventHandler DeleteRequested;

        public NoteData Data
        {
            get { return _data; }
        }

        public NoteForm(NoteData data)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            _data = data;
            Text = "Sticky Note";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            MinimumSize = new Size(230, 175);
            Size = new Size(Math.Max(230, data.Width), Math.Max(175, data.Height));
            Location = new Point(data.X, data.Y);
            TopMost = data.AlwaysOnTop;
            BackColor = NotePalette.Get(data.ColorName).Body;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            DoubleBuffered = true;

            _header = new Panel();
            _header.Dock = DockStyle.Top;
            _header.Height = 40;
            _header.Padding = new Padding(12, 0, 0, 0);
            _header.MouseDown += HeaderMouseDown;
            _header.MouseMove += HeaderMouseMove;
            _header.MouseUp += HeaderMouseUp;

            _caption = new Label();
            _caption.Text = "STICKY NOTE";
            _caption.AutoSize = true;
            _caption.Location = new Point(12, 13);
            _caption.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            _caption.ForeColor = Color.FromArgb(79, 68, 43);
            _caption.MouseDown += HeaderMouseDown;
            _caption.MouseMove += HeaderMouseMove;
            _caption.MouseUp += HeaderMouseUp;

            _toolTip = new ToolTip();

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Right;
            buttons.Width = 132;
            buttons.Height = 40;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.WrapContents = false;
            buttons.Padding = new Padding(0);
            buttons.Margin = new Padding(0);

            _hideButton = CreateHeaderButton("\u2014", "Hide this note");
            _pinButton = CreateHeaderButton("\u25C6", "Toggle always on top");
            _colorButton = CreateHeaderButton("\u25CF", "Change note color");
            _newButton = CreateHeaderButton("+", "Create a new note");

            buttons.Controls.Add(_hideButton);
            buttons.Controls.Add(_pinButton);
            buttons.Controls.Add(_colorButton);
            buttons.Controls.Add(_newButton);

            _header.Controls.Add(_caption);
            _header.Controls.Add(buttons);

            _body = new Panel();
            _body.Dock = DockStyle.Fill;
            _body.Padding = new Padding(14, 10, 12, 4);

            _editor = new TextBox();
            _editor.Multiline = true;
            _editor.AcceptsReturn = true;
            _editor.AcceptsTab = true;
            _editor.WordWrap = true;
            _editor.ScrollBars = ScrollBars.Vertical;
            _editor.BorderStyle = BorderStyle.None;
            _editor.Dock = DockStyle.Fill;
            _editor.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            _editor.Text = data.Text ?? string.Empty;
            _editor.TextChanged += EditorTextChanged;
            _body.Controls.Add(_editor);

            _footer = new Panel();
            _footer.Dock = DockStyle.Bottom;
            _footer.Height = 27;

            _saveStatus = new Label();
            _saveStatus.Text = "SAVED LOCALLY";
            _saveStatus.AutoSize = true;
            _saveStatus.Location = new Point(14, 7);
            _saveStatus.Font = new Font("Segoe UI", 7F, FontStyle.Bold, GraphicsUnit.Point);
            _saveStatus.ForeColor = Color.FromArgb(115, 105, 82);

            _resizeGrip = new Label();
            _resizeGrip.Text = "\u25E2";
            _resizeGrip.AutoSize = false;
            _resizeGrip.TextAlign = ContentAlignment.MiddleCenter;
            _resizeGrip.Size = new Size(22, 23);
            _resizeGrip.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _resizeGrip.Location = new Point(Width - 23, 2);
            _resizeGrip.Font = new Font("Segoe UI Symbol", 10F, FontStyle.Regular, GraphicsUnit.Point);
            _resizeGrip.ForeColor = Color.FromArgb(120, 110, 88);
            _resizeGrip.Cursor = Cursors.SizeNWSE;
            _resizeGrip.MouseDown += ResizeGripMouseDown;
            _resizeGrip.MouseMove += ResizeGripMouseMove;
            _resizeGrip.MouseUp += ResizeGripMouseUp;

            _footer.Controls.Add(_saveStatus);
            _footer.Controls.Add(_resizeGrip);

            Controls.Add(_body);
            Controls.Add(_footer);
            Controls.Add(_header);

            _saveTimer = new Timer();
            _saveTimer.Interval = 450;
            _saveTimer.Tick += SaveTimerTick;

            _noteMenu = new ContextMenuStrip();
            ToolStripMenuItem newMenuItem = new ToolStripMenuItem("New note");
            newMenuItem.Click += delegate { RaiseEvent(NewNoteRequested); };
            _noteMenu.Items.Add(newMenuItem);
            _noteMenu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem colorMenuItem = new ToolStripMenuItem("Note color");
            AddColorItems(colorMenuItem.DropDownItems);
            _noteMenu.Items.Add(colorMenuItem);
            _pinMenuItem = new ToolStripMenuItem("Always on top");
            _pinMenuItem.CheckOnClick = true;
            _pinMenuItem.Checked = data.AlwaysOnTop;
            _pinMenuItem.Click += delegate { SetPinned(_pinMenuItem.Checked); };
            _noteMenu.Items.Add(_pinMenuItem);
            _noteMenu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem deleteMenuItem = new ToolStripMenuItem("Delete note");
            deleteMenuItem.Click += delegate { RaiseEvent(DeleteRequested); };
            _noteMenu.Items.Add(deleteMenuItem);
            _noteMenu.Opening += delegate { _pinMenuItem.Checked = _data.AlwaysOnTop; };

            _colorMenu = new ContextMenuStrip();
            AddColorItems(_colorMenu.Items);

            ContextMenuStrip = _noteMenu;
            _header.ContextMenuStrip = _noteMenu;
            _editor.ContextMenuStrip = _noteMenu;
            _footer.ContextMenuStrip = _noteMenu;

            _newButton.Click += delegate { RaiseEvent(NewNoteRequested); };
            _colorButton.Click += delegate { _colorMenu.Show(_colorButton, 0, _colorButton.Height); };
            _pinButton.Click += delegate { SetPinned(!_data.AlwaysOnTop); };
            _hideButton.Click += delegate { RaiseEvent(HideRequested); };

            ApplyPalette();
            UpdatePinButton();
            Move += FormGeometryChanged;
            Resize += FormGeometryChanged;
        }

        private Button CreateHeaderButton(string text, string tooltipText)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = 33;
            button.Height = 40;
            button.Margin = new Padding(0);
            button.Padding = new Padding(0);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            button.Cursor = Cursors.Hand;
            button.TabStop = false;
            _toolTip.SetToolTip(button, tooltipText);
            return button;
        }

        private void AddColorItems(ToolStripItemCollection items)
        {
            NoteColor[] colors = NotePalette.GetAll();
            int i;
            for (i = 0; i < colors.Length; i++)
            {
                NoteColor color = colors[i];
                ToolStripMenuItem item = new ToolStripMenuItem(color.Name);
                item.Tag = color.Name;
                item.Click += ColorMenuItemClick;
                items.Add(item);
            }
        }

        private void ColorMenuItemClick(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item != null && item.Tag != null)
                SetColor(item.Tag.ToString());
        }

        private void SetColor(string colorName)
        {
            _data.ColorName = colorName;
            ApplyPalette();
            ScheduleSave();
        }

        private void ApplyPalette()
        {
            NoteColor color = NotePalette.Get(_data.ColorName);
            BackColor = color.Body;
            _body.BackColor = color.Body;
            _editor.BackColor = color.Body;
            _editor.ForeColor = color.Text;
            _header.BackColor = color.Header;
            _footer.BackColor = color.Body;

            Color buttonColor = color.Header;
            _newButton.BackColor = buttonColor;
            _colorButton.BackColor = buttonColor;
            _pinButton.BackColor = buttonColor;
            _hideButton.BackColor = buttonColor;
            _newButton.ForeColor = color.Text;
            _colorButton.ForeColor = color.Text;
            _pinButton.ForeColor = color.Text;
            _hideButton.ForeColor = color.Text;
            _caption.ForeColor = color.Text;
            _saveStatus.ForeColor = Color.FromArgb(110, color.Text.R, color.Text.G, color.Text.B);
            _resizeGrip.ForeColor = Color.FromArgb(145, color.Text.R, color.Text.G, color.Text.B);
        }

        private void SetPinned(bool pinned)
        {
            _data.AlwaysOnTop = pinned;
            TopMost = pinned;
            UpdatePinButton();
            ScheduleSave();
        }

        private void UpdatePinButton()
        {
            _pinButton.Text = _data.AlwaysOnTop ? "\u25C6" : "\u25C7";
            _pinButton.ForeColor = _data.AlwaysOnTop ? Color.FromArgb(42, 42, 42) : NotePalette.Get(_data.ColorName).Text;
            _pinMenuItem.Checked = _data.AlwaysOnTop;
        }

        private void EditorTextChanged(object sender, EventArgs e)
        {
            _data.Text = _editor.Text;
            _saveStatus.Text = "UNSAVED CHANGES";
            ScheduleSave();
        }

        private void FormGeometryChanged(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                _data.X = Left;
                _data.Y = Top;
                _data.Width = Width;
                _data.Height = Height;
                ScheduleSave();
            }
        }

        private void ScheduleSave()
        {
            _saveTimer.Stop();
            _saveTimer.Start();
        }

        private void SaveTimerTick(object sender, EventArgs e)
        {
            _saveTimer.Stop();
            _data.Text = _editor.Text;
            _data.X = Left;
            _data.Y = Top;
            _data.Width = Width;
            _data.Height = Height;
            _saveStatus.Text = "SAVED LOCALLY";
            RaiseEvent(NoteChanged);
        }

        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private void HeaderMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragging = true;
                _dragStart = Cursor.Position;
                _formStart = Location;
            }
        }

        private void HeaderMouseMove(object sender, MouseEventArgs e)
        {
            if (_dragging && (Control.MouseButtons & MouseButtons.Left) == MouseButtons.Left)
            {
                Point current = Cursor.Position;
                Location = new Point(_formStart.X + current.X - _dragStart.X,
                                     _formStart.Y + current.Y - _dragStart.Y);
            }
        }

        private void HeaderMouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }

        private void ResizeGripMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _resizing = true;
                _resizeStart = Cursor.Position;
                _sizeStart = Size;
            }
        }

        private void ResizeGripMouseMove(object sender, MouseEventArgs e)
        {
            if (_resizing && (Control.MouseButtons & MouseButtons.Left) == MouseButtons.Left)
            {
                Point current = Cursor.Position;
                int width = _sizeStart.Width + current.X - _resizeStart.X;
                int height = _sizeStart.Height + current.Y - _resizeStart.Y;
                Width = Math.Max(MinimumSize.Width, width);
                Height = Math.Max(MinimumSize.Height, height);
            }
        }

        private void ResizeGripMouseUp(object sender, MouseEventArgs e)
        {
            _resizing = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                RaiseEvent(HideRequested);
                return;
            }
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_saveTimer != null)
                {
                    _saveTimer.Stop();
                    _saveTimer.Dispose();
                }
                if (_noteMenu != null)
                    _noteMenu.Dispose();
                if (_toolTip != null)
                    _toolTip.Dispose();
                if (_colorMenu != null)
                    _colorMenu.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
