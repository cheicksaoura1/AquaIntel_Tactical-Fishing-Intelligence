namespace AquaIntel_Tactical_Fishing_Intelligence
{
    public partial class frmMain : Form
    {
        FishManager manager = new FishManager();

        int totalPoints = 0;

        double selectedLatitude = 29.3013;
        double selectedLongitude = -94.7977;
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnCatch_Click(object sender, EventArgs e)
        {
            string fishName = txtSearch.Text;

            Fish fish = manager.FishList.Find(f => f.Name.ToLower() == fishName.ToLower());

            if (fish != null)
            {
                string message = manager.AddCatch(fishName);

                lblOutput.Text = message;

                totalPoints += fish.Points;

                UpdateCaptainRank();
            }
            else
            {
                lblOutput.Text = "Fish not found.";
            }
        }

        private void btnShowFish_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = manager.FishList;

            lblOutput.Text = "Fish database loaded.";
        }


        private void btnShowLocations_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = manager.LocationList;

            lblOutput.Text = "Fishing locations loaded.";
        }

        private void btnSearchFish_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text;

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = manager.SearchFish(search);

            lblOutput.Text = "Search completed.";

            txtSearch.Clear();
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            MessageBox.Show(manager.GetStats(), "AquaIntel Stats");
        }

        private void btnPollution_Click(object sender, EventArgs e)
        {
            MessageBox.Show(manager.GetPollutionThreats(), "Pollution Threat Levels");
        }

        private void btnHotZones_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = manager.GetHotZones();

            lblOutput.Text = "Hot fishing zones loaded.";
        }

        private void btnGPSMAP_Click(object sender, EventArgs e)
        {
            lblOutput.Text = "GPS map section is ready. Real map integration will be added later.";
        }

        private void UpdateLocationPanel(Location location)
        {
            selectedLatitude = location.Latitude;
            selectedLongitude = location.Longitude;

            lblLocationInfo.Text =
                "Location: " + location.WaterName + ", " + location.State;

            lblPollutionLevel.Text =
                "Pollution Level: " + location.PollutionLevel;

            lblSafetyStatus.Text =
                "Safety Status: " + location.SafetyStatus;

            lblCoordinates.Text =
                "Coordinates: " +
                location.Latitude + "° , " +
                location.Longitude + "°";
        }



        private void UpdateCaptainRank()
        {
            string rank = "";

            if (totalPoints >= 500)
            {
                rank = "Legendary Captain";
            }
            else if (totalPoints >= 300)
            {
                rank = "Master Fisher";
            }
            else if (totalPoints >= 150)
            {
                rank = "Deep Sea Hunter";
            }
            else if (totalPoints >= 50)
            {
                rank = "Ocean Explorer";
            }
            else
            {
                rank = "Rookie Fisher";
            }

            lblCaptainRank.Text =
                "Captain Rank:\n" +
                rank +
                "\n\nTotal Points: " +
                totalPoints;
        }

        private void btnNavigate_Click(object sender, EventArgs e)
        {
            string url = "https://www.google.com/maps?q=" +
                 selectedLatitude + "," +
                 selectedLongitude;

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });

            lblOutput.Text = "Opening GPS navigation...";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Location selectedLocation)
                {
                    UpdateLocationPanel(selectedLocation);

                    lblOutput.Text =
                        "Location selected: " +
                        selectedLocation.WaterName;
                }
            }
        }

        private void btnGPS_Click(object sender, EventArgs e)
        {
            lblCurrentLocation.Text = "Current Location: Houston, Texas, USA";
            lblGPSStatus.Text = "GPS: CONNECTED";
            lblOutput.Text = "Current GPS location loaded.";
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = manager.FishList;

            lblOutput.Text = "Ready. Choose an option from the menu.";

            lblGPSStatus.Text = "GPS: CONNECTED";
            lblAlertStatus.Text = "ALERT LEVEL: LOW";

            UpdateCaptainRank();

            if (manager.LocationList.Count > 0)
            {
                UpdateLocationPanel(manager.LocationList[0]);
            }
        }
    }
}
