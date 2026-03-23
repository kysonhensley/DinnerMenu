namespace DinnerMenu
{
    partial class DinnerMenuForm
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
            ExitButton = new Button();
            PizzaButton = new Button();
            CheeseburgerButton = new Button();
            AlfredoPastaButton = new Button();
            InfoLabel = new Label();
            TitleLabel = new Label();
            SuspendLayout();
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(631, 366);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(157, 72);
            ExitButton.TabIndex = 0;
            ExitButton.Text = "&Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // PizzaButton
            // 
            PizzaButton.Location = new Point(12, 366);
            PizzaButton.Name = "PizzaButton";
            PizzaButton.Size = new Size(152, 72);
            PizzaButton.TabIndex = 1;
            PizzaButton.Text = "Pizza";
            PizzaButton.UseVisualStyleBackColor = true;
            PizzaButton.Click += PizzaButton_Click;
            // 
            // CheeseburgerButton
            // 
            CheeseburgerButton.Location = new Point(170, 366);
            CheeseburgerButton.Name = "CheeseburgerButton";
            CheeseburgerButton.Size = new Size(156, 72);
            CheeseburgerButton.TabIndex = 2;
            CheeseburgerButton.Text = "Cheeseburger";
            CheeseburgerButton.UseVisualStyleBackColor = true;
            CheeseburgerButton.Click += CheeseburgerButton_Click;
            // 
            // AlfredoPastaButton
            // 
            AlfredoPastaButton.Location = new Point(332, 366);
            AlfredoPastaButton.Name = "AlfredoPastaButton";
            AlfredoPastaButton.Size = new Size(158, 72);
            AlfredoPastaButton.TabIndex = 3;
            AlfredoPastaButton.Text = "Alfredo Pasta";
            AlfredoPastaButton.UseVisualStyleBackColor = true;
            AlfredoPastaButton.Click += AlfredoPastaButton_Click;
            // 
            // InfoLabel
            // 
            InfoLabel.AutoSize = true;
            InfoLabel.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InfoLabel.Location = new Point(84, 131);
            InfoLabel.Name = "InfoLabel";
            InfoLabel.Size = new Size(0, 22);
            InfoLabel.TabIndex = 4;
            InfoLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // TitleLabel
            // 
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Times New Roman", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TitleLabel.Location = new Point(294, 33);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(0, 42);
            TitleLabel.TabIndex = 5;
            TitleLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // DinnerMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TitleLabel);
            Controls.Add(InfoLabel);
            Controls.Add(AlfredoPastaButton);
            Controls.Add(CheeseburgerButton);
            Controls.Add(PizzaButton);
            Controls.Add(ExitButton);
            Name = "DinnerMenuForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ExitButton;
        private Button PizzaButton;
        private Button CheeseburgerButton;
        private Button AlfredoPastaButton;
        private Label InfoLabel;
        private Label TitleLabel;
    }
}
