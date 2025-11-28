namespace ProjetoGuisso1
{
    partial class Relatorio1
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
            panel1 = new Panel();
            lstClientesInadimplentes = new ListBox();
            lstCompraEfetivada = new ListBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(lstClientesInadimplentes);
            panel1.Controls.Add(lstCompraEfetivada);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(786, 438);
            panel1.TabIndex = 0;
            // 
            // lstClientesInadimplentes
            // 
            lstClientesInadimplentes.FormattingEnabled = true;
            lstClientesInadimplentes.ItemHeight = 15;
            lstClientesInadimplentes.Location = new Point(161, 13);
            lstClientesInadimplentes.Name = "lstClientesInadimplentes";
            lstClientesInadimplentes.Size = new Size(120, 94);
            lstClientesInadimplentes.TabIndex = 1;
            lstClientesInadimplentes.SelectedIndexChanged += lstClientesInadimplentes_SelectedIndexChanged;
            // 
            // lstCompraEfetivada
            // 
            lstCompraEfetivada.FormattingEnabled = true;
            lstCompraEfetivada.ItemHeight = 15;
            lstCompraEfetivada.Location = new Point(9, 13);
            lstCompraEfetivada.Name = "lstCompraEfetivada";
            lstCompraEfetivada.Size = new Size(120, 94);
            lstCompraEfetivada.TabIndex = 0;
            lstCompraEfetivada.SelectedIndexChanged += lstCompraEfetivada_SelectedIndexChanged;
            // 
            // Relatorio1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Relatorio1";
            Text = "Relatorio1";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ListBox lstCompraEfetivada;
        private ListBox lstClientesInadimplentes;
    }
}