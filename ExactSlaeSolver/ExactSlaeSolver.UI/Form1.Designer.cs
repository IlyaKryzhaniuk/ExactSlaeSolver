namespace ExactSlaeSolver.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.cmbMethods = new System.Windows.Forms.ComboBox();
            this.nudDimension = new System.Windows.Forms.NumericUpDown();
            this.btnSolve = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnAutoFill = new System.Windows.Forms.Button();
            this.btnSaveFile = new System.Windows.Forms.Button();
            this.nudPrecision = new System.Windows.Forms.NumericUpDown();
            this.lblPrecision = new System.Windows.Forms.Label();
            this.dgvMatrix = new System.Windows.Forms.DataGridView();
            this.dgvVector = new System.Windows.Forms.DataGridView();
            this.rtbResult = new System.Windows.Forms.RichTextBox();
            this.chart2x2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.nudDimension)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecision)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVector)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart2x2)).BeginInit();
            this.SuspendLayout();
            
            this.cmbMethods.Location = new System.Drawing.Point(12, 12);
            this.cmbMethods.Size = new System.Drawing.Size(180, 25);
            this.cmbMethods.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            
            this.nudDimension.Location = new System.Drawing.Point(200, 12);
            this.nudDimension.Minimum = 2;
            this.nudDimension.Maximum = 10;

            this.btnAutoFill.Location = new System.Drawing.Point(260, 11);
            this.btnAutoFill.Size = new System.Drawing.Size(80, 25);
            this.btnAutoFill.Text = "Заповнити";

            this.btnSolve.Location = new System.Drawing.Point(345, 11);
            this.btnSolve.Size = new System.Drawing.Size(85, 25);
            this.btnSolve.Text = "Розв'язати";
            this.btnSolve.BackColor = System.Drawing.Color.LightGreen;

            this.btnClear.Location = new System.Drawing.Point(435, 11);
            this.btnClear.Size = new System.Drawing.Size(75, 25);
            this.btnClear.Text = "Очистити";

            this.lblPrecision.Text = "Точність:";
            this.lblPrecision.Location = new System.Drawing.Point(515, 15);
            this.lblPrecision.AutoSize = true;

            this.nudPrecision.Location = new System.Drawing.Point(575, 12);
            this.nudPrecision.Maximum = 10;
            this.nudPrecision.Minimum = 0;
            this.nudPrecision.Size = new System.Drawing.Size(40, 25);
            
            this.btnSaveFile.Location = new System.Drawing.Point(620, 11);
            this.btnSaveFile.Size = new System.Drawing.Size(110, 25);
            this.btnSaveFile.Text = "Зберегти в .txt";

            this.dgvMatrix.Location = new System.Drawing.Point(12, 50);
            this.dgvMatrix.Size = new System.Drawing.Size(400, 250);
            this.dgvVector.Location = new System.Drawing.Point(420, 50);
            this.dgvVector.Size = new System.Drawing.Size(80, 250);
            
            this.rtbResult.Location = new System.Drawing.Point(12, 310);
            this.rtbResult.Size = new System.Drawing.Size(488, 240);
            this.rtbResult.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtbResult.ReadOnly = true;
            
            chartArea1.Name = "ChartArea1";
            chartArea1.AxisX.Crossing = 0;
            chartArea1.AxisY.Crossing = 0;
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea1.AxisX.LabelStyle.Format = "F0";
            chartArea1.AxisY.LabelStyle.Format = "F0";
            
            this.chart2x2.ChartAreas.Add(chartArea1);
            this.chart2x2.Location = new System.Drawing.Point(520, 50);
            this.chart2x2.Size = new System.Drawing.Size(450, 500);
            
            this.ClientSize = new System.Drawing.Size(984, 565);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { 
                this.chart2x2, this.rtbResult, this.dgvVector, this.dgvMatrix, 
                this.btnSaveFile, this.lblPrecision, this.nudPrecision, 
                this.btnClear, this.btnSolve, this.btnAutoFill, this.nudDimension, this.cmbMethods 
            });
            this.Name = "Form1";
            
            ((System.ComponentModel.ISupportInitialize)(this.nudDimension)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecision)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVector)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart2x2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbMethods;
        private System.Windows.Forms.NumericUpDown nudDimension;
        private System.Windows.Forms.Button btnSolve;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnAutoFill;
        private System.Windows.Forms.Button btnSaveFile;
        private System.Windows.Forms.NumericUpDown nudPrecision;
        private System.Windows.Forms.Label lblPrecision;
        private System.Windows.Forms.DataGridView dgvMatrix;
        private System.Windows.Forms.DataGridView dgvVector;
        private System.Windows.Forms.RichTextBox rtbResult;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart2x2;
    }
}