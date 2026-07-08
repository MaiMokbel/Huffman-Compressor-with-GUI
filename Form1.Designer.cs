
namespace lilly_mai_gui
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this._AddFile = new System.Windows.Forms.Button();
            this._RemoveFile = new System.Windows.Forms.Button();
            this._Compress = new System.Windows.Forms.Button();
            this._Decompress = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.StatusLabel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // _AddFile
            // 
            this._AddFile.Image = global::lilly_mai_gui.Properties.Resources.magic__1010_x_629_px_;
            this._AddFile.Location = new System.Drawing.Point(35, 152);
            this._AddFile.Name = "_AddFile";
            this._AddFile.Size = new System.Drawing.Size(153, 37);
            this._AddFile.TabIndex = 1;
            this._AddFile.Text = "Add File";
            this._AddFile.UseVisualStyleBackColor = true;
            this._AddFile.Click += new System.EventHandler(this.btnAddFile_Click);
            // 
            // _RemoveFile
            // 
            this._RemoveFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this._RemoveFile.Image = global::lilly_mai_gui.Properties.Resources.magic__1010_x_629_px_;
            this._RemoveFile.Location = new System.Drawing.Point(35, 195);
            this._RemoveFile.Name = "_RemoveFile";
            this._RemoveFile.Size = new System.Drawing.Size(153, 37);
            this._RemoveFile.TabIndex = 2;
            this._RemoveFile.Text = "Remove File";
            this._RemoveFile.UseVisualStyleBackColor = false;
            this._RemoveFile.Click += new System.EventHandler(this.btnRemoveFile_Click);
            // 
            // _Compress
            // 
            this._Compress.Image = global::lilly_mai_gui.Properties.Resources.magic__1010_x_629_px_;
            this._Compress.Location = new System.Drawing.Point(35, 238);
            this._Compress.Name = "_Compress";
            this._Compress.Size = new System.Drawing.Size(153, 37);
            this._Compress.TabIndex = 3;
            this._Compress.Text = "Compress";
            this._Compress.UseVisualStyleBackColor = true;
            this._Compress.Click += new System.EventHandler(this.btnCompress_Click);
            // 
            // _Decompress
            // 
            this._Decompress.Image = global::lilly_mai_gui.Properties.Resources.magic__1010_x_629_px_;
            this._Decompress.Location = new System.Drawing.Point(35, 356);
            this._Decompress.Name = "_Decompress";
            this._Decompress.Size = new System.Drawing.Size(153, 37);
            this._Decompress.TabIndex = 4;
            this._Decompress.Text = "Decompress";
            this._Decompress.UseVisualStyleBackColor = true;
            this._Decompress.Click += new System.EventHandler(this.btnDecompress_Click);
            // 
            // listView1
            // 
            this.listView1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(87)))), ((int)(((byte)(184)))));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.StatusLabel});
            this.listView1.ForeColor = System.Drawing.Color.White;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(208, 143);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(519, 250);
            this.listView1.TabIndex = 5;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "File Name";
            this.columnHeader1.Width = 121;
            // 
            // StatusLabel
            // 
            this.StatusLabel.Text = "Status";
            this.StatusLabel.Width = 104;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(87)))), ((int)(((byte)(184)))));
            this.numericUpDown1.Location = new System.Drawing.Point(35, 324);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            -159383552,
            46653770,
            5421,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(153, 26);
            this.numericUpDown1.TabIndex = 6;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // button1
            // 
            this.button1.Image = global::lilly_mai_gui.Properties.Resources.magic__1010_x_629_px_;
            this.button1.Location = new System.Drawing.Point(35, 281);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(153, 37);
            this.button1.TabIndex = 9;
            this.button1.Text = "Buffer Size (Bytes)";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::lilly_mai_gui.Properties.Resources.Final_bytesquoosh_background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(972, 744);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this._Decompress);
            this.Controls.Add(this._Compress);
            this.Controls.Add(this._RemoveFile);
            this.Controls.Add(this._AddFile);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Byte Squoosh";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button _AddFile;
        private System.Windows.Forms.Button _RemoveFile;
        private System.Windows.Forms.Button _Compress;
        private System.Windows.Forms.Button _Decompress;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader StatusLabel;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button button1;
    }
}

