using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartBookNavigator
{
    public class BookCard : Panel
    {
        private readonly Color _accentColor = Color.FromArgb(0, 122, 204);
        private readonly Color _panelColor = Color.FromArgb(45, 45, 48);

        public BookCard(Book book, Action<Book> onShowDescription)
        {
            this.Size = new Size(240, 180);
            this.BackColor = _panelColor;
            this.Margin = new Padding(10);

            Label title = new Label
            {
                Text = book.Title,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = _accentColor,
                Location = new Point(10, 15),
                Size = new Size(220, 45)
            };

            Label author = new Label
            {
                Text = book.Author,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.LightGray,
                Location = new Point(10, 60),
                AutoSize = true
            };

            Label info = new Label
            {
                Text = $"⭐ {book.Rating}  |  {book.AgeLabel}  |  {book.Genre}",
                ForeColor = Color.DarkGray,
                Location = new Point(10, 90),
                AutoSize = true
            };

            Button btnDesc = new Button
            {
                Text = "Аннотация",
                Location = new Point(10, 130),
                Size = new Size(220, 30),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.WhiteSmoke,
                BackColor = Color.FromArgb(60, 60, 60),
                Cursor = Cursors.Hand
            };
            btnDesc.FlatAppearance.BorderSize = 0;
            btnDesc.Click += (s, e) => onShowDescription?.Invoke(book);

            this.Controls.AddRange(new Control[] { title, author, info, btnDesc });
        }
    }
}
