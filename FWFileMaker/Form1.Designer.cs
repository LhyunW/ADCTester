namespace FileUpdateTest
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnOpenFile = new System.Windows.Forms.Button();
            this.lbFolderPath = new System.Windows.Forms.Label();
            this.btnMake = new System.Windows.Forms.Button();
            this.lbFileSize = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbMakeResult = new System.Windows.Forms.Label();
            this.cbFileType = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbCRCbyBytes = new System.Windows.Forms.Label();
            this.lbCRCbyStream = new System.Windows.Forms.Label();
            this.btnOpenImgFile = new System.Windows.Forms.Button();
            this.lbAddDestFilePath = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbAddBootLoaderRes = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbPadSize = new System.Windows.Forms.TextBox();
            this.btnAddBootLoader = new System.Windows.Forms.Button();
            this.btnOpenBootLoader = new System.Windows.Forms.Button();
            this.lbBootLoaderPath = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOpenFile
            // 
            this.btnOpenFile.Location = new System.Drawing.Point(6, 19);
            this.btnOpenFile.Name = "btnOpenFile";
            this.btnOpenFile.Size = new System.Drawing.Size(96, 23);
            this.btnOpenFile.TabIndex = 0;
            this.btnOpenFile.Text = "Open File";
            this.btnOpenFile.UseVisualStyleBackColor = true;
            this.btnOpenFile.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // lbFolderPath
            // 
            this.lbFolderPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbFolderPath.AutoEllipsis = true;
            this.lbFolderPath.Location = new System.Drawing.Point(108, 24);
            this.lbFolderPath.Name = "lbFolderPath";
            this.lbFolderPath.Size = new System.Drawing.Size(299, 52);
            this.lbFolderPath.TabIndex = 1;
            this.lbFolderPath.Text = "--";
            // 
            // btnMake
            // 
            this.btnMake.Enabled = false;
            this.btnMake.Location = new System.Drawing.Point(5, 133);
            this.btnMake.Name = "btnMake";
            this.btnMake.Size = new System.Drawing.Size(75, 23);
            this.btnMake.TabIndex = 2;
            this.btnMake.Text = "Make";
            this.btnMake.UseVisualStyleBackColor = true;
            this.btnMake.Click += new System.EventHandler(this.btnMake_Click);
            // 
            // lbFileSize
            // 
            this.lbFileSize.AutoSize = true;
            this.lbFileSize.Location = new System.Drawing.Point(46, 64);
            this.lbFileSize.Name = "lbFileSize";
            this.lbFileSize.Size = new System.Drawing.Size(17, 12);
            this.lbFileSize.TabIndex = 6;
            this.lbFileSize.Text = "--";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.lbMakeResult);
            this.groupBox1.Controls.Add(this.cbFileType);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lbCRCbyBytes);
            this.groupBox1.Controls.Add(this.lbCRCbyStream);
            this.groupBox1.Controls.Add(this.btnMake);
            this.groupBox1.Controls.Add(this.lbFileSize);
            this.groupBox1.Controls.Add(this.btnOpenFile);
            this.groupBox1.Controls.Add(this.lbFolderPath);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(413, 186);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Make Image File";
            // 
            // lbMakeResult
            // 
            this.lbMakeResult.AutoSize = true;
            this.lbMakeResult.Location = new System.Drawing.Point(5, 159);
            this.lbMakeResult.Name = "lbMakeResult";
            this.lbMakeResult.Size = new System.Drawing.Size(17, 12);
            this.lbMakeResult.TabIndex = 11;
            this.lbMakeResult.Text = "--";
            // 
            // cbFileType
            // 
            this.cbFileType.FormattingEnabled = true;
            this.cbFileType.Location = new System.Drawing.Point(6, 107);
            this.cbFileType.Name = "cbFileType";
            this.cbFileType.Size = new System.Drawing.Size(163, 20);
            this.cbFileType.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 9;
            this.label5.Text = "CRC-32:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 12);
            this.label3.TabIndex = 8;
            this.label3.Text = "Size:";
            // 
            // lbCRCbyBytes
            // 
            this.lbCRCbyBytes.AutoSize = true;
            this.lbCRCbyBytes.Location = new System.Drawing.Point(64, 92);
            this.lbCRCbyBytes.Name = "lbCRCbyBytes";
            this.lbCRCbyBytes.Size = new System.Drawing.Size(17, 12);
            this.lbCRCbyBytes.TabIndex = 7;
            this.lbCRCbyBytes.Text = "--";
            // 
            // lbCRCbyStream
            // 
            this.lbCRCbyStream.AutoSize = true;
            this.lbCRCbyStream.Location = new System.Drawing.Point(64, 80);
            this.lbCRCbyStream.Name = "lbCRCbyStream";
            this.lbCRCbyStream.Size = new System.Drawing.Size(17, 12);
            this.lbCRCbyStream.TabIndex = 6;
            this.lbCRCbyStream.Text = "--";
            // 
            // btnOpenImgFile
            // 
            this.btnOpenImgFile.Location = new System.Drawing.Point(6, 20);
            this.btnOpenImgFile.Name = "btnOpenImgFile";
            this.btnOpenImgFile.Size = new System.Drawing.Size(119, 23);
            this.btnOpenImgFile.TabIndex = 15;
            this.btnOpenImgFile.Text = "Open File";
            this.btnOpenImgFile.UseVisualStyleBackColor = true;
            this.btnOpenImgFile.Click += new System.EventHandler(this.btnOpenImgFile_Click);
            // 
            // lbAddDestFilePath
            // 
            this.lbAddDestFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbAddDestFilePath.AutoEllipsis = true;
            this.lbAddDestFilePath.Location = new System.Drawing.Point(131, 25);
            this.lbAddDestFilePath.Name = "lbAddDestFilePath";
            this.lbAddDestFilePath.Size = new System.Drawing.Size(276, 52);
            this.lbAddDestFilePath.TabIndex = 16;
            this.lbAddDestFilePath.Text = "--";
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.lbAddBootLoaderRes);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.tbPadSize);
            this.groupBox2.Controls.Add(this.btnAddBootLoader);
            this.groupBox2.Controls.Add(this.btnOpenBootLoader);
            this.groupBox2.Controls.Add(this.lbBootLoaderPath);
            this.groupBox2.Controls.Add(this.btnOpenImgFile);
            this.groupBox2.Controls.Add(this.lbAddDestFilePath);
            this.groupBox2.Location = new System.Drawing.Point(12, 204);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(413, 255);
            this.groupBox2.TabIndex = 18;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Add Boot Loader";
            // 
            // lbAddBootLoaderRes
            // 
            this.lbAddBootLoaderRes.AutoSize = true;
            this.lbAddBootLoaderRes.Location = new System.Drawing.Point(8, 221);
            this.lbAddBootLoaderRes.Name = "lbAddBootLoaderRes";
            this.lbAddBootLoaderRes.Size = new System.Drawing.Size(17, 12);
            this.lbAddBootLoaderRes.TabIndex = 23;
            this.lbAddBootLoaderRes.Text = "--";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(169, 12);
            this.label4.TabIndex = 21;
            this.label4.Text = "Boot Loader Jumper address";
            // 
            // tbPadSize
            // 
            this.tbPadSize.Location = new System.Drawing.Point(26, 167);
            this.tbPadSize.Name = "tbPadSize";
            this.tbPadSize.Size = new System.Drawing.Size(96, 21);
            this.tbPadSize.TabIndex = 20;
            this.tbPadSize.Text = "40000";
            // 
            // btnAddBootLoader
            // 
            this.btnAddBootLoader.Enabled = false;
            this.btnAddBootLoader.Location = new System.Drawing.Point(8, 195);
            this.btnAddBootLoader.Name = "btnAddBootLoader";
            this.btnAddBootLoader.Size = new System.Drawing.Size(75, 23);
            this.btnAddBootLoader.TabIndex = 19;
            this.btnAddBootLoader.Text = "Make";
            this.btnAddBootLoader.UseVisualStyleBackColor = true;
            this.btnAddBootLoader.Click += new System.EventHandler(this.btnAddBootLoader_Click);
            // 
            // btnOpenBootLoader
            // 
            this.btnOpenBootLoader.Location = new System.Drawing.Point(6, 87);
            this.btnOpenBootLoader.Name = "btnOpenBootLoader";
            this.btnOpenBootLoader.Size = new System.Drawing.Size(119, 23);
            this.btnOpenBootLoader.TabIndex = 17;
            this.btnOpenBootLoader.Text = "Open Boot Loader";
            this.btnOpenBootLoader.UseVisualStyleBackColor = true;
            this.btnOpenBootLoader.Click += new System.EventHandler(this.btnOpenBootLoader_Click);
            // 
            // lbBootLoaderPath
            // 
            this.lbBootLoaderPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbBootLoaderPath.AutoEllipsis = true;
            this.lbBootLoaderPath.Location = new System.Drawing.Point(131, 92);
            this.lbBootLoaderPath.Name = "lbBootLoaderPath";
            this.lbBootLoaderPath.Size = new System.Drawing.Size(276, 52);
            this.lbBootLoaderPath.TabIndex = 18;
            this.lbBootLoaderPath.Text = "--";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 171);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 12);
            this.label1.TabIndex = 24;
            this.label1.Text = "0x";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(437, 471);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "MxZ Image File Maker 0.0.0.6";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOpenFile;
        private System.Windows.Forms.Label lbFolderPath;
        private System.Windows.Forms.Button btnMake;
        private System.Windows.Forms.Label lbFileSize;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbCRCbyStream;
        private System.Windows.Forms.Label lbCRCbyBytes;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbFileType;
        private System.Windows.Forms.Label lbMakeResult;
        private System.Windows.Forms.Button btnOpenImgFile;
        private System.Windows.Forms.Label lbAddDestFilePath;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnOpenBootLoader;
        private System.Windows.Forms.Label lbBootLoaderPath;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbPadSize;
        private System.Windows.Forms.Button btnAddBootLoader;
        private System.Windows.Forms.Label lbAddBootLoaderRes;
        private System.Windows.Forms.Label label1;
    }
}

