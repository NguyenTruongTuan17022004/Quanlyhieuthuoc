
namespace QLHieuThuoc
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            // Create Menu Panel (Left Sidebar)
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnSell = new System.Windows.Forms.Button();
            this.btnSupplier = new System.Windows.Forms.Button();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.btnMedicine = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            
            // Create Content Panel (Right Side)
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblDashboardCount = new System.Windows.Forms.Label();
            this.lblDashboardRevenue = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.panelStatsMed = new System.Windows.Forms.Panel();
            this.lblStatMedTitle = new System.Windows.Forms.Label();
            this.panelStatsRev = new System.Windows.Forms.Panel();
            this.lblStatRevTitle = new System.Windows.Forms.Label();

            this.panelMenu.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelStatsMed.SuspendLayout();
            this.panelStatsRev.SuspendLayout();
            this.SuspendLayout();

            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
            this.panelMenu.Controls.Add(this.btnExit);
            this.panelMenu.Controls.Add(this.btnLogOut);
            this.panelMenu.Controls.Add(this.btnHistory);
            this.panelMenu.Controls.Add(this.btnSell);
            this.panelMenu.Controls.Add(this.btnSupplier);
            this.panelMenu.Controls.Add(this.btnCustomer);
            this.panelMenu.Controls.Add(this.btnMedicine);
            this.panelMenu.Controls.Add(this.panelLogo);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(220, 500);
            this.panelMenu.TabIndex = 0;

            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(39)))), ((int)(((byte)(58)))));
            this.panelLogo.Controls.Add(this.lblLogo);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(220, 80);
            this.panelLogo.TabIndex = 0;

            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(30, 25);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(150, 30);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "NHÀ THUỐC";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Button Styles Helper
            void SetButtonStyle(System.Windows.Forms.Button btn) {
                btn.Dock = System.Windows.Forms.DockStyle.Top;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.Font = new System.Drawing.Font("Segoe UI", 10F);
                btn.ForeColor = System.Drawing.Color.Gainsboro;
                btn.Size = new System.Drawing.Size(220, 60);
                btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                btn.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
                btn.UseVisualStyleBackColor = true;
            }

            // btnMedicine
            SetButtonStyle(this.btnMedicine);
            this.btnMedicine.Text = "💊 Quản lý Thuốc";
            this.btnMedicine.Click += new System.EventHandler(this.btnMedicine_Click);

            // btnCustomer
            SetButtonStyle(this.btnCustomer);
            this.btnCustomer.Text = "👥 Khách hàng";
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);

            // btnSupplier
            SetButtonStyle(this.btnSupplier);
            this.btnSupplier.Text = "🏭 Nhà cung cấp";
            this.btnSupplier.Click += new System.EventHandler(this.btnSupplier_Click);

            // btnSell
            SetButtonStyle(this.btnSell);
            this.btnSell.Text = "🛒 Bán hàng";
            this.btnSell.Click += new System.EventHandler(this.btnSell_Click);

             // btnHistory
            SetButtonStyle(this.btnHistory);
            this.btnHistory.Text = "📜 Lịch sử bán";
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);

            // btnLogOut
            SetButtonStyle(this.btnLogOut);
            this.btnLogOut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogOut.Text = "⬅ Đăng xuất";
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);

            // btnExit
             // Actually Exit is usually implicit or top right X, but let's keep it if user wants
            SetButtonStyle(this.btnExit);
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnExit.Text = "❌ Thoát";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.panelStatsRev);
            this.panelContent.Controls.Add(this.panelStatsMed);
            this.panelContent.Controls.Add(this.lblWelcome);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(220, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(580, 500);
            this.panelContent.TabIndex = 1;

            // Stats Panels Logic
            this.panelStatsMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113))))); // Green
            this.panelStatsMed.Controls.Add(this.lblDashboardCount);
            this.panelStatsMed.Controls.Add(this.lblStatMedTitle);
            this.panelStatsMed.Location = new System.Drawing.Point(50, 100);
            this.panelStatsMed.Size = new System.Drawing.Size(200, 120);
             
            this.lblStatMedTitle.Text = "Tổng số thuốc";
            this.lblStatMedTitle.ForeColor = System.Drawing.Color.White;
            this.lblStatMedTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblStatMedTitle.Location = new System.Drawing.Point(10, 10);
            this.lblStatMedTitle.AutoSize = true;

            this.lblDashboardCount.Text = "0";
            this.lblDashboardCount.ForeColor = System.Drawing.Color.White;
            this.lblDashboardCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblDashboardCount.Location = new System.Drawing.Point(10, 40);
            this.lblDashboardCount.AutoSize = true;

            this.panelStatsRev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219))))); // Blue
            this.panelStatsRev.Controls.Add(this.lblDashboardRevenue);
            this.panelStatsRev.Controls.Add(this.lblStatRevTitle);
            this.panelStatsRev.Location = new System.Drawing.Point(300, 100);
            this.panelStatsRev.Size = new System.Drawing.Size(200, 120);

            this.lblStatRevTitle.Text = "Doanh thu hôm nay";
            this.lblStatRevTitle.ForeColor = System.Drawing.Color.White;
            this.lblStatRevTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblStatRevTitle.Location = new System.Drawing.Point(10, 10);
            this.lblStatRevTitle.AutoSize = true;

            this.lblDashboardRevenue.Text = "0 VNĐ";
            this.lblDashboardRevenue.ForeColor = System.Drawing.Color.White;
            this.lblDashboardRevenue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblDashboardRevenue.Location = new System.Drawing.Point(10, 40);
             this.lblDashboardRevenue.AutoSize = true;

            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(40, 30);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(161, 37);
            this.lblWelcome.Text = "Dashboard";


            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelMenu);
            this.Name = "MainForm";
            this.Text = "Quản lý hiệu thuốc";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelMenu.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelLogo.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.panelStatsMed.ResumeLayout(false);
            this.panelStatsMed.PerformLayout();
            this.panelStatsRev.ResumeLayout(false);
            this.panelStatsRev.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Button btnMedicine;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnSupplier;
        private System.Windows.Forms.Button btnSell;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel panelStatsMed;
        private System.Windows.Forms.Label lblDashboardCount;
        private System.Windows.Forms.Label lblStatMedTitle;
        private System.Windows.Forms.Panel panelStatsRev;
        private System.Windows.Forms.Label lblStatRevTitle;
        private System.Windows.Forms.Label lblDashboardRevenue;
        private System.Windows.Forms.Button btnHistory;
    }
}
