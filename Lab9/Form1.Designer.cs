namespace Lab9;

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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        checkDrink = new System.Windows.Forms.CheckBox();
        radioSushi = new System.Windows.Forms.RadioButton();
        radioBurger = new System.Windows.Forms.RadioButton();
        button1 = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        labelResult = new System.Windows.Forms.Label();
        checkFile = new System.Windows.Forms.CheckBox();
        radioPizza = new System.Windows.Forms.RadioButton();
        label2 = new System.Windows.Forms.Label();
        textFood = new System.Windows.Forms.TextBox();
        textDrink = new System.Windows.Forms.TextBox();
        label3 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // checkDrink
        // 
        checkDrink.Location = new System.Drawing.Point(55, 233);
        checkDrink.Name = "checkDrink";
        checkDrink.Size = new System.Drawing.Size(163, 50);
        checkDrink.TabIndex = 0;
        checkDrink.Text = "Напій 40 грн";
        checkDrink.UseVisualStyleBackColor = true;
        // 
        // radioSushi
        // 
        radioSushi.Location = new System.Drawing.Point(55, 140);
        radioSushi.Name = "radioSushi";
        radioSushi.Size = new System.Drawing.Size(169, 47);
        radioSushi.TabIndex = 2;
        radioSushi.TabStop = true;
        radioSushi.Text = "Суші 200 грн";
        radioSushi.UseVisualStyleBackColor = true;
        // 
        // radioBurger
        // 
        radioBurger.Location = new System.Drawing.Point(55, 193);
        radioBurger.Name = "radioBurger";
        radioBurger.Size = new System.Drawing.Size(165, 44);
        radioBurger.TabIndex = 3;
        radioBurger.TabStop = true;
        radioBurger.Text = "Бургер 120 грн";
        radioBurger.UseVisualStyleBackColor = true;
        // 
        // button1
        // 
        button1.BackColor = System.Drawing.Color.Bisque;
        button1.Location = new System.Drawing.Point(90, 280);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(213, 50);
        button1.TabIndex = 4;
        button1.Text = "Розрахувати";
        button1.UseVisualStyleBackColor = false;
        button1.Click += button1_Click;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Showcard Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.Plum;
        label1.Location = new System.Drawing.Point(197, 25);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(419, 44);
        label1.TabIndex = 5;
        label1.Text = "Виберіть те що бажаєте замовити";
        // 
        // labelResult
        // 
        labelResult.ForeColor = System.Drawing.Color.SeaGreen;
        labelResult.Location = new System.Drawing.Point(370, 373);
        labelResult.Name = "labelResult";
        labelResult.Size = new System.Drawing.Size(258, 23);
        labelResult.TabIndex = 7;
        labelResult.Text = "label2";
        // 
        // checkFile
        // 
        checkFile.Location = new System.Drawing.Point(419, 293);
        checkFile.Name = "checkFile";
        checkFile.Size = new System.Drawing.Size(229, 26);
        checkFile.TabIndex = 8;
        checkFile.Text = "Розрахувати з файлу";
        checkFile.UseVisualStyleBackColor = true;
        // 
        // radioPizza
        // 
        radioPizza.Location = new System.Drawing.Point(55, 75);
        radioPizza.Name = "radioPizza";
        radioPizza.Size = new System.Drawing.Size(120, 59);
        radioPizza.TabIndex = 9;
        radioPizza.TabStop = true;
        radioPizza.Text = "Піцца 150рн";
        radioPizza.UseVisualStyleBackColor = true;
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(41, 373);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(248, 23);
        label2.TabIndex = 10;
        label2.Text = "Вартість замовлення:";
        // 
        // textFood
        // 
        textFood.Location = new System.Drawing.Point(552, 91);
        textFood.Name = "textFood";
        textFood.Size = new System.Drawing.Size(178, 27);
        textFood.TabIndex = 11;
        // 
        // textDrink
        // 
        textDrink.Location = new System.Drawing.Point(552, 126);
        textDrink.Name = "textDrink";
        textDrink.Size = new System.Drawing.Size(178, 27);
        textDrink.TabIndex = 12;
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(370, 91);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(162, 24);
        label3.TabIndex = 13;
        label3.Text = "pizza/sushi/burger";
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(370, 126);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(139, 29);
        label4.TabIndex = 14;
        label4.Text = "drink/nodrink";
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(textDrink);
        Controls.Add(textFood);
        Controls.Add(label2);
        Controls.Add(radioPizza);
        Controls.Add(checkFile);
        Controls.Add(labelResult);
        Controls.Add(label1);
        Controls.Add(button1);
        Controls.Add(radioBurger);
        Controls.Add(radioSushi);
        Controls.Add(checkDrink);
        Text = "Form1";
        Click += button1_Click;
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label label4;

    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.TextBox textFood;

    private System.Windows.Forms.TextBox textDrink;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.RadioButton radioPizza;

    private System.Windows.Forms.CheckBox checkFile;

    private System.Windows.Forms.Label labelResult;

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.RadioButton radioSushi;
    private System.Windows.Forms.RadioButton radioBurger;

    private System.Windows.Forms.CheckBox checkDrink;

    #endregion
}