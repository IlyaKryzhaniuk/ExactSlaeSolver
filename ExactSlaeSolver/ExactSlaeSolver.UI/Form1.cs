using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ExactSlaeSolver.Core.Models;
using ExactSlaeSolver.Core.Methods;
using ExactSlaeSolver.Core.Services;

namespace ExactSlaeSolver.UI
{
    public partial class Form1 : Form
    {
        private SlaeAnalyzer _analyzer;
        private double[] _lastSolution; 

        public Form1()
        {
            InitializeComponent();
            _analyzer = new SlaeAnalyzer();
            InitializeCustomUI();
        }

        private void InitializeCustomUI()
        {
            this.Text = "СЛАР";

            cmbMethods.Items.Clear();
            cmbMethods.Items.AddRange(new string[] { 
                "Класичний метод Гаусса",
                "Метод Жордана-Гаусса",
                "Матричний метод"
            });
            cmbMethods.SelectedIndex = 0;

            nudDimension.ValueChanged += NudDimension_ValueChanged;
            btnSolve.Click += BtnSolve_Click;
            btnClear.Click += BtnClear_Click;
            btnAutoFill.Click += BtnAutoFill_Click;
            btnSaveFile.Click += BtnSaveFile_Click;

            this.Click += (s, e) => ClearGridsSelection();
            dgvMatrix.EditingControlShowing += DataGridView_EditingControlShowing;
            dgvVector.EditingControlShowing += DataGridView_EditingControlShowing;
            
            dgvMatrix.KeyDown += DataGridView_KeyDown;
            dgvVector.KeyDown += DataGridView_KeyDown;

            nudDimension.Value = 2;
            SetupGrids(2);
            nudPrecision.Value = 4; 
        }

        private void ClearGridsSelection()
        {
            dgvMatrix.ClearSelection();
            dgvVector.ClearSelection();
            this.ActiveControl = null;
        }

        private void SetupGrids(int n)
        {
            dgvMatrix.Columns.Clear();
            dgvVector.Columns.Clear();
            dgvMatrix.RowHeadersVisible = false;
            dgvVector.RowHeadersVisible = false;
            dgvMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVector.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMatrix.AllowUserToAddRows = false;
            dgvVector.AllowUserToAddRows = false;

            for (int i = 0; i < n; i++)
            {
                var col = new DataGridViewTextBoxColumn { Name = $"x{i + 1}", HeaderText = $"x{i + 1}", SortMode = DataGridViewColumnSortMode.NotSortable };
                dgvMatrix.Columns.Add(col);
            }
            
            var vCol = new DataGridViewTextBoxColumn { Name = "B", HeaderText = "B", SortMode = DataGridViewColumnSortMode.NotSortable };
            dgvVector.Columns.Add(vCol);

            dgvMatrix.Rows.Add(n);
            dgvVector.Rows.Add(n);

            chart2x2.Visible = (n == 2);
            if (chart2x2.Visible) chart2x2.Series.Clear();
        }

        private void NudDimension_ValueChanged(object sender, EventArgs e) => SetupGrids((int)nudDimension.Value);

