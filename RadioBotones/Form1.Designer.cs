namespace RadioBotones
{
    partial class Form1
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
            label1 = new Label();
            txtnombre = new TextBox();
            label2 = new Label();
            txtmonto = new TextBox();
            rdbsindescuento = new RadioButton();
            rdb10descuento = new RadioButton();
            rdb20descuento = new RadioButton();
            btncalcular = new Button();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label1.Location = new Point(12, 34);
            label1.Name = "label1";
            label1.Size = new Size(186, 25);
            label1.TabIndex = 0;
            label1.Text = "Nombre del cliente:";
            // 
            // txtnombre
            // 
            txtnombre.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtnombre.Location = new Point(229, 26);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(205, 33);
            txtnombre.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label2.Location = new Point(12, 113);
            label2.Name = "label2";
            label2.Size = new Size(178, 25);
            label2.TabIndex = 2;
            label2.Text = "Monto de compra:";
            // 
            // txtmonto
            // 
            txtmonto.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            txtmonto.Location = new Point(229, 105);
            txtmonto.Name = "txtmonto";
            txtmonto.Size = new Size(205, 33);
            txtmonto.TabIndex = 3;
            // 
            // rdbsindescuento
            // 
            rdbsindescuento.AutoSize = true;
            rdbsindescuento.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            rdbsindescuento.Location = new Point(25, 17);
            rdbsindescuento.Name = "rdbsindescuento";
            rdbsindescuento.Size = new Size(155, 29);
            rdbsindescuento.TabIndex = 4;
            rdbsindescuento.TabStop = true;
            rdbsindescuento.Text = "Sin descuento";
            rdbsindescuento.UseVisualStyleBackColor = true;
            rdbsindescuento.CheckedChanged += rdbsindescuento_CheckedChanged;
            // 
            // rdb10descuento
            // 
            rdb10descuento.AutoSize = true;
            rdb10descuento.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            rdb10descuento.Location = new Point(25, 53);
            rdb10descuento.Name = "rdb10descuento";
            rdb10descuento.Size = new Size(192, 29);
            rdb10descuento.TabIndex = 5;
            rdb10descuento.TabStop = true;
            rdb10descuento.Text = "10% de descuento";
            rdb10descuento.UseVisualStyleBackColor = true;
            // 
            // rdb20descuento
            // 
            rdb20descuento.AutoSize = true;
            rdb20descuento.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            rdb20descuento.Location = new Point(25, 89);
            rdb20descuento.Name = "rdb20descuento";
            rdb20descuento.Size = new Size(192, 29);
            rdb20descuento.TabIndex = 6;
            rdb20descuento.TabStop = true;
            rdb20descuento.Text = "20% de descuento";
            rdb20descuento.UseVisualStyleBackColor = true;
            rdb20descuento.CheckedChanged += rdb20descuento_CheckedChanged;
            // 
            // btncalcular
            // 
            btncalcular.Location = new Point(383, 179);
            btncalcular.Name = "btncalcular";
            btncalcular.Size = new Size(126, 52);
            btncalcular.TabIndex = 7;
            btncalcular.Text = "Calcular total";
            btncalcular.UseVisualStyleBackColor = true;
            btncalcular.Click += btncalcular_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdb20descuento);
            groupBox1.Controls.Add(rdb10descuento);
            groupBox1.Controls.Add(rdbsindescuento);
            groupBox1.Location = new Point(121, 149);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(215, 132);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Elija descuento";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(547, 338);
            Controls.Add(btncalcular);
            Controls.Add(groupBox1);
            Controls.Add(txtmonto);
            Controls.Add(label2);
            Controls.Add(txtnombre);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtnombre;
        private Label label2;
        private TextBox txtmonto;
        private RadioButton rdbsindescuento;
        private RadioButton rdb10descuento;
        private RadioButton rdb20descuento;
        private Button btncalcular;
        private GroupBox groupBox1;
    }
}
