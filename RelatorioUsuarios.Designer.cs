namespace ProjetoGuisso1
{
    partial class RelatorioUsuarios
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
            pnlRelatorioUsuarios = new Panel();
            lstUsuarios = new ListBox();
            lstDados = new ListBox();
            pnlRelatorioUsuarios.SuspendLayout();
            SuspendLayout();
            // 
            // pnlRelatorioUsuarios
            // 
            pnlRelatorioUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlRelatorioUsuarios.Controls.Add(lstUsuarios);
            pnlRelatorioUsuarios.Controls.Add(lstDados);
            pnlRelatorioUsuarios.Location = new Point(12, 12);
            pnlRelatorioUsuarios.Name = "pnlRelatorioUsuarios";
            pnlRelatorioUsuarios.Size = new Size(513, 283);
            pnlRelatorioUsuarios.TabIndex = 0;
            // 
            // lstUsuarios
            // 
            lstUsuarios.FormattingEnabled = true;
            lstUsuarios.ItemHeight = 15;
            lstUsuarios.Location = new Point(3, 3);
            lstUsuarios.Name = "lstUsuarios";
            lstUsuarios.Size = new Size(253, 274);
            lstUsuarios.TabIndex = 2;
            lstUsuarios.SelectedIndexChanged += lstUsuarios_SelectedIndexChanged;
            // 
            // lstDados
            // 
            lstDados.FormattingEnabled = true;
            lstDados.ItemHeight = 15;
            lstDados.Location = new Point(261, 3);
            lstDados.Name = "lstDados";
            lstDados.Size = new Size(249, 274);
            lstDados.TabIndex = 1;
            // 
            // RelatorioUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(537, 307);
            Controls.Add(pnlRelatorioUsuarios);
            Name = "RelatorioUsuarios";
            Text = "RelatorioUsuarios";
            pnlRelatorioUsuarios.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlRelatorioUsuarios;
        private ListBox lstDados;
        private ListBox lstUsuarios;
    }
}