        private void DataGridView_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox tb)
            {
                tb.KeyPress -= Cell_KeyPress;
                tb.KeyPress += Cell_KeyPress;
            }
        }

        private void Cell_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && 
                e.KeyChar != ',' && e.KeyChar != '.' && e.KeyChar != '-' &&
                e.KeyChar != 'e' && e.KeyChar != 'E' && e.KeyChar != '+')
            {
                e.Handled = true;
            }
        }
        
        private void DataGridView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V)
            {
                DataGridView dgv = sender as DataGridView;
                try
                {
                    string text = Clipboard.GetText();
                    string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    int row = dgv.CurrentCell?.RowIndex ?? 0;
                    int col = dgv.CurrentCell?.ColumnIndex ?? 0;

                    foreach (string line in lines)
                    {
                        if (row < dgv.RowCount)
                        {
                            string[] cells = line.Split('\t');
                            for (int i = 0; i < cells.Length; i++)
                            {
                                if (col + i < dgv.ColumnCount)
                                    dgv[col + i, row].Value = cells[i].Trim();
                            }
                            row++;
                        }
                    }
                }
                catch { }
                e.Handled = true;
            }
        }
        
        private double ParseCellValue(object cellValue)
        {
            string val = cellValue?.ToString()?.Replace(',', '.') ?? "0";
            if (double.TryParse(val, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double result))
                return result;
            return 0;
        }
        
        private bool ValidateOrdersOfMagnitude(double[,] A, double[] B)
        {
            double maxVal = 0;
            double minVal = double.MaxValue;
            int n = B.Length;

            for (int i = 0; i < n; i++)
            {
                double absB = Math.Abs(B[i]);
                if (absB > 0) 
                {
                    if (absB > maxVal) maxVal = absB;
                    if (absB < minVal) minVal = absB;
                }

                for (int j = 0; j < n; j++)
                {
                    double absA = Math.Abs(A[i, j]);
                    if (absA > 0)
                    {
                        if (absA > maxVal) maxVal = absA;
                        if (absA < minVal) minVal = absA;
                    }
                }
            }

            if (minVal == double.MaxValue) return true;

            if ((maxVal / minVal) > 1e12)
            {
                MessageBox.Show("Помилка вхідних даних: різниця між найбільшим та найменшим (ненульовим) " +
                                "числами в системі перевищує 12 порядків.\n\n" +
                                "Це призведе до катастрофічної втрати точності під час обчислень через " +
                                "обмеження типу double. Будь ласка, нормалізуйте рівняння.", 
                    "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BtnSolve_Click(object sender, EventArgs e)
        {
            ClearGridsSelection();
            rtbResult.Clear();
            _lastSolution = null; 
            int n = (int)nudDimension.Value;
            int p = (int)nudPrecision.Value;

            try
            {
                double[,] matrix = GetMatrixFromGrid(n);
                double[] vector = GetVectorFromGrid(n);

                bool allZero = true;
                foreach (var v in matrix) if (v != 0) { allZero = false; break; }
                if (allZero) { MessageBox.Show("Будь ласка, введіть дані у матрицю."); return; }

                if (!ValidateOrdersOfMagnitude(matrix, vector))
                {
                    return; 
                }

                ISlaeMethod method = cmbMethods.SelectedIndex switch {
                    0 => new GaussMethod(),
                    1 => new GaussJordanMethod(),
                    2 => new MatrixMethod(),
                    _ => new GaussMethod()
                };

                SolutionResult result = method.Solve(matrix, vector);
                _lastSolution = result.X; 
                bool isCorrect = _analyzer.VerifySolution(matrix, vector, result.X);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"РОЗВ'ЯЗАННЯ СЛАР (Розмірність {n}x{n})");
                sb.AppendLine(new string('-', 40));
                sb.AppendLine($"Метод: {result.MethodUsed}");
                sb.AppendLine($"Складність: {result.ComplexitySteps} опер.");
                sb.AppendLine($"Точність округлення: {p} знаків");
                sb.AppendLine("\nВектор розв'язків X:");
                for (int i = 0; i < result.X.Length; i++) sb.AppendLine($"X[{i + 1}] = {Math.Round(result.X[i], p)}");
                sb.AppendLine($"\nСтатус перевірки: {(isCorrect ? "Ax = B підтверджено" : "Помилка точності")}");
                rtbResult.Text = sb.ToString();

                if (n == 2) DrawGraph(matrix, vector);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawGraph(double[,] A, double[] B)
        {
            chart2x2.Series.Clear();
            for (int i = 0; i < 2; i++)
            {
                Series s = new Series($"Рівняння {i + 1}") { ChartType = SeriesChartType.Line, BorderWidth = 3 };
                if (i == 0) s.Color = Color.DodgerBlue;
                else s.Color = Color.Firebrick;
                var pts = _analyzer.GetLinePoints(A[i, 0], A[i, 1], B[i]);
                s.Points.AddXY(pts.Item1.Item1, pts.Item1.Item2);
                s.Points.AddXY(pts.Item2.Item1, pts.Item2.Item2);
                chart2x2.Series.Add(s);
            }
        }

        private double[,] GetMatrixFromGrid(int n)
        {
            dgvMatrix.EndEdit();
            double[,] matrix = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++) 
                    matrix[i, j] = ParseCellValue(dgvMatrix.Rows[i].Cells[j].Value);
            return matrix;
        }

        private double[] GetVectorFromGrid(int n)
        {
            dgvVector.EndEdit();
            double[] vector = new double[n];
            for (int i = 0; i < n; i++) 
                vector[i] = ParseCellValue(dgvVector.Rows[i].Cells[0].Value);
            return vector;
        }

        private void BtnAutoFill_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int n = (int)nudDimension.Value;
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) dgvMatrix.Rows[i].Cells[j].Value = rnd.Next(-10, 10);
                dgvVector.Rows[i].Cells[0].Value = rnd.Next(-10, 20);
            }
        }

        private void BtnSaveFile_Click(object sender, EventArgs e)
        {
            if (_lastSolution == null)
            {
                MessageBox.Show("Спочатку розв'яжіть систему, щоб було що зберігати!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog { Filter = "Текстові файли (*.txt)|*.txt", FileName = "Slae_Results.txt" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int n = (int)nudDimension.Value;
                    int p = (int)nudPrecision.Value;
                    
                    double[,] A = GetMatrixFromGrid(n);
                    double[] B = GetVectorFromGrid(n);

                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Матриця A та вектор B:");
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < n; j++) 
                            sb.Append(Math.Round(A[i, j], p).ToString() + "\t");
                        
                        sb.Append("| " + Math.Round(B[i], p).ToString());
                        sb.AppendLine();
                    }

                    sb.AppendLine("\nРезультат X:");
                    sb.AppendLine(string.Join(" ", _lastSolution.Select(x => Math.Round(x, p).ToString())));
                    
                    File.WriteAllText(sfd.FileName, sb.ToString());
                    MessageBox.Show("Матрицю та результати успішно збережено!", "Збереження", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка при збереженні: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            SetupGrids((int)nudDimension.Value);
            rtbResult.Clear();
            chart2x2.Series.Clear();
            _lastSolution = null;
            ClearGridsSelection();
        }
    }
}