namespace A_Star_Pathfind_Test
{
    public partial class MainForm : Form
    {
        private List<List<Label>> gridLabels = new List<List<Label>>();
        private List<List<Node>> gridNodes = new List<List<Node>>();
        private int boxSize = 50;

        public MainForm()
        {
            InitializeComponent();
            CreateGrid();
        }
        private void CreateGrid()
        {
            SplitContainer.Panel1.Controls.Clear();
            gridLabels.Clear();
            gridNodes.Clear();

            int xSize = (int)nudX.Value;
            int ySize = (int)nudY.Value;
            for (int y = 0; y < ySize; y++)
            {
                List<Label> rowLabels = new List<Label>();
                List<Node> rowNodes = new List<Node>();
                for (int x = 0; x < xSize; x++)
                {
                    Label label = new Label();
                    label.BorderStyle = BorderStyle.FixedSingle;
                    label.Width = boxSize;
                    label.Height = boxSize;
                    label.Location = new Point(x * boxSize, y * boxSize);
                    label.BackColor = Color.White;
                    label.Click += (s, ev) => Label_Click(label, ev);
                    SplitContainer.Panel1.Controls.Add(label);
                    rowLabels.Add(label);
                    rowNodes.Add(new Node());
                }
                gridLabels.Add(rowLabels);
                gridNodes.Add(rowNodes);
            }
        }
        private void Label_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Label clicked at position: {((Label)sender).Location.X / boxSize}, {((Label)sender).Location.Y / boxSize}");
        }

        private void nudX_ValueChanged(object sender, EventArgs e)
        {
            CreateGrid();
        }

        private void nudY_ValueChanged(object sender, EventArgs e)
        {
            CreateGrid();
        }
    }
}
