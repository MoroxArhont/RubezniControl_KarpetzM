namespace RubexControl_KarpetzM
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtImagePath = new System.Windows.Forms.TextBox();
            this.btnBrowseImage = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnAddTextToImage = new System.Windows.Forms.Button();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbCenter = new System.Windows.Forms.RadioButton();
            this.rbManualCoords = new System.Windows.Forms.RadioButton();
            this.CoordinatY = new System.Windows.Forms.Label();
            this.CoordX = new System.Windows.Forms.Label();
            this.txtY = new System.Windows.Forms.TextBox();
            this.txtX = new System.Windows.Forms.TextBox();
            this.btnFontColor = new System.Windows.Forms.Button();
            this.numFontSize = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbFont = new System.Windows.Forms.ComboBox();
            this.VvediteNadpis = new System.Windows.Forms.Label();
            this.txtText = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnProcessFolder = new System.Windows.Forms.Button();
            this.chkIncludeSubfolders = new System.Windows.Forms.CheckBox();
            this.txtFileExtension = new System.Windows.Forms.TextBox();
            this.btnBrowseFolder = new System.Windows.Forms.Button();
            this.txtFolderPath = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFontSize)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtImagePath
            // 
            this.txtImagePath.Location = new System.Drawing.Point(21, 19);
            this.txtImagePath.Name = "txtImagePath";
            this.txtImagePath.Size = new System.Drawing.Size(278, 25);
            this.txtImagePath.TabIndex = 0;
            // 
            // btnBrowseImage
            // 
            this.btnBrowseImage.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBrowseImage.Location = new System.Drawing.Point(305, 19);
            this.btnBrowseImage.Name = "btnBrowseImage";
            this.btnBrowseImage.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseImage.TabIndex = 1;
            this.btnBrowseImage.Text = "Обзор";
            this.btnBrowseImage.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnAddTextToImage);
            this.groupBox1.Controls.Add(this.pictureBox);
            this.groupBox1.Controls.Add(this.txtImagePath);
            this.groupBox1.Controls.Add(this.btnBrowseImage);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.ForeColor = System.Drawing.Color.Magenta;
            this.groupBox1.Location = new System.Drawing.Point(35, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(404, 299);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // btnAddTextToImage
            // 
            this.btnAddTextToImage.Location = new System.Drawing.Point(30, 254);
            this.btnAddTextToImage.Name = "btnAddTextToImage";
            this.btnAddTextToImage.Size = new System.Drawing.Size(131, 23);
            this.btnAddTextToImage.TabIndex = 3;
            this.btnAddTextToImage.Text = "Добавить текст";
            this.btnAddTextToImage.UseVisualStyleBackColor = true;
            // 
            // pictureBox
            // 
            this.pictureBox.Location = new System.Drawing.Point(21, 48);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(350, 200);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox.TabIndex = 2;
            this.pictureBox.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbCenter);
            this.groupBox2.Controls.Add(this.rbManualCoords);
            this.groupBox2.Controls.Add(this.CoordinatY);
            this.groupBox2.Controls.Add(this.CoordX);
            this.groupBox2.Controls.Add(this.txtY);
            this.groupBox2.Controls.Add(this.txtX);
            this.groupBox2.Controls.Add(this.btnFontColor);
            this.groupBox2.Controls.Add(this.numFontSize);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.cmbFont);
            this.groupBox2.Controls.Add(this.VvediteNadpis);
            this.groupBox2.Controls.Add(this.txtText);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.ForeColor = System.Drawing.Color.OrangeRed;
            this.groupBox2.Location = new System.Drawing.Point(466, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(297, 299);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            // 
            // rbCenter
            // 
            this.rbCenter.AutoSize = true;
            this.rbCenter.Location = new System.Drawing.Point(165, 249);
            this.rbCenter.Name = "rbCenter";
            this.rbCenter.Size = new System.Drawing.Size(99, 22);
            this.rbCenter.TabIndex = 11;
            this.rbCenter.TabStop = true;
            this.rbCenter.Text = "По центру";
            this.rbCenter.UseVisualStyleBackColor = true;
            // 
            // rbManualCoords
            // 
            this.rbManualCoords.AutoSize = true;
            this.rbManualCoords.Location = new System.Drawing.Point(26, 249);
            this.rbManualCoords.Name = "rbManualCoords";
            this.rbManualCoords.Size = new System.Drawing.Size(105, 22);
            this.rbManualCoords.TabIndex = 10;
            this.rbManualCoords.TabStop = true;
            this.rbManualCoords.Text = "Ручной ввод";
            this.rbManualCoords.UseVisualStyleBackColor = true;
            // 
            // CoordinatY
            // 
            this.CoordinatY.AutoSize = true;
            this.CoordinatY.Location = new System.Drawing.Point(24, 204);
            this.CoordinatY.Name = "CoordinatY";
            this.CoordinatY.Size = new System.Drawing.Size(22, 18);
            this.CoordinatY.TabIndex = 9;
            this.CoordinatY.Text = "Y:";
            // 
            // CoordX
            // 
            this.CoordX.AutoSize = true;
            this.CoordX.Location = new System.Drawing.Point(24, 173);
            this.CoordX.Name = "CoordX";
            this.CoordX.Size = new System.Drawing.Size(23, 18);
            this.CoordX.TabIndex = 8;
            this.CoordX.Text = "X:";
            // 
            // txtY
            // 
            this.txtY.Location = new System.Drawing.Point(53, 204);
            this.txtY.Name = "txtY";
            this.txtY.Size = new System.Drawing.Size(100, 25);
            this.txtY.TabIndex = 7;
            // 
            // txtX
            // 
            this.txtX.Location = new System.Drawing.Point(53, 170);
            this.txtX.Name = "txtX";
            this.txtX.Size = new System.Drawing.Size(100, 25);
            this.txtX.TabIndex = 6;
            // 
            // btnFontColor
            // 
            this.btnFontColor.Location = new System.Drawing.Point(27, 130);
            this.btnFontColor.Name = "btnFontColor";
            this.btnFontColor.Size = new System.Drawing.Size(120, 34);
            this.btnFontColor.TabIndex = 5;
            this.btnFontColor.Text = "Цвет шрифта";
            this.btnFontColor.UseVisualStyleBackColor = true;
            // 
            // numFontSize
            // 
            this.numFontSize.Location = new System.Drawing.Point(153, 99);
            this.numFontSize.Name = "numFontSize";
            this.numFontSize.Size = new System.Drawing.Size(120, 25);
            this.numFontSize.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(220, 18);
            this.label1.TabIndex = 3;
            this.label1.Text = "Выберите шрифт и его размер";
            // 
            // cmbFont
            // 
            this.cmbFont.FormattingEnabled = true;
            this.cmbFont.Location = new System.Drawing.Point(26, 98);
            this.cmbFont.Name = "cmbFont";
            this.cmbFont.Size = new System.Drawing.Size(121, 26);
            this.cmbFont.TabIndex = 2;
            // 
            // VvediteNadpis
            // 
            this.VvediteNadpis.AutoSize = true;
            this.VvediteNadpis.Location = new System.Drawing.Point(23, 26);
            this.VvediteNadpis.Name = "VvediteNadpis";
            this.VvediteNadpis.Size = new System.Drawing.Size(123, 18);
            this.VvediteNadpis.TabIndex = 1;
            this.VvediteNadpis.Text = "Введите надпись";
            // 
            // txtText
            // 
            this.txtText.Location = new System.Drawing.Point(26, 48);
            this.txtText.Name = "txtText";
            this.txtText.Size = new System.Drawing.Size(177, 25);
            this.txtText.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblStatus);
            this.groupBox3.Controls.Add(this.progressBar1);
            this.groupBox3.Controls.Add(this.btnProcessFolder);
            this.groupBox3.Controls.Add(this.chkIncludeSubfolders);
            this.groupBox3.Controls.Add(this.txtFileExtension);
            this.groupBox3.Controls.Add(this.btnBrowseFolder);
            this.groupBox3.Controls.Add(this.txtFolderPath);
            this.groupBox3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox3.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.ForeColor = System.Drawing.Color.Green;
            this.groupBox3.Location = new System.Drawing.Point(39, 317);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(724, 121);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(14, 95);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(64, 18);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.Text = "Статус";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(276, 90);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(100, 23);
            this.progressBar1.TabIndex = 5;
            // 
            // btnProcessFolder
            // 
            this.btnProcessFolder.Location = new System.Drawing.Point(6, 56);
            this.btnProcessFolder.Name = "btnProcessFolder";
            this.btnProcessFolder.Size = new System.Drawing.Size(249, 30);
            this.btnProcessFolder.TabIndex = 4;
            this.btnProcessFolder.Text = "Обработать все изображения";
            this.btnProcessFolder.UseVisualStyleBackColor = true;
            // 
            // chkIncludeSubfolders
            // 
            this.chkIncludeSubfolders.AutoSize = true;
            this.chkIncludeSubfolders.Location = new System.Drawing.Point(276, 56);
            this.chkIncludeSubfolders.Name = "chkIncludeSubfolders";
            this.chkIncludeSubfolders.Size = new System.Drawing.Size(233, 22);
            this.chkIncludeSubfolders.TabIndex = 3;
            this.chkIncludeSubfolders.Text = "Учитывать вложенные папки";
            this.chkIncludeSubfolders.UseVisualStyleBackColor = true;
            // 
            // txtFileExtension
            // 
            this.txtFileExtension.Location = new System.Drawing.Point(600, 23);
            this.txtFileExtension.Name = "txtFileExtension";
            this.txtFileExtension.Size = new System.Drawing.Size(100, 25);
            this.txtFileExtension.TabIndex = 2;
            // 
            // btnBrowseFolder
            // 
            this.btnBrowseFolder.Location = new System.Drawing.Point(373, 23);
            this.btnBrowseFolder.Name = "btnBrowseFolder";
            this.btnBrowseFolder.Size = new System.Drawing.Size(151, 27);
            this.btnBrowseFolder.TabIndex = 1;
            this.btnBrowseFolder.Text = "Выбрать папку";
            this.btnBrowseFolder.UseVisualStyleBackColor = true;
            // 
            // txtFolderPath
            // 
            this.txtFolderPath.Location = new System.Drawing.Point(6, 24);
            this.txtFolderPath.Name = "txtFolderPath";
            this.txtFolderPath.Size = new System.Drawing.Size(361, 25);
            this.txtFolderPath.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::RubexControl_KarpetzM.Properties.Resources.FonPrilozenia;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Добавление текста";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFontSize)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtImagePath;
        private System.Windows.Forms.Button btnBrowseImage;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnAddTextToImage;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbFont;
        private System.Windows.Forms.Label VvediteNadpis;
        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.Label CoordinatY;
        private System.Windows.Forms.Label CoordX;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.Button btnFontColor;
        private System.Windows.Forms.NumericUpDown numFontSize;
        private System.Windows.Forms.RadioButton rbCenter;
        private System.Windows.Forms.RadioButton rbManualCoords;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtFolderPath;
        private System.Windows.Forms.Button btnProcessFolder;
        private System.Windows.Forms.CheckBox chkIncludeSubfolders;
        private System.Windows.Forms.TextBox txtFileExtension;
        private System.Windows.Forms.Button btnBrowseFolder;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressBar1;
    }
}

