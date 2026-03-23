namespace RadioBotones
{
    partial class CalculoNotaFinal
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
            label1 = new Label();
            label2 = new Label();
            txtestudiante = new TextBox();
            txtacumulativo = new TextBox();
            groupBox1 = new GroupBox();
            rbtpresencial = new RadioButton();
            rbtdistancia = new RadioButton();
            label3 = new Label();
            txtexamen = new TextBox();
            btncalcular = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label1.Location = new Point(34, 39);
            label1.Name = "label1";
            label1.Size = new Size(221, 25);
            label1.TabIndex = 0;
            label1.Text = "Nombre del estudiante:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label2.Location = new Point(34, 101);
            label2.Name = "label2";
            label2.Size = new Size(173, 25);
            label2.TabIndex = 1;
            label2.Text = "Nota acumulativa:";
            // 
            // txtestudiante
            // 
            txtestudiante.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtestudiante.Location = new Point(261, 36);
            txtestudiante.Name = "txtestudiante";
            txtestudiante.Size = new Size(180, 33);
            txtestudiante.TabIndex = 3;
            // 
            // txtacumulativo
            // 
            txtacumulativo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtacumulativo.Location = new Point(261, 93);
            txtacumulativo.Name = "txtacumulativo";
            txtacumulativo.Size = new Size(180, 33);
            txtacumulativo.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbtdistancia);
            groupBox1.Controls.Add(rbtpresencial);
            groupBox1.Location = new Point(34, 206);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 108);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Jornada";
            // 
            // rbtpresencial
            // 
            rbtpresencial.AutoSize = true;
            rbtpresencial.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            rbtpresencial.Location = new Point(6, 12);
            rbtpresencial.Name = "rbtpresencial";
            rbtpresencial.Size = new Size(119, 29);
            rbtpresencial.TabIndex = 0;
            rbtpresencial.TabStop = true;
            rbtpresencial.Text = "Presencial";
            rbtpresencial.UseVisualStyleBackColor = true;
            // 
            // rbtdistancia
            // 
            rbtdistancia.AutoSize = true;
            rbtdistancia.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            rbtdistancia.Location = new Point(6, 65);
            rbtdistancia.Name = "rbtdistancia";
            rbtdistancia.Size = new Size(110, 29);
            rbtdistancia.TabIndex = 1;
            rbtdistancia.TabStop = true;
            rbtdistancia.Text = "Distancia";
            rbtdistancia.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label3.Location = new Point(34, 163);
            label3.Name = "label3";
            label3.Size = new Size(87, 25);
            label3.TabIndex = 2;
            label3.Text = "Examen:";
            label3.Click += label3_Click;
            // 
            // txtexamen
            // 
            txtexamen.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtexamen.Location = new Point(261, 155);
            txtexamen.Name = "txtexamen";
            txtexamen.Size = new Size(180, 33);
            txtexamen.TabIndex = 5;
            // 
            // btncalcular
            // 
            btncalcular.Location = new Point(297, 231);
            btncalcular.Name = "btncalcular";
            btncalcular.Size = new Size(130, 52);
            btncalcular.TabIndex = 7;
            btncalcular.Text = "Calcular resultado";
            btncalcular.UseVisualStyleBackColor = true;
            btncalcular.Click += btncalcular_Click;
            // 
            // CalculoNotaFinal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(521, 353);
            Controls.Add(btncalcular);
            Controls.Add(groupBox1);
            Controls.Add(txtexamen);
            Controls.Add(txtacumulativo);
            Controls.Add(txtestudiante);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CalculoNotaFinal";
            Text = "CalculoNotaFinal";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtestudiante;
        private TextBox txtacumulativo;
        private GroupBox groupBox1;
        private RadioButton rbtdistancia;
        private RadioButton rbtpresencial;
        private Label label3;
        private TextBox txtexamen;
        private Button btncalcular;
    }
}