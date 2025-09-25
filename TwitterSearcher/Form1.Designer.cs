namespace TwitterSearcher
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
			System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem("");
			this.buttonStart = new System.Windows.Forms.Button();
			this.buttonEnd = new System.Windows.Forms.Button();
			this.buttonCopy = new System.Windows.Forms.Button();
			this.listView1 = new System.Windows.Forms.ListView();
			this.buttonAutoCopy = new System.Windows.Forms.Button();
			this.buttonStop = new System.Windows.Forms.Button();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.SuspendLayout();
			// 
			// buttonStart
			// 
			this.buttonStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(18)))), ((int)(((byte)(23)))));
			this.buttonStart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.buttonStart.Font = new System.Drawing.Font("メイリオ", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
			this.buttonStart.ForeColor = System.Drawing.Color.White;
			this.buttonStart.Location = new System.Drawing.Point(9, 10);
			this.buttonStart.Margin = new System.Windows.Forms.Padding(0);
			this.buttonStart.Name = "buttonStart";
			this.buttonStart.Size = new System.Drawing.Size(50, 31);
			this.buttonStart.TabIndex = 6;
			this.buttonStart.Text = "開始";
			this.buttonStart.UseVisualStyleBackColor = false;
			this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
			// 
			// buttonEnd
			// 
			this.buttonEnd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(18)))), ((int)(((byte)(23)))));
			this.buttonEnd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.buttonEnd.Font = new System.Drawing.Font("メイリオ", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
			this.buttonEnd.ForeColor = System.Drawing.Color.White;
			this.buttonEnd.Location = new System.Drawing.Point(124, 10);
			this.buttonEnd.Margin = new System.Windows.Forms.Padding(0);
			this.buttonEnd.Name = "buttonEnd";
			this.buttonEnd.Size = new System.Drawing.Size(50, 31);
			this.buttonEnd.TabIndex = 8;
			this.buttonEnd.Text = "終了";
			this.buttonEnd.UseVisualStyleBackColor = false;
			this.buttonEnd.Click += new System.EventHandler(this.ButtonEnd_Click);
			// 
			// buttonCopy
			// 
			this.buttonCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(18)))), ((int)(((byte)(23)))));
			this.buttonCopy.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.buttonCopy.Font = new System.Drawing.Font("メイリオ", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
			this.buttonCopy.ForeColor = System.Drawing.Color.White;
			this.buttonCopy.Location = new System.Drawing.Point(94, 95);
			this.buttonCopy.Margin = new System.Windows.Forms.Padding(0);
			this.buttonCopy.Name = "buttonCopy";
			this.buttonCopy.Size = new System.Drawing.Size(80, 62);
			this.buttonCopy.TabIndex = 9;
			this.buttonCopy.Text = "IDコピー";
			this.buttonCopy.UseVisualStyleBackColor = false;
			this.buttonCopy.Click += new System.EventHandler(this.buttonCopy_Click);
			// 
			// listView1
			// 
			this.listView1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(18)))), ((int)(((byte)(23)))));
			this.listView1.Font = new System.Drawing.Font("メイリオ", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
			this.listView1.ForeColor = System.Drawing.Color.White;
			this.listView1.FullRowSelect = true;
			this.listView1.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
			this.listView1.HideSelection = false;
			this.listView1.HoverSelection = true;
			this.listView1.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem3});
			this.listView1.Location = new System.Drawing.Point(9, 95);
			this.listView1.MultiSelect = false;
			this.listView1.Name = "listView1";
			this.listView1.Scrollable = false;
			this.listView1.Size = new System.Drawing.Size(80, 134);
			this.listView1.TabIndex = 10;
			this.listView1.TabStop = false;
			this.listView1.UseCompatibleStateImageBehavior = false;
			this.listView1.View = System.Windows.Forms.View.Details;
			// 
			// buttonAutoCopy
			// 
			this.buttonAutoCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(18)))), ((int)(((byte)(23)))));
			this.buttonAutoCopy.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.buttonAutoCopy.Font = new System.Drawing.Font("メイリオ", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
			this.buttonAutoCopy.ForeColor = System.Drawing.Color.White;
			this.buttonAutoCopy.Location = new System.Drawing.Point(94, 167);
			this.buttonAutoCopy.Margin = new System.Windows.Forms.Padding(0);
			this.buttonAutoCopy.Name = "buttonAutoCopy";
			this.buttonAutoCopy.Size = new System.Drawing.Size(80, 62);
			this.buttonAutoCopy.TabIndex = 11;
			this.buttonAutoCopy.Text = "自動コピー";
			this.buttonAutoCopy.UseVisualStyleBackColor = false;
			this.buttonAutoCopy.Click += new System.EventHandler(this.ButtonAutoCopy);
			// 
			// buttonStop
			// 
			this.buttonStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(18)))), ((int)(((byte)(23)))));
			this.buttonStop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.buttonStop.Font = new System.Drawing.Font("メイリオ", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
			this.buttonStop.ForeColor = System.Drawing.Color.White;
			this.buttonStop.Location = new System.Drawing.Point(66, 10);
			this.buttonStop.Margin = new System.Windows.Forms.Padding(0);
			this.buttonStop.Name = "buttonStop";
			this.buttonStop.Size = new System.Drawing.Size(50, 31);
			this.buttonStop.TabIndex = 12;
			this.buttonStop.Text = "停止";
			this.buttonStop.UseVisualStyleBackColor = false;
			this.buttonStop.Click += new System.EventHandler(this.buttonStop_Click);
			// 
			// comboBox1
			// 
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new System.Drawing.Point(9, 56);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(162, 20);
			this.comboBox1.TabIndex = 13;
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(18)))), ((int)(((byte)(23)))));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.ClientSize = new System.Drawing.Size(183, 246);
			this.Controls.Add(this.comboBox1);
			this.Controls.Add(this.buttonStop);
			this.Controls.Add(this.buttonAutoCopy);
			this.Controls.Add(this.listView1);
			this.Controls.Add(this.buttonCopy);
			this.Controls.Add(this.buttonEnd);
			this.Controls.Add(this.buttonStart);
			this.ForeColor = System.Drawing.SystemColors.Control;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.MaximumSize = new System.Drawing.Size(183, 246);
			this.MinimumSize = new System.Drawing.Size(183, 246);
			this.Name = "Form1";
			this.Text = "Form1";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
			this.Load += new System.EventHandler(this.Form1_Load);
			this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
			this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseMove);
			this.ResumeLayout(false);

        }

        #endregion
		private System.Windows.Forms.Button buttonStart;
		private System.Windows.Forms.Button buttonEnd;
		private System.Windows.Forms.Button buttonCopy;
		private System.Windows.Forms.ListView listView1;
		private System.Windows.Forms.Button buttonAutoCopy;
		private System.Windows.Forms.Button buttonStop;
		private System.Windows.Forms.ComboBox comboBox1;
	}
}

