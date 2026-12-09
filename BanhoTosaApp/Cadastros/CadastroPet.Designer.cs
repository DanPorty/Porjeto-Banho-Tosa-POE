namespace BanhoTosaApp.Cadastros
{
    partial class CadastroPet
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
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtEspecie = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cmbPorte = new ReaLTaiizor.Controls.MaterialComboBox();
            cmbDono = new ReaLTaiizor.Controls.MaterialComboBox();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();
            //
            // tabPageCadastro
            //
            tabPageCadastro.Controls.Add(cmbDono);
            tabPageCadastro.Controls.Add(cmbPorte);
            tabPageCadastro.Controls.Add(txtEspecie);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Size = new Size(786, 418);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(txtEspecie, 0);
            tabPageCadastro.Controls.SetChildIndex(cmbPorte, 0);
            tabPageCadastro.Controls.SetChildIndex(cmbDono, 0);
            //
            // tabControlCadastro
            //
            tabControlCadastro.Size = new Size(794, 451);
            //
            // txtNome
            //
            txtNome.AnimateReadOnly = false;
            txtNome.AutoCompleteMode = AutoCompleteMode.None;
            txtNome.AutoCompleteSource = AutoCompleteSource.None;
            txtNome.BackgroundImageLayout = ImageLayout.None;
            txtNome.CharacterCasing = CharacterCasing.Normal;
            txtNome.Depth = 0;
            txtNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNome.HideSelection = true;
            txtNome.Hint = "Nome";
            txtNome.LeadingIcon = null;
            txtNome.Location = new Point(20, 100);
            txtNome.MaxLength = 100;
            txtNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNome.Name = "txtNome";
            txtNome.PasswordChar = '\0';
            txtNome.PrefixSuffixText = null;
            txtNome.ReadOnly = false;
            txtNome.RightToLeft = RightToLeft.No;
            txtNome.SelectedText = "";
            txtNome.SelectionLength = 0;
            txtNome.SelectionStart = 0;
            txtNome.ShortcutsEnabled = true;
            txtNome.Size = new Size(520, 48);
            txtNome.TabIndex = 4;
            txtNome.TabStop = false;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            //
            // txtEspecie
            //
            txtEspecie.AnimateReadOnly = false;
            txtEspecie.AutoCompleteMode = AutoCompleteMode.None;
            txtEspecie.AutoCompleteSource = AutoCompleteSource.None;
            txtEspecie.BackgroundImageLayout = ImageLayout.None;
            txtEspecie.CharacterCasing = CharacterCasing.Normal;
            txtEspecie.Depth = 0;
            txtEspecie.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEspecie.HideSelection = true;
            txtEspecie.Hint = "Espécie";
            txtEspecie.LeadingIcon = null;
            txtEspecie.Location = new Point(20, 170);
            txtEspecie.MaxLength = 50;
            txtEspecie.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEspecie.Name = "txtEspecie";
            txtEspecie.PasswordChar = '\0';
            txtEspecie.PrefixSuffixText = null;
            txtEspecie.ReadOnly = false;
            txtEspecie.RightToLeft = RightToLeft.No;
            txtEspecie.SelectedText = "";
            txtEspecie.SelectionLength = 0;
            txtEspecie.SelectionStart = 0;
            txtEspecie.ShortcutsEnabled = true;
            txtEspecie.Size = new Size(250, 48);
            txtEspecie.TabIndex = 5;
            txtEspecie.TabStop = false;
            txtEspecie.TextAlign = HorizontalAlignment.Left;
            txtEspecie.TrailingIcon = null;
            txtEspecie.UseSystemPasswordChar = false;
            //
            // cmbPorte
            //
            cmbPorte.AutoResize = false;
            cmbPorte.BackColor = Color.FromArgb(255, 255, 255);
            cmbPorte.Depth = 0;
            cmbPorte.DrawMode = DrawMode.OwnerDrawVariable;
            cmbPorte.DropDownHeight = 218;
            cmbPorte.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPorte.DropDownWidth = 121;
            cmbPorte.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbPorte.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbPorte.FormattingEnabled = true;
            cmbPorte.Hint = "Porte";
            cmbPorte.IntegralHeight = false;
            cmbPorte.ItemHeight = 43;
            cmbPorte.Location = new Point(290, 170);
            cmbPorte.MaxDropDownItems = 4;
            cmbPorte.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbPorte.Name = "cmbPorte";
            cmbPorte.Size = new Size(250, 49);
            cmbPorte.StartIndex = 0;
            cmbPorte.TabIndex = 6;
            //
            // cmbDono
            //
            cmbDono.AutoResize = false;
            cmbDono.BackColor = Color.FromArgb(255, 255, 255);
            cmbDono.Depth = 0;
            cmbDono.DrawMode = DrawMode.OwnerDrawVariable;
            cmbDono.DropDownHeight = 218;
            cmbDono.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDono.DropDownWidth = 121;
            cmbDono.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbDono.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbDono.FormattingEnabled = true;
            cmbDono.Hint = "Dono";
            cmbDono.IntegralHeight = false;
            cmbDono.ItemHeight = 43;
            cmbDono.Location = new Point(20, 240);
            cmbDono.MaxDropDownItems = 4;
            cmbDono.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbDono.Name = "cmbDono";
            cmbDono.Size = new Size(520, 49);
            cmbDono.StartIndex = 0;
            cmbDono.TabIndex = 7;
            //
            // CadastroPet
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 533);
            Location = new Point(0, 0);
            Name = "CadastroPet";
            Text = "Cadastro de Pet";
            tabPageCadastro.ResumeLayout(false);
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEspecie;
        private ReaLTaiizor.Controls.MaterialComboBox cmbPorte;
        private ReaLTaiizor.Controls.MaterialComboBox cmbDono;
    }
}
