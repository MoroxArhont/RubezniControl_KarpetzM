using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RubexControl_KarpetzM  // ← ИМЕННО ТАК КАК В PROGRAM.CS
{
    public partial class Form1 : Form
    {
        private string currentImagePath = "";
        private Color selectedFontColor = Color.Red;

        public Form1()
        {
            InitializeComponent();

            MakeGroupBoxTransparent(groupBox1);
            MakeGroupBoxTransparent(groupBox2);
            MakeGroupBoxTransparent(groupBox3);

            LoadFonts();
            SetupEventHandlers();
        }
        private void MakeGroupBoxTransparent(GroupBox groupBox)
        {
            groupBox.BackColor = Color.Transparent;
            groupBox.Paint += (sender, e) =>
            {
                GroupBox gb = sender as GroupBox;
                if (gb != null)
                {
                    e.Graphics.DrawString(gb.Text, gb.Font,
                        new SolidBrush(gb.ForeColor), 6, 0);

                    Rectangle rect = new Rectangle(0, gb.Font.Height / 2,
                        gb.Width - 1, gb.Height - gb.Font.Height / 2 - 1);
                    e.Graphics.DrawRectangle(new Pen(gb.ForeColor), rect);
                }
            };
        }

        private void LoadFonts()
        {
            foreach (FontFamily font in FontFamily.Families)
            {
                cmbFont.Items.Add(font.Name);
            }
            if (cmbFont.Items.Count > 0)
                cmbFont.SelectedIndex = 0;
        }

        private void SetupEventHandlers()
        {
            btnBrowseImage.Click += BtnBrowseImage_Click;
            btnAddTextToImage.Click += BtnAddTextToImage_Click;
            btnBrowseFolder.Click += BtnBrowseFolder_Click;
            btnProcessFolder.Click += BtnProcessFolder_Click;
            btnFontColor.Click += BtnFontColor_Click;
            rbManualCoords.CheckedChanged += RbCoords_CheckedChanged;
            rbCenter.CheckedChanged += RbCoords_CheckedChanged;
            numFontSize.Value = 20;
        }

        private void RbCoords_CheckedChanged(object sender, EventArgs e)
        {
            bool manual = rbManualCoords.Checked;
            txtX.Enabled = manual;
            txtY.Enabled = manual;
        }

        private void BtnBrowseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentImagePath = ofd.FileName;
                    txtImagePath.Text = currentImagePath;
                    LoadPreview(currentImagePath);
                }
            }
        }

        private void LoadPreview(string path)
        {
            try
            {
                using (var tempImage = Image.FromFile(path))
                {
                    pictureBox.Image = new Bitmap(tempImage, new Size(300, 250));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void BtnAddTextToImage_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentImagePath) || !File.Exists(currentImagePath))
            {
                MessageBox.Show("Выберите изображение");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtText.Text))
            {
                MessageBox.Show("Введите текст надписи");
                return;
            }

            try
            {
                string outputPath = Path.Combine(Path.GetDirectoryName(currentImagePath),
                    "with_text_" + Path.GetFileName(currentImagePath));
                AddTextToImage(currentImagePath, outputPath, txtText.Text);
                MessageBox.Show($"Готово!\nСохранено: {outputPath}");
                LoadPreview(outputPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void AddTextToImage(string inputPath, string outputPath, string text)
        {
            using (Image img = Image.FromFile(inputPath))
            using (Graphics g = Graphics.FromImage(img))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                string fontName = cmbFont.SelectedItem != null ? cmbFont.SelectedItem.ToString() : "Arial";
                float fontSize = (float)numFontSize.Value;
                using (Font font = new Font(fontName, fontSize, FontStyle.Regular, GraphicsUnit.Pixel))
                {
                    SizeF textSize = g.MeasureString(text, font);
                    PointF position;

                    if (rbCenter.Checked)
                    {
                        position = new PointF((img.Width - textSize.Width) / 2,
                                               (img.Height - textSize.Height) / 2);
                    }
                    else
                    {
                        float x = 0;
                        float y = 0;
                        float.TryParse(txtX.Text, out x);
                        float.TryParse(txtY.Text, out y);
                        position = new PointF(x, y);
                    }

                    using (SolidBrush brush = new SolidBrush(selectedFontColor))
                    {
                        g.DrawString(text, font, brush, position);
                    }
                }

                string ext = Path.GetExtension(outputPath).ToLower();
                ImageFormat format = ImageFormat.Jpeg;
                if (ext == ".png")
                    format = ImageFormat.Png;
                else if (ext == ".bmp")
                    format = ImageFormat.Bmp;
                else if (ext == ".gif")
                    format = ImageFormat.Gif;
                else
                    format = ImageFormat.Jpeg;

                img.Save(outputPath, format);
            }
        }

        private void BtnBrowseFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtFolderPath.Text = fbd.SelectedPath;
                }
            }
        }

        private void BtnProcessFolder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFolderPath.Text) || !Directory.Exists(txtFolderPath.Text))
            {
                MessageBox.Show("Выберите папку");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtText.Text))
            {
                MessageBox.Show("Введите текст надписи");
                return;
            }

            string extension = txtFileExtension.Text.Trim();
            if (string.IsNullOrEmpty(extension))
            {
                extension = "*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            }

            List<string> files = GetImageFiles(txtFolderPath.Text, extension, chkIncludeSubfolders.Checked);
            if (files.Count == 0)
            {
                MessageBox.Show("Изображения не найдены");
                return;
            }

            progressBar1.Maximum = files.Count;
            progressBar1.Value = 0;
            lblStatus.Text = $"Обработка 0 из {files.Count}...";
            int success = 0;

            foreach (string file in files)
            {
                try
                {
                    string outputDir = Path.Combine(Path.GetDirectoryName(file), "processed");
                    if (!Directory.Exists(outputDir))
                        Directory.CreateDirectory(outputDir);

                    string outputPath = Path.Combine(outputDir, Path.GetFileName(file));
                    AddTextToImage(file, outputPath, txtText.Text);
                    success++;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка {file}: {ex.Message}");
                }
                progressBar1.Value++;
                lblStatus.Text = $"Обработано {progressBar1.Value} из {files.Count}";
                Application.DoEvents();
            }

            lblStatus.Text = $"Готово! Успешно: {success} из {files.Count}";
            MessageBox.Show($"Пакетная обработка завершена!\nУспешно: {success}\nОшибок: {files.Count - success}");
            progressBar1.Value = 0;
        }

        private List<string> GetImageFiles(string folder, string extension, bool includeSubfolders)
        {
            var searchOption = includeSubfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

            string[] patterns;
            if (string.IsNullOrEmpty(extension))
            {
                patterns = new string[] { "*.jpg", "*.jpeg", "*.png", "*.bmp", "*.gif" };
            }
            else
            {
                patterns = extension.Split(';');
            }

            List<string> files = new List<string>();
            foreach (string pattern in patterns)
            {
                string trimmedPattern = pattern.Trim();
                if (!string.IsNullOrEmpty(trimmedPattern))
                {
                    files.AddRange(Directory.GetFiles(folder, trimmedPattern, searchOption));
                }
            }

            return files.Distinct().ToList();
        }

        private void BtnFontColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = selectedFontColor;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    selectedFontColor = cd.Color;
                    btnFontColor.BackColor = selectedFontColor;
                }
            }
        }
    }
}