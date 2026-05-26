namespace AquaIntel_Tactical_Fishing_Intelligence
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtSearch = new TextBox();
            lbSearch = new Label();
            btnShowFish = new Button();
            btnShowLocation = new Button();
            btnSearchFish = new Button();
            btnCatch = new Button();
            btnStats = new Button();
            btnPollution = new Button();
            btnHotZones = new Button();
            dataGridView1 = new DataGridView();
            lblOutput = new Label();
            lblMainTitle = new Label();
            lblSubTitle = new Label();
            panelSidebar = new Panel();
            btnGPSMAP = new Button();
            lblCaptainRank = new Label();
            lblMenu = new Label();
            panellGPS = new Panel();
            btnGPS = new Button();
            lblCurrentLocation = new Button();
            lblGPS = new Label();
            panelMap = new Panel();
            label2 = new Label();
            label1 = new Label();
            panellocationDetails = new Panel();
            lblLocationInfo = new Label();
            btnNavigate = new Button();
            lblCoordinates = new Label();
            lblSafetyStatus = new Label();
            lblPollutionLevel = new Label();
            lbllocationTitle = new Label();
            panelStatusBar = new Panel();
            lblVersion = new Label();
            lblAlertStatus = new Label();
            lblGPSStatus = new Label();
            lblSystemStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panelSidebar.SuspendLayout();
            panellGPS.SuspendLayout();
            panelMap.SuspendLayout();
            panellocationDetails.SuspendLayout();
            panelStatusBar.SuspendLayout();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(402, 171);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(792, 31);
            txtSearch.TabIndex = 1;
            // 
            // lbSearch
            // 
            lbSearch.AutoSize = true;
            lbSearch.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbSearch.Location = new Point(254, 172);
            lbSearch.Name = "lbSearch";
            lbSearch.Size = new Size(121, 30);
            lbSearch.TabIndex = 2;
            lbSearch.Text = "Search Fish";
            // 
            // btnShowFish
            // 
            btnShowFish.BackColor = Color.SteelBlue;
            btnShowFish.FlatStyle = FlatStyle.Flat;
            btnShowFish.Font = new Font("Segoe UI", 10F);
            btnShowFish.ForeColor = Color.White;
            btnShowFish.Location = new Point(13, 79);
            btnShowFish.Name = "btnShowFish";
            btnShowFish.Size = new Size(180, 40);
            btnShowFish.TabIndex = 3;
            btnShowFish.Text = "Show Fish";
            btnShowFish.UseVisualStyleBackColor = false;
            btnShowFish.Click += btnShowFish_Click;
            // 
            // btnShowLocation
            // 
            btnShowLocation.BackColor = Color.SteelBlue;
            btnShowLocation.FlatStyle = FlatStyle.Flat;
            btnShowLocation.Font = new Font("Segoe UI", 10F);
            btnShowLocation.ForeColor = Color.White;
            btnShowLocation.Location = new Point(13, 146);
            btnShowLocation.Name = "btnShowLocation";
            btnShowLocation.Size = new Size(180, 40);
            btnShowLocation.TabIndex = 4;
            btnShowLocation.Text = "Show Locations";
            btnShowLocation.UseVisualStyleBackColor = false;
            btnShowLocation.Click += btnShowLocations_Click;
            // 
            // btnSearchFish
            // 
            btnSearchFish.BackColor = Color.SteelBlue;
            btnSearchFish.FlatStyle = FlatStyle.Flat;
            btnSearchFish.Font = new Font("Segoe UI", 10F);
            btnSearchFish.ForeColor = Color.White;
            btnSearchFish.Location = new Point(13, 209);
            btnSearchFish.Name = "btnSearchFish";
            btnSearchFish.Size = new Size(180, 40);
            btnSearchFish.TabIndex = 5;
            btnSearchFish.Text = "Search Fish";
            btnSearchFish.UseVisualStyleBackColor = false;
            btnSearchFish.Click += btnSearchFish_Click;
            // 
            // btnCatch
            // 
            btnCatch.BackColor = Color.SteelBlue;
            btnCatch.FlatStyle = FlatStyle.Flat;
            btnCatch.Font = new Font("Segoe UI", 10F);
            btnCatch.ForeColor = Color.White;
            btnCatch.Location = new Point(13, 267);
            btnCatch.Name = "btnCatch";
            btnCatch.Size = new Size(180, 40);
            btnCatch.TabIndex = 7;
            btnCatch.Text = "Add Catch";
            btnCatch.UseVisualStyleBackColor = false;
            btnCatch.Click += btnCatch_Click;
            // 
            // btnStats
            // 
            btnStats.BackColor = Color.SteelBlue;
            btnStats.FlatStyle = FlatStyle.Flat;
            btnStats.Font = new Font("Segoe UI", 10F);
            btnStats.ForeColor = Color.White;
            btnStats.Location = new Point(13, 334);
            btnStats.Name = "btnStats";
            btnStats.Size = new Size(180, 40);
            btnStats.TabIndex = 8;
            btnStats.Text = "Stats";
            btnStats.UseVisualStyleBackColor = false;
            btnStats.Click += btnStats_Click;
            // 
            // btnPollution
            // 
            btnPollution.BackColor = Color.SteelBlue;
            btnPollution.FlatStyle = FlatStyle.Flat;
            btnPollution.Font = new Font("Segoe UI", 10F);
            btnPollution.ForeColor = Color.White;
            btnPollution.Location = new Point(13, 396);
            btnPollution.Name = "btnPollution";
            btnPollution.Size = new Size(180, 40);
            btnPollution.TabIndex = 9;
            btnPollution.Text = "Pollution Threats";
            btnPollution.UseVisualStyleBackColor = false;
            btnPollution.Click += btnPollution_Click;
            // 
            // btnHotZones
            // 
            btnHotZones.BackColor = Color.SteelBlue;
            btnHotZones.FlatStyle = FlatStyle.Flat;
            btnHotZones.Font = new Font("Segoe UI", 10F);
            btnHotZones.ForeColor = Color.White;
            btnHotZones.Location = new Point(13, 464);
            btnHotZones.Name = "btnHotZones";
            btnHotZones.Size = new Size(180, 40);
            btnHotZones.TabIndex = 10;
            btnHotZones.Text = "Hot Zones";
            btnHotZones.UseVisualStyleBackColor = false;
            btnHotZones.Click += btnHotZones_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(254, 236);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(940, 424);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // lblOutput
            // 
            lblOutput.BorderStyle = BorderStyle.FixedSingle;
            lblOutput.Location = new Point(254, 680);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(940, 188);
            lblOutput.TabIndex = 12;
            lblOutput.Text = "Ready";
            // 
            // lblMainTitle
            // 
            lblMainTitle.AutoSize = true;
            lblMainTitle.Font = new Font("Segoe UI", 20F);
            lblMainTitle.ForeColor = Color.Navy;
            lblMainTitle.Location = new Point(544, 9);
            lblMainTitle.Name = "lblMainTitle";
            lblMainTitle.Size = new Size(286, 54);
            lblMainTitle.TabIndex = 13;
            lblMainTitle.Text = "~AQUAINTEL~";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 16F);
            lblSubTitle.ForeColor = Color.Black;
            lblSubTitle.Location = new Point(477, 75);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(406, 45);
            lblSubTitle.TabIndex = 14;
            lblSubTitle.Text = "Tactical Fishing Intelligence";
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.Navy;
            panelSidebar.Controls.Add(btnGPSMAP);
            panelSidebar.Controls.Add(lblCaptainRank);
            panelSidebar.Controls.Add(lblMenu);
            panelSidebar.Controls.Add(btnShowFish);
            panelSidebar.Controls.Add(btnShowLocation);
            panelSidebar.Controls.Add(btnSearchFish);
            panelSidebar.Controls.Add(btnCatch);
            panelSidebar.Controls.Add(btnHotZones);
            panelSidebar.Controls.Add(btnStats);
            panelSidebar.Controls.Add(btnPollution);
            panelSidebar.Location = new Point(10, 149);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(211, 719);
            panelSidebar.TabIndex = 15;
            // 
            // btnGPSMAP
            // 
            btnGPSMAP.BackColor = Color.SteelBlue;
            btnGPSMAP.FlatStyle = FlatStyle.Flat;
            btnGPSMAP.Font = new Font("Segoe UI", 10F);
            btnGPSMAP.ForeColor = Color.White;
            btnGPSMAP.Location = new Point(13, 531);
            btnGPSMAP.Name = "btnGPSMAP";
            btnGPSMAP.Size = new Size(180, 41);
            btnGPSMAP.TabIndex = 12;
            btnGPSMAP.Text = "GPS Map";
            btnGPSMAP.UseVisualStyleBackColor = false;
            btnGPSMAP.Click += btnGPSMAP_Click;
            // 
            // lblCaptainRank
            // 
            lblCaptainRank.BorderStyle = BorderStyle.FixedSingle;
            lblCaptainRank.Font = new Font("Segoe UI", 10F);
            lblCaptainRank.ForeColor = Color.White;
            lblCaptainRank.Location = new Point(13, 594);
            lblCaptainRank.Name = "lblCaptainRank";
            lblCaptainRank.Size = new Size(180, 114);
            lblCaptainRank.TabIndex = 11;
            lblCaptainRank.Text = "Captain Rank : \r\nRookie Fisher\r\nTotal Points : 0";
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Segoe UI", 16F);
            lblMenu.ForeColor = Color.White;
            lblMenu.Location = new Point(56, 13);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(102, 45);
            lblMenu.TabIndex = 0;
            lblMenu.Text = "Menu";
            // 
            // panellGPS
            // 
            panellGPS.BorderStyle = BorderStyle.FixedSingle;
            panellGPS.Controls.Add(btnGPS);
            panellGPS.Controls.Add(lblCurrentLocation);
            panellGPS.Controls.Add(lblGPS);
            panellGPS.Location = new Point(1229, 15);
            panellGPS.Name = "panellGPS";
            panellGPS.Size = new Size(537, 134);
            panellGPS.TabIndex = 16;
            // 
            // btnGPS
            // 
            btnGPS.BackColor = Color.Green;
            btnGPS.FlatStyle = FlatStyle.Flat;
            btnGPS.ForeColor = Color.White;
            btnGPS.Location = new Point(311, 77);
            btnGPS.Name = "btnGPS";
            btnGPS.Size = new Size(155, 40);
            btnGPS.TabIndex = 2;
            btnGPS.Text = "Get My Location";
            btnGPS.UseVisualStyleBackColor = false;
            btnGPS.Click += btnGPS_Click;
            // 
            // lblCurrentLocation
            // 
            lblCurrentLocation.AutoSize = true;
            lblCurrentLocation.Font = new Font("Segoe UI", 10F);
            lblCurrentLocation.Location = new Point(15, 51);
            lblCurrentLocation.Name = "lblCurrentLocation";
            lblCurrentLocation.Size = new Size(229, 66);
            lblCurrentLocation.TabIndex = 1;
            lblCurrentLocation.Text = "Current Location :  \r\n Houston, Texas, USA";
            lblCurrentLocation.UseVisualStyleBackColor = true;
            // 
            // lblGPS
            // 
            lblGPS.AutoSize = true;
            lblGPS.Font = new Font("Segoe UI", 12F);
            lblGPS.ForeColor = Color.Navy;
            lblGPS.Location = new Point(39, 10);
            lblGPS.Name = "lblGPS";
            lblGPS.Size = new Size(169, 32);
            lblGPS.TabIndex = 0;
            lblGPS.Text = "GPS / Location";
            // 
            // panelMap
            // 
            panelMap.BackColor = Color.LightBlue;
            panelMap.BorderStyle = BorderStyle.FixedSingle;
            panelMap.Controls.Add(label2);
            panelMap.Controls.Add(label1);
            panelMap.Location = new Point(1229, 171);
            panelMap.Name = "panelMap";
            panelMap.Size = new Size(737, 414);
            panelMap.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F);
            label2.ForeColor = Color.DarkBlue;
            label2.Location = new Point(254, 176);
            label2.Name = "label2";
            label2.Size = new Size(257, 65);
            label2.TabIndex = 1;
            label2.Text = "MAP AREA";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(15, 10);
            label1.Name = "label1";
            label1.Size = new Size(356, 32);
            label1.TabIndex = 0;
            label1.Text = "GPS MAP - FISHING LOCATIONS";
            // 
            // panellocationDetails
            // 
            panellocationDetails.BorderStyle = BorderStyle.FixedSingle;
            panellocationDetails.Controls.Add(lblLocationInfo);
            panellocationDetails.Controls.Add(btnNavigate);
            panellocationDetails.Controls.Add(lblCoordinates);
            panellocationDetails.Controls.Add(lblSafetyStatus);
            panellocationDetails.Controls.Add(lblPollutionLevel);
            panellocationDetails.Controls.Add(lbllocationTitle);
            panellocationDetails.Location = new Point(1229, 626);
            panellocationDetails.Name = "panellocationDetails";
            panellocationDetails.Size = new Size(737, 242);
            panellocationDetails.TabIndex = 18;
            // 
            // lblLocationInfo
            // 
            lblLocationInfo.AutoSize = true;
            lblLocationInfo.Location = new Point(324, 10);
            lblLocationInfo.Name = "lblLocationInfo";
            lblLocationInfo.Size = new Size(254, 25);
            lblLocationInfo.TabIndex = 5;
            lblLocationInfo.Text = "Location : Galveston Bay, Texas";
            // 
            // btnNavigate
            // 
            btnNavigate.BackColor = Color.RoyalBlue;
            btnNavigate.FlatStyle = FlatStyle.Flat;
            btnNavigate.ForeColor = Color.White;
            btnNavigate.Location = new Point(315, 195);
            btnNavigate.Name = "btnNavigate";
            btnNavigate.Size = new Size(151, 35);
            btnNavigate.TabIndex = 4;
            btnNavigate.Text = "Navigate (GPS)";
            btnNavigate.UseVisualStyleBackColor = false;
            btnNavigate.Click += btnNavigate_Click;
            // 
            // lblCoordinates
            // 
            lblCoordinates.AutoSize = true;
            lblCoordinates.Font = new Font("Segoe UI", 10F);
            lblCoordinates.Location = new Point(315, 149);
            lblCoordinates.Name = "lblCoordinates";
            lblCoordinates.Size = new Size(336, 28);
            lblCoordinates.TabIndex = 3;
            lblCoordinates.Text = "Coordinates: 29.3013° N, 94.7977° W";
            // 
            // lblSafetyStatus
            // 
            lblSafetyStatus.AutoSize = true;
            lblSafetyStatus.Font = new Font("Segoe UI", 10F);
            lblSafetyStatus.ForeColor = Color.DarkOrange;
            lblSafetyStatus.Location = new Point(315, 105);
            lblSafetyStatus.Name = "lblSafetyStatus";
            lblSafetyStatus.Size = new Size(196, 28);
            lblSafetyStatus.TabIndex = 2;
            lblSafetyStatus.Text = "Sfety Status : Caution";
            // 
            // lblPollutionLevel
            // 
            lblPollutionLevel.AutoSize = true;
            lblPollutionLevel.Font = new Font("Segoe UI", 10F);
            lblPollutionLevel.ForeColor = Color.DarkOrange;
            lblPollutionLevel.Location = new Point(315, 59);
            lblPollutionLevel.Name = "lblPollutionLevel";
            lblPollutionLevel.Size = new Size(221, 28);
            lblPollutionLevel.TabIndex = 1;
            lblPollutionLevel.Text = "Polution Level : Medium";
            // 
            // lbllocationTitle
            // 
            lbllocationTitle.AutoSize = true;
            lbllocationTitle.ForeColor = Color.Navy;
            lbllocationTitle.Location = new Point(15, 10);
            lbllocationTitle.Name = "lbllocationTitle";
            lbllocationTitle.Size = new Size(166, 25);
            lbllocationTitle.TabIndex = 0;
            lbllocationTitle.Text = "LOCATION DETAILS";
            // 
            // panelStatusBar
            // 
            panelStatusBar.BackColor = Color.Navy;
            panelStatusBar.Controls.Add(lblVersion);
            panelStatusBar.Controls.Add(lblAlertStatus);
            panelStatusBar.Controls.Add(lblGPSStatus);
            panelStatusBar.Controls.Add(lblSystemStatus);
            panelStatusBar.Location = new Point(10, 886);
            panelStatusBar.Name = "panelStatusBar";
            panelStatusBar.Size = new Size(1956, 59);
            panelStatusBar.TabIndex = 19;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Segoe UI", 10F);
            lblVersion.ForeColor = Color.White;
            lblVersion.Location = new Point(1093, 19);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(137, 28);
            lblVersion.TabIndex = 3;
            lblVersion.Text = "AquaIntel v1.0";
            // 
            // lblAlertStatus
            // 
            lblAlertStatus.AutoSize = true;
            lblAlertStatus.Font = new Font("Segoe UI", 10F);
            lblAlertStatus.ForeColor = Color.Yellow;
            lblAlertStatus.Location = new Point(697, 16);
            lblAlertStatus.Name = "lblAlertStatus";
            lblAlertStatus.Size = new Size(176, 28);
            lblAlertStatus.TabIndex = 2;
            lblAlertStatus.Text = "ALERT LEVEL : LOW";
            // 
            // lblGPSStatus
            // 
            lblGPSStatus.AutoSize = true;
            lblGPSStatus.Font = new Font("Segoe UI", 10F);
            lblGPSStatus.ForeColor = Color.White;
            lblGPSStatus.Location = new Point(359, 17);
            lblGPSStatus.Name = "lblGPSStatus";
            lblGPSStatus.Size = new Size(174, 28);
            lblGPSStatus.TabIndex = 1;
            lblGPSStatus.Text = "GPS : CONNECTED";
            // 
            // lblSystemStatus
            // 
            lblSystemStatus.AutoSize = true;
            lblSystemStatus.Font = new Font("Segoe UI", 10F);
            lblSystemStatus.ForeColor = Color.Lime;
            lblSystemStatus.Location = new Point(13, 17);
            lblSystemStatus.Name = "lblSystemStatus";
            lblSystemStatus.Size = new Size(238, 28);
            lblSystemStatus.TabIndex = 0;
            lblSystemStatus.Text = "SYSTEM STATUS : ONLINE";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1978, 944);
            Controls.Add(panelStatusBar);
            Controls.Add(panellocationDetails);
            Controls.Add(panelMap);
            Controls.Add(panellGPS);
            Controls.Add(panelSidebar);
            Controls.Add(lblSubTitle);
            Controls.Add(lblMainTitle);
            Controls.Add(lblOutput);
            Controls.Add(dataGridView1);
            Controls.Add(lbSearch);
            Controls.Add(txtSearch);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AquaIntel - Tactical Fishing Intelligence";
            Load += frmMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panellGPS.ResumeLayout(false);
            panellGPS.PerformLayout();
            panelMap.ResumeLayout(false);
            panelMap.PerformLayout();
            panellocationDetails.ResumeLayout(false);
            panellocationDetails.PerformLayout();
            panelStatusBar.ResumeLayout(false);
            panelStatusBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtSearch;
        private Label lbSearch;
        private Button btnShowFish;
        private Button btnShowLocation;
        private Button btnSearchFish;
        private Button btnCatch;
        private Button btnStats;
        private Button btnPollution;
        private Button btnHotZones;
        private DataGridView dataGridView1;
        private Label lblOutput;
        private Label lblMainTitle;
        private Label lblSubTitle;
        private Panel panelSidebar;
        private Label lblMenu;
        private Label lblCaptainRank;
        private Panel panellGPS;
        private Button lblCurrentLocation;
        private Label lblGPS;
        private Button btnGPS;
        private Panel panelMap;
        private Label label2;
        private Label label1;
        private Panel panellocationDetails;
        private Label lbllocationTitle;
        private Label lblPollutionLevel;
        private Label lblSafetyStatus;
        private Label lblCoordinates;
        private Button btnNavigate;
        private Panel panelStatusBar;
        private Label lblSystemStatus;
        private Label lblGPSStatus;
        private Label lblAlertStatus;
        private Label lblVersion;
        private Button btnGPSMAP;
        private Label lblLocationInfo;
    }
}
