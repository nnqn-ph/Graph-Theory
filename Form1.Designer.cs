namespace Map
{
    partial class LoTrinh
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
            this.webView2 = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnTimDuong = new System.Windows.Forms.Button();
            this.lblTongQuangDuong = new System.Windows.Forms.Label();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.lblKetThuc = new System.Windows.Forms.Label();
            this.clbDiemDen = new System.Windows.Forms.CheckedListBox();
            this.ThoiGian = new System.Windows.Forms.Label();
            this.QuangDuong = new System.Windows.Forms.Label();
            this.lblThuTuDi = new System.Windows.Forms.Label();
            this.lblThuTu = new System.Windows.Forms.Label();
            this.btnHuyChon = new System.Windows.Forms.Button();
            this.btnChonTrenMap = new System.Windows.Forms.Button();
            this.dgvDijkstra = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.webView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDijkstra)).BeginInit();
            this.SuspendLayout();
            // 
            // webView2
            // 
            this.webView2.AllowExternalDrop = true;
            this.webView2.CreationProperties = null;
            this.webView2.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView2.Location = new System.Drawing.Point(278, -3);
            this.webView2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.webView2.Name = "webView2";
            this.webView2.Size = new System.Drawing.Size(830, 463);
            this.webView2.TabIndex = 0;
            this.webView2.ZoomFactor = 1D;
            this.webView2.Click += new System.EventHandler(this.webView2_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLamMoi.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.Location = new System.Drawing.Point(9, 250);
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(4);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(117, 67);
            this.btnLamMoi.TabIndex = 1;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnTimDuong
            // 
            this.btnTimDuong.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTimDuong.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimDuong.Location = new System.Drawing.Point(136, 250);
            this.btnTimDuong.Margin = new System.Windows.Forms.Padding(4);
            this.btnTimDuong.Name = "btnTimDuong";
            this.btnTimDuong.Size = new System.Drawing.Size(133, 67);
            this.btnTimDuong.TabIndex = 2;
            this.btnTimDuong.Text = "Tìm đường";
            this.btnTimDuong.UseVisualStyleBackColor = true;
            this.btnTimDuong.Click += new System.EventHandler(this.btnTimDuong_Click);
            // 
            // lblTongQuangDuong
            // 
            this.lblTongQuangDuong.AutoSize = true;
            this.lblTongQuangDuong.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongQuangDuong.Location = new System.Drawing.Point(1119, 60);
            this.lblTongQuangDuong.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTongQuangDuong.Name = "lblTongQuangDuong";
            this.lblTongQuangDuong.Size = new System.Drawing.Size(173, 23);
            this.lblTongQuangDuong.TabIndex = 3;
            this.lblTongQuangDuong.Text = "Tổng quảng đường:";
            // 
            // lblThoiGian
            // 
            this.lblThoiGian.AutoSize = true;
            this.lblThoiGian.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThoiGian.Location = new System.Drawing.Point(1119, 20);
            this.lblThoiGian.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Size = new System.Drawing.Size(96, 23);
            this.lblThoiGian.TabIndex = 5;
            this.lblThoiGian.Text = "Thời gian:";
            // 
            // lblKetThuc
            // 
            this.lblKetThuc.AutoSize = true;
            this.lblKetThuc.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKetThuc.Location = new System.Drawing.Point(9, 22);
            this.lblKetThuc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKetThuc.Name = "lblKetThuc";
            this.lblKetThuc.Size = new System.Drawing.Size(107, 25);
            this.lblKetThuc.TabIndex = 8;
            this.lblKetThuc.Text = "Điểm đến";
            // 
            // clbDiemDen
            // 
            this.clbDiemDen.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.clbDiemDen.FormattingEnabled = true;
            this.clbDiemDen.Items.AddRange(new object[] {
            "Đại học Sư phạm cơ sở LVS",
            "Đại học Sư phạm cơ sở LLQ",
            "Jollibee Trần Hưng Đạo",
            "Dinh độc lập",
            "Bảo tàng Hồ Chí Minh "});
            this.clbDiemDen.Location = new System.Drawing.Point(5, 59);
            this.clbDiemDen.Margin = new System.Windows.Forms.Padding(4);
            this.clbDiemDen.Name = "clbDiemDen";
            this.clbDiemDen.Size = new System.Drawing.Size(265, 164);
            this.clbDiemDen.TabIndex = 13;
            this.clbDiemDen.SelectedIndexChanged += new System.EventHandler(this.clbDiemDen_SelectedIndexChanged);
            // 
            // ThoiGian
            // 
            this.ThoiGian.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ThoiGian.Location = new System.Drawing.Point(1222, 22);
            this.ThoiGian.Name = "ThoiGian";
            this.ThoiGian.Size = new System.Drawing.Size(222, 23);
            this.ThoiGian.TabIndex = 15;
            // 
            // QuangDuong
            // 
            this.QuangDuong.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuangDuong.Location = new System.Drawing.Point(1293, 65);
            this.QuangDuong.Name = "QuangDuong";
            this.QuangDuong.Size = new System.Drawing.Size(151, 23);
            this.QuangDuong.TabIndex = 16;
            // 
            // lblThuTuDi
            // 
            this.lblThuTuDi.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThuTuDi.Location = new System.Drawing.Point(1120, 149);
            this.lblThuTuDi.Name = "lblThuTuDi";
            this.lblThuTuDi.Size = new System.Drawing.Size(324, 514);
            this.lblThuTuDi.TabIndex = 17;
            this.lblThuTuDi.Text = "xuất hiện thứ tự lộ trình";
            // 
            // lblThuTu
            // 
            this.lblThuTu.AutoSize = true;
            this.lblThuTu.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThuTu.Location = new System.Drawing.Point(1120, 116);
            this.lblThuTu.Name = "lblThuTu";
            this.lblThuTu.Size = new System.Drawing.Size(81, 23);
            this.lblThuTu.TabIndex = 18;
            this.lblThuTu.Text = "Thứ tự: ";
            // 
            // btnHuyChon
            // 
            this.btnHuyChon.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnHuyChon.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyChon.Location = new System.Drawing.Point(9, 352);
            this.btnHuyChon.Margin = new System.Windows.Forms.Padding(4);
            this.btnHuyChon.Name = "btnHuyChon";
            this.btnHuyChon.Size = new System.Drawing.Size(117, 69);
            this.btnHuyChon.TabIndex = 20;
            this.btnHuyChon.Text = "Hủy chọn ";
            this.btnHuyChon.UseVisualStyleBackColor = true;
            this.btnHuyChon.Click += new System.EventHandler(this.btnHuyChon_Click);
            // 
            // btnChonTrenMap
            // 
            this.btnChonTrenMap.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnChonTrenMap.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChonTrenMap.Location = new System.Drawing.Point(136, 352);
            this.btnChonTrenMap.Margin = new System.Windows.Forms.Padding(4);
            this.btnChonTrenMap.Name = "btnChonTrenMap";
            this.btnChonTrenMap.Size = new System.Drawing.Size(133, 69);
            this.btnChonTrenMap.TabIndex = 19;
            this.btnChonTrenMap.Text = "Chọn trên map";
            this.btnChonTrenMap.UseVisualStyleBackColor = true;
            this.btnChonTrenMap.Click += new System.EventHandler(this.btnChonTrenMap_Click);
            // 
            // dgvDijkstra
            // 
            this.dgvDijkstra.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDijkstra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDijkstra.Location = new System.Drawing.Point(278, 465);
            this.dgvDijkstra.Name = "dgvDijkstra";
            this.dgvDijkstra.RowHeadersWidth = 51;
            this.dgvDijkstra.RowTemplate.Height = 24;
            this.dgvDijkstra.Size = new System.Drawing.Size(830, 198);
            this.dgvDijkstra.TabIndex = 21;
            // 
            // btnHuyChonTrenMap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1456, 675);
            this.Controls.Add(this.dgvDijkstra);
            this.Controls.Add(this.btnHuyChon);
            this.Controls.Add(this.btnChonTrenMap);
            this.Controls.Add(this.lblThuTu);
            this.Controls.Add(this.lblThuTuDi);
            this.Controls.Add(this.QuangDuong);
            this.Controls.Add(this.ThoiGian);
            this.Controls.Add(this.clbDiemDen);
            this.Controls.Add(this.lblKetThuc);
            this.Controls.Add(this.lblThoiGian);
            this.Controls.Add(this.lblTongQuangDuong);
            this.Controls.Add(this.btnTimDuong);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.webView2);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "btnHuyChonTrenMap";
            this.Text = "Tối ưu lộ trình giao hàng";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.webView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDijkstra)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webView2;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnTimDuong;
        private System.Windows.Forms.Label lblTongQuangDuong;
        private System.Windows.Forms.Label lblThoiGian;
        private System.Windows.Forms.Label lblKetThuc;
        private System.Windows.Forms.CheckedListBox clbDiemDen;
        private System.Windows.Forms.Label ThoiGian;
        private System.Windows.Forms.Label QuangDuong;
        private System.Windows.Forms.Label lblThuTuDi;
        private System.Windows.Forms.Label lblThuTu;
        private System.Windows.Forms.Button btnHuyChon;
        private System.Windows.Forms.Button btnChonTrenMap;
        private System.Windows.Forms.DataGridView dgvDijkstra;
    }
}

