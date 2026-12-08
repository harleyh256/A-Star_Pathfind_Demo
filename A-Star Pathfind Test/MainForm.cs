namespace A_Star_Pathfind_Test
{
    public partial class MainForm : Form
    {
        private List<List<Label>> gridLabels = new List<List<Label>>();
        public MainForm()
        {
            InitializeComponent();
            CreateGrid();
        }
        private void CreateGrid()
        {
            SplitContainer.Panel1.Controls.Clear();
            int xSize = (int)nudX.Value;
            int ySize = (int)nudY.Value;
        }

    }
}
