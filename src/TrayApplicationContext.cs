using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace OfflineStickyNotes
{
    internal sealed class TrayApplicationContext : ApplicationContext
    {
        private readonly NoteCollection _collection;
        private readonly List<NoteForm> _forms;
        private readonly NotifyIcon _trayIcon;
        private readonly ContextMenuStrip _trayMenu;
        private bool _saveErrorShown;
        private bool _exiting;

        public TrayApplicationContext()
        {
            _collection = NoteStore.Load();
            _forms = new List<NoteForm>();

            if (_collection.Notes == null)
                _collection.Notes = new List<NoteData>();

            _trayMenu = new ContextMenuStrip();
            ToolStripMenuItem newItem = new ToolStripMenuItem("New note");
            newItem.Click += delegate { CreateNote(); };
            _trayMenu.Items.Add(newItem);

            ToolStripMenuItem showItem = new ToolStripMenuItem("Show all notes");
            showItem.Click += delegate { ShowAllNotes(); };
            _trayMenu.Items.Add(showItem);

            ToolStripMenuItem hideItem = new ToolStripMenuItem("Hide all notes");
            hideItem.Click += delegate { HideAllNotes(); };
            _trayMenu.Items.Add(hideItem);

            _trayMenu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += delegate { ExitApplication(); };
            _trayMenu.Items.Add(exitItem);

            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = SystemIcons.Application;
            _trayIcon.Text = "Offline Sticky Notes";
            _trayIcon.ContextMenuStrip = _trayMenu;
            _trayIcon.Visible = true;
            _trayIcon.DoubleClick += delegate { ShowAllNotes(); };

            int i;
            for (i = 0; i < _collection.Notes.Count; i++)
            {
                if (_collection.Notes[i] == null)
                    _collection.Notes.RemoveAt(i--);
                else
                    ShowNote(_collection.Notes[i]);
            }

            if (_collection.Notes.Count == 0)
                CreateNote();
        }

        private void CreateNote()
        {
            NoteData data = new NoteData();
            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            int offset = (_collection.Notes.Count % 7) * 24;
            data.X = Math.Max(area.Left + 8, area.Right - data.Width - 30 - offset);
            data.Y = Math.Max(area.Top + 8, area.Top + 60 + offset);
            _collection.Notes.Add(data);
            ShowNote(data);
            SaveCollection();
        }

        private void ShowNote(NoteData data)
        {
            NoteForm form = new NoteForm(data);
            form.NoteChanged += NoteChanged;
            form.NewNoteRequested += NewNoteRequested;
            form.HideRequested += HideNoteRequested;
            form.DeleteRequested += DeleteNoteRequested;
            _forms.Add(form);
            form.Show();
        }

        private void NoteChanged(object sender, EventArgs e)
        {
            SaveCollection();
        }

        private void NewNoteRequested(object sender, EventArgs e)
        {
            CreateNote();
        }

        private void HideNoteRequested(object sender, EventArgs e)
        {
            NoteForm form = sender as NoteForm;
            if (form != null)
                form.Hide();
        }

        private void DeleteNoteRequested(object sender, EventArgs e)
        {
            NoteForm form = sender as NoteForm;
            if (form == null)
                return;

            DialogResult result = MessageBox.Show(
                "Delete this note permanently?",
                "Delete note",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            _collection.Notes.Remove(form.Data);
            _forms.Remove(form);
            form.Dispose();
            SaveCollection();

        }

        private void ShowAllNotes()
        {
            if (_forms.Count == 0 && _collection.Notes.Count == 0)
            {
                CreateNote();
                return;
            }

            int i;
            for (i = 0; i < _forms.Count; i++)
            {
                if (_forms[i].IsDisposed)
                    continue;
                _forms[i].Show();
                _forms[i].BringToFront();
            }
        }

        private void HideAllNotes()
        {
            int i;
            for (i = 0; i < _forms.Count; i++)
                _forms[i].Hide();
        }

        private void SaveCollection()
        {
            try
            {
                NoteStore.Save(_collection);
                _saveErrorShown = false;
            }
            catch (Exception ex)
            {
                if (!_saveErrorShown)
                {
                    _saveErrorShown = true;
                    _trayIcon.ShowBalloonTip(
                        5000,
                        "Offline Sticky Notes",
                        "Could not save notes locally: " + ex.Message,
                        ToolTipIcon.Warning);
                }
            }
        }

        private void ExitApplication()
        {
            if (_exiting)
                return;

            _exiting = true;
            SaveCollection();
            _trayIcon.Visible = false;

            int i;
            for (i = _forms.Count - 1; i >= 0; i--)
                _forms[i].Dispose();
            _forms.Clear();

            _trayIcon.Dispose();
            _trayMenu.Dispose();
            ExitThread();
        }
    }
}
