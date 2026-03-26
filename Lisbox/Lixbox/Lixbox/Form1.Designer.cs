namespace Lixbox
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
            cmbContinente = new ComboBox();
            btAgg = new Button();
            btcargar = new Button();
            btBorrar = new Button();
            lstLista = new ListBox();
            Lstpais = new ListBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // cmbContinente
            // 
            cmbContinente.FormattingEnabled = true;
            cmbContinente.Location = new Point(196, 141);
            cmbContinente.Name = "cmbContinente";
            cmbContinente.Size = new Size(181, 28);
            cmbContinente.TabIndex = 0;
            // 
            // btAgg
            // 
            btAgg.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btAgg.Location = new Point(404, 136);
            btAgg.Name = "btAgg";
            btAgg.Size = new Size(129, 37);
            btAgg.TabIndex = 1;
            btAgg.Text = "Agregar";
            btAgg.UseVisualStyleBackColor = true;
            btAgg.Click += btAgg_Click;
            // 
            // btcargar
            // 
            btcargar.BackColor = SystemColors.GrayText;
            btcargar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btcargar.Location = new Point(314, 218);
            btcargar.Name = "btcargar";
            btcargar.Size = new Size(129, 37);
            btcargar.TabIndex = 2;
            btcargar.Text = "Cargar";
            btcargar.UseVisualStyleBackColor = false;
            btcargar.Click += btcargar_Click;
            // 
            // btBorrar
            // 
            btBorrar.BackColor = SystemColors.AppWorkspace;
            btBorrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btBorrar.Location = new Point(314, 281);
            btBorrar.Name = "btBorrar";
            btBorrar.Size = new Size(129, 37);
            btBorrar.TabIndex = 3;
            btBorrar.Text = "Borrar";
            btBorrar.UseVisualStyleBackColor = false;
            btBorrar.Click += btBorrar_Click;
            // 
            // lstLista
            // 
            lstLista.BackColor = SystemColors.ScrollBar;
            lstLista.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstLista.FormattingEnabled = true;
            lstLista.Location = new Point(504, 207);
            lstLista.Name = "lstLista";
            lstLista.Size = new Size(186, 116);
            lstLista.TabIndex = 4;
            // 
            // Lstpais
            // 
            Lstpais.BackColor = SystemColors.ScrollBar;
            Lstpais.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lstpais.FormattingEnabled = true;
            Lstpais.Location = new Point(70, 207);
            Lstpais.Name = "Lstpais";
            Lstpais.Size = new Size(186, 116);
            Lstpais.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(70, 145);
            label1.Name = "label1";
            label1.Size = new Size(116, 28);
            label1.TabIndex = 6;
            label1.Text = "Continente";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(Lstpais);
            Controls.Add(lstLista);
            Controls.Add(btBorrar);
            Controls.Add(btcargar);
            Controls.Add(btAgg);
            Controls.Add(cmbContinente);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbContinente;
        private Button btAgg;
        private Button btcargar;
        private Button btBorrar;
        private ListBox lstLista;
        private ListBox Lstpais;
        private Label label1;
    }
}
