using LibraryApp.EF_CORE;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    public partial class Form1 : Form
    {
        private readonly LibraryDB _context = new LibraryDB();

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
            btnAddGenre.Click += btnAddGenre_Click;
            btnRemoveGenre.Click += btnRemoveGenre_Click;
            btnAddAuth.Click += btnAddAuth_Click;
            btnRemoveAuth.Click += btnRemoveAuth_Click;
            btnAddBook.Click += btnAddBook_Click;
            btnRemoveBook.Click += btnRemoveBook_Click;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadGenres();
            LoadAuthors();
            LoadBooks();
        }

        private void LoadBooks()
        {
            var books = _context.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .OrderBy(b => b.Title)
                .ToList();

            listBoxBook.DataSource = null;
            listBoxBook.DataSource = books;
            listBoxBook.HorizontalScrollbar = true;

            using var g = listBoxBook.CreateGraphics();
            int maxWidth = books.Count > 0
                ? books.Max(b => (int)Math.Ceiling(g.MeasureString(b.ToString(), listBoxBook.Font).Width)) + 20
                : 0;

            listBoxBook.HorizontalExtent = Math.Max(maxWidth, listBoxBook.ClientSize.Width);
        }

        private void LoadAuthors()
        {
            var authors = _context.Authors
                .AsNoTracking()
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .ToList();

            listBoxAuthor.DataSource = null;
            listBoxAuthor.DataSource = authors;

            comboBoxAuthors.DataSource = null;
            comboBoxAuthors.DataSource = authors
                .Select(a => new { a.Id, FullName = $"{a.FirstName} {a.LastName}" })
                .ToList();
            comboBoxAuthors.DisplayMember = "FullName";
            comboBoxAuthors.ValueMember = "Id";
        }

        private void LoadGenres()
        {
            var genres = _context.Genres
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .ToList();

            listBoxGenre.DataSource = null;
            listBoxGenre.DataSource = genres;
            listBoxGenre.DisplayMember = "Name";

            comboBoxGenres.DataSource = null;
            comboBoxGenres.DataSource = genres;
            comboBoxGenres.DisplayMember = "Name";
            comboBoxGenres.ValueMember = "Id";
        }

        private void btnAddGenre_Click(object? sender, EventArgs e)
        {
            string genreName = textBoxGenre.Text.Trim();
            if (string.IsNullOrWhiteSpace(genreName))
            {
                MessageBox.Show("Введіть назву жанру.", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool exists = _context.Genres.Any(g => g.Name == genreName);
            if (exists)
            {
                MessageBox.Show("Такий жанр уже існує.", "Дублікат", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _context.Genres.Add(new Genre { Name = genreName });
            _context.SaveChanges();
            textBoxGenre.Clear();
            LoadGenres();
            MessageBox.Show("Жанр додано.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRemoveGenre_Click(object? sender, EventArgs e)
        {
            if (listBoxGenre.SelectedItem is not Genre selectedGenre)
            {
                MessageBox.Show("Оберіть жанр для видалення.", "Помилка вибору", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var genre = _context.Genres.Find(selectedGenre.Id);
            if (genre == null)
            {
                MessageBox.Show("Обраний жанр не знайдено.", "Не знайдено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadGenres();
                return;
            }

            try
            {
                _context.Genres.Remove(genre);
                _context.SaveChanges();
                LoadGenres();
                MessageBox.Show("Жанр видалено.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DbUpdateException)
            {
                _context.Entry(genre).State = EntityState.Unchanged;
                MessageBox.Show("Неможливо видалити жанр, до якого прив'язані книги.", "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddAuth_Click(object? sender, EventArgs e)
        {
            string firstname = textBoxFirstname.Text.Trim();
            string lastname = textBoxLastname.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstname) || string.IsNullOrWhiteSpace(lastname))
            {
                MessageBox.Show("Введіть ім'я та прізвище автора.", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtBirth.Text.Trim(), out int birthYear) || birthYear < 1000 || birthYear > DateTime.Now.Year)
            {
                MessageBox.Show($"Введіть коректний рік народження (1000–{DateTime.Now.Year}).", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool exists = _context.Authors.Any(a => a.FirstName == firstname && a.LastName == lastname && a.BirthYear == birthYear);
            if (exists)
            {
                MessageBox.Show("Такий автор уже існує.", "Дублікат", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _context.Authors.Add(new Author
            {
                FirstName = firstname,
                LastName = lastname,
                BirthYear = birthYear
            });
            _context.SaveChanges();

            textBoxFirstname.Clear();
            textBoxLastname.Clear();
            txtBirth.Clear();
            LoadAuthors();
            MessageBox.Show("Автора додано.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRemoveAuth_Click(object? sender, EventArgs e)
        {
            if (listBoxAuthor.SelectedItem is not Author selectedAuthor)
            {
                MessageBox.Show("Оберіть автора для видалення.", "Помилка вибору", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var author = _context.Authors.Find(selectedAuthor.Id);
            if (author == null)
            {
                MessageBox.Show("Обраного автора не знайдено.", "Не знайдено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadAuthors();
                return;
            }

            try
            {
                _context.Authors.Remove(author);
                _context.SaveChanges();
                LoadAuthors();
                MessageBox.Show("Автора видалено.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DbUpdateException)
            {
                _context.Entry(author).State = EntityState.Unchanged;
                MessageBox.Show("Неможливо видалити автора, до якого прив'язані книги.", "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddBook_Click(object? sender, EventArgs e)
        {
            string title = textBoxTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введіть назву книги.", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxPublish.Text.Trim(), out int pubYear) || pubYear < 1000 || pubYear > DateTime.Now.Year)
            {
                MessageBox.Show($"Введіть коректний рік видання (1000–{DateTime.Now.Year}).", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxPages.Text.Trim(), out int pages) || pages <= 0)
            {
                MessageBox.Show("Введіть коректну кількість сторінок (більше 0).", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string isbn = textBoxIsbn.Text.Trim();
            if (string.IsNullOrWhiteSpace(isbn))
            {
                MessageBox.Show("Введіть ISBN книги.", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isbn.Length > 20)
            {
                MessageBox.Show("ISBN не може перевищувати 20 символів.", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_context.Books.Any(b => b.ISBN == isbn))
            {
                MessageBox.Show("Книга з таким ISBN уже існує.", "Дублікат ISBN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxAuthors.SelectedValue is not int authorId || comboBoxGenres.SelectedValue is not int genreId)
            {
                MessageBox.Show("Оберіть автора та жанр.", "Помилка вибору", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _context.Books.Add(new Book
                {
                    Title = title,
                    PublishYear = pubYear,
                    Pages = pages,
                    ISBN = isbn,
                    AuthorId = authorId,
                    GenreId = genreId,
                    IsAvailable = checkBoxAvailable.Checked
                });
                _context.SaveChanges();

                textBoxTitle.Clear();
                textBoxPublish.Clear();
                textBoxPages.Clear();
                textBoxIsbn.Clear();
                checkBoxAvailable.Checked = true;

                LoadBooks();
                MessageBox.Show("Книгу додано.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("Не вдалося зберегти книгу. Перевірте унікальність ISBN та коректність даних.", "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRemoveBook_Click(object? sender, EventArgs e)
        {
            if (listBoxBook.SelectedItem is not Book selectedBook)
            {
                MessageBox.Show("Оберіть книгу для видалення.", "Помилка вибору", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var book = _context.Books.Find(selectedBook.Id);
            if (book == null)
            {
                MessageBox.Show("Обрану книгу не знайдено.", "Не знайдено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadBooks();
                return;
            }

            try
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
                LoadBooks();
                MessageBox.Show("Книгу видалено.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DbUpdateException)
            {
                _context.Entry(book).State = EntityState.Unchanged;
                MessageBox.Show("Помилка під час видалення книги.", "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}