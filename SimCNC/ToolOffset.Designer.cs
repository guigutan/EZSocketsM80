namespace SimCNC
{
    partial class ToolOffset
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
            this.dgvToolOffset = new System.Windows.Forms.DataGridView();
            this.clmDiameterWear = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmLengthWear = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lcmLength = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmToolNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GBTool = new System.Windows.Forms.GroupBox();
            this.tbToolNum = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvToolOffset)).BeginInit();
            this.GBTool.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvToolOffset
            // 
            this.dgvToolOffset.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvToolOffset.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvToolOffset.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmToolNo,
            this.lcmLength,
            this.clmLengthWear,
            this.clmDiameter,
            this.clmDiameterWear});
            this.dgvToolOffset.Location = new System.Drawing.Point(4, 18);
            this.dgvToolOffset.Margin = new System.Windows.Forms.Padding(4);
            this.dgvToolOffset.Name = "dgvToolOffset";
            this.dgvToolOffset.RowTemplate.Height = 23;
            this.dgvToolOffset.Size = new System.Drawing.Size(1179, 245);
            this.dgvToolOffset.TabIndex = 6;
            // 
            // clmDiameterWear
            // 
            this.clmDiameterWear.HeaderText = "直径磨损";
            this.clmDiameterWear.Name = "clmDiameterWear";
            // 
            // clmDiameter
            // 
            this.clmDiameter.HeaderText = "直径";
            this.clmDiameter.Name = "clmDiameter";
            // 
            // clmLengthWear
            // 
            this.clmLengthWear.HeaderText = "长度磨损";
            this.clmLengthWear.Name = "clmLengthWear";
            // 
            // lcmLength
            // 
            this.lcmLength.HeaderText = "长度";
            this.lcmLength.Name = "lcmLength";
            // 
            // clmToolNo
            // 
            this.clmToolNo.HeaderText = "刀偏号";
            this.clmToolNo.Name = "clmToolNo";
            // 
            // GBTool
            // 
            this.GBTool.Controls.Add(this.dgvToolOffset);
            this.GBTool.Location = new System.Drawing.Point(4, 30);
            this.GBTool.Name = "GBTool";
            this.GBTool.Size = new System.Drawing.Size(1190, 285);
            this.GBTool.TabIndex = 0;
            this.GBTool.TabStop = false;
            this.GBTool.Paint += new System.Windows.Forms.PaintEventHandler(this.GBTool_Paint);
            // 
            // tbToolNum
            // 
            this.tbToolNum.Location = new System.Drawing.Point(948, 6);
            this.tbToolNum.Margin = new System.Windows.Forms.Padding(4);
            this.tbToolNum.Name = "tbToolNum";
            this.tbToolNum.Size = new System.Drawing.Size(116, 25);
            this.tbToolNum.TabIndex = 122;
            this.tbToolNum.Text = "24";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(854, 12);
            this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(90, 15);
            this.label28.TabIndex = 121;
            this.label28.Text = "有效刀具数:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1087, 5);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 29);
            this.button1.TabIndex = 123;
            this.button1.Text = "刷新刀具";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ToolOffset
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1198, 297);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tbToolNum);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.GBTool);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ToolOffset";
            this.Text = "刀补信息";
            this.Load += new System.EventHandler(this.ToolOffset_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvToolOffset)).EndInit();
            this.GBTool.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvToolOffset;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmToolNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn lcmLength;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmLengthWear;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDiameter;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDiameterWear;
        private System.Windows.Forms.GroupBox GBTool;
        private System.Windows.Forms.TextBox tbToolNum;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Button button1;

    }
}