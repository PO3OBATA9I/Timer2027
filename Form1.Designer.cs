namespace Timer
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label9 = new System.Windows.Forms.Label();
            this.stopwatchTimeLeft = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.stopwatchClear = new System.Windows.Forms.Button();
            this.stopwatchReset = new System.Windows.Forms.Button();
            this.stopwatchRecord = new System.Windows.Forms.Button();
            this.stopwatchStop = new System.Windows.Forms.Button();
            this.stopwatchStart = new System.Windows.Forms.Button();
            this.stopwatchResult = new System.Windows.Forms.TextBox();
            this.stopwatchHours = new System.Windows.Forms.NumericUpDown();
            this.stopwatchMinutes = new System.Windows.Forms.NumericUpDown();
            this.stopwatchSeconds = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.stopwatchTimeLeftw = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.timerHours = new System.Windows.Forms.NumericUpDown();
            this.timerMinutes = new System.Windows.Forms.NumericUpDown();
            this.timerSeconds = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stopwatchHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stopwatchMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stopwatchSeconds)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timerHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timerMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timerSeconds)).BeginInit();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(32, 18);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(466, 347);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.stopwatchTimeLeft);
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.stopwatchClear);
            this.tabPage1.Controls.Add(this.stopwatchReset);
            this.tabPage1.Controls.Add(this.stopwatchRecord);
            this.tabPage1.Controls.Add(this.stopwatchStop);
            this.tabPage1.Controls.Add(this.stopwatchStart);
            this.tabPage1.Controls.Add(this.stopwatchResult);
            this.tabPage1.Controls.Add(this.stopwatchHours);
            this.tabPage1.Controls.Add(this.stopwatchMinutes);
            this.tabPage1.Controls.Add(this.stopwatchSeconds);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Size = new System.Drawing.Size(458, 314);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Секундомер";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(286, 23);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(148, 20);
            this.label9.TabIndex = 21;
            this.label9.Text = "Сохранённое время";
            // 
            // stopwatchTimeLeft
            // 
            this.stopwatchTimeLeft.AutoSize = true;
            this.stopwatchTimeLeft.Location = new System.Drawing.Point(332, 204);
            this.stopwatchTimeLeft.Name = "stopwatchTimeLeft";
            this.stopwatchTimeLeft.Size = new System.Drawing.Size(52, 20);
            this.stopwatchTimeLeft.TabIndex = 20;
            this.stopwatchTimeLeft.Text = "время";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(228, 204);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(82, 20);
            this.label8.TabIndex = 19;
            this.label8.Text = "Осталось:";
            // 
            // stopwatchClear
            // 
            this.stopwatchClear.Location = new System.Drawing.Point(290, 264);
            this.stopwatchClear.Name = "stopwatchClear";
            this.stopwatchClear.Size = new System.Drawing.Size(104, 29);
            this.stopwatchClear.TabIndex = 11;
            this.stopwatchClear.Text = "Очистить";
            this.stopwatchClear.UseVisualStyleBackColor = true;
            this.stopwatchClear.Click += new System.EventHandler(this.stopwatchClear_Click);
            // 
            // stopwatchReset
            // 
            this.stopwatchReset.Location = new System.Drawing.Point(142, 233);
            this.stopwatchReset.Name = "stopwatchReset";
            this.stopwatchReset.Size = new System.Drawing.Size(78, 29);
            this.stopwatchReset.TabIndex = 10;
            this.stopwatchReset.Text = "Сброс";
            this.stopwatchReset.UseVisualStyleBackColor = true;
            this.stopwatchReset.Click += new System.EventHandler(this.stopwatchReset_Click);
            // 
            // stopwatchRecord
            // 
            this.stopwatchRecord.Location = new System.Drawing.Point(33, 233);
            this.stopwatchRecord.Name = "stopwatchRecord";
            this.stopwatchRecord.Size = new System.Drawing.Size(78, 29);
            this.stopwatchRecord.TabIndex = 9;
            this.stopwatchRecord.Text = "Запись";
            this.stopwatchRecord.UseVisualStyleBackColor = true;
            this.stopwatchRecord.Click += new System.EventHandler(this.stopwatchRecord_Click);
            // 
            // stopwatchStop
            // 
            this.stopwatchStop.Location = new System.Drawing.Point(142, 165);
            this.stopwatchStop.Name = "stopwatchStop";
            this.stopwatchStop.Size = new System.Drawing.Size(78, 29);
            this.stopwatchStop.TabIndex = 8;
            this.stopwatchStop.Text = "Стоп";
            this.stopwatchStop.UseVisualStyleBackColor = true;
            this.stopwatchStop.Click += new System.EventHandler(this.stopwatchStop_Click);
            // 
            // stopwatchStart
            // 
            this.stopwatchStart.Location = new System.Drawing.Point(33, 166);
            this.stopwatchStart.Name = "stopwatchStart";
            this.stopwatchStart.Size = new System.Drawing.Size(78, 29);
            this.stopwatchStart.TabIndex = 7;
            this.stopwatchStart.Text = "Запуск";
            this.stopwatchStart.UseVisualStyleBackColor = true;
            this.stopwatchStart.Click += new System.EventHandler(this.stopwatchStart_Click);
            // 
            // stopwatchResult
            // 
            this.stopwatchResult.Location = new System.Drawing.Point(290, 50);
            this.stopwatchResult.Multiline = true;
            this.stopwatchResult.Name = "stopwatchResult";
            this.stopwatchResult.ReadOnly = true;
            this.stopwatchResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.stopwatchResult.Size = new System.Drawing.Size(142, 123);
            this.stopwatchResult.TabIndex = 6;
            // 
            // stopwatchHours
            // 
            this.stopwatchHours.Location = new System.Drawing.Point(142, 116);
            this.stopwatchHours.Name = "stopwatchHours";
            this.stopwatchHours.Size = new System.Drawing.Size(120, 28);
            this.stopwatchHours.TabIndex = 5;
            // 
            // stopwatchMinutes
            // 
            this.stopwatchMinutes.Location = new System.Drawing.Point(142, 70);
            this.stopwatchMinutes.Name = "stopwatchMinutes";
            this.stopwatchMinutes.Size = new System.Drawing.Size(120, 28);
            this.stopwatchMinutes.TabIndex = 4;
            // 
            // stopwatchSeconds
            // 
            this.stopwatchSeconds.Location = new System.Drawing.Point(142, 21);
            this.stopwatchSeconds.Name = "stopwatchSeconds";
            this.stopwatchSeconds.Size = new System.Drawing.Size(120, 28);
            this.stopwatchSeconds.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(39, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Часы";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Минуты";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Секунды";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.stopwatchTimeLeftw);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.button6);
            this.tabPage2.Controls.Add(this.button7);
            this.tabPage2.Controls.Add(this.timerHours);
            this.tabPage2.Controls.Add(this.timerMinutes);
            this.tabPage2.Controls.Add(this.timerSeconds);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage2.Size = new System.Drawing.Size(458, 314);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Таймер";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // stopwatchTimeLeftw
            // 
            this.stopwatchTimeLeftw.AutoSize = true;
            this.stopwatchTimeLeftw.Location = new System.Drawing.Point(352, 247);
            this.stopwatchTimeLeftw.Name = "stopwatchTimeLeftw";
            this.stopwatchTimeLeftw.Size = new System.Drawing.Size(52, 20);
            this.stopwatchTimeLeftw.TabIndex = 21;
            this.stopwatchTimeLeftw.Text = "время";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(232, 247);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 20);
            this.label7.TabIndex = 17;
            this.label7.Text = "Осталось:";
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(132, 172);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(78, 29);
            this.button6.TabIndex = 16;
            this.button6.Text = "Стоп";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(23, 173);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(78, 29);
            this.button7.TabIndex = 15;
            this.button7.Text = "Запуск";
            this.button7.UseVisualStyleBackColor = true;
            // 
            // timerHours
            // 
            this.timerHours.Location = new System.Drawing.Point(132, 123);
            this.timerHours.Name = "timerHours";
            this.timerHours.Size = new System.Drawing.Size(120, 28);
            this.timerHours.TabIndex = 14;
            // 
            // timerMinutes
            // 
            this.timerMinutes.Location = new System.Drawing.Point(132, 77);
            this.timerMinutes.Name = "timerMinutes";
            this.timerMinutes.Size = new System.Drawing.Size(120, 28);
            this.timerMinutes.TabIndex = 13;
            // 
            // timerSeconds
            // 
            this.timerSeconds.Location = new System.Drawing.Point(132, 28);
            this.timerSeconds.Name = "timerSeconds";
            this.timerSeconds.Size = new System.Drawing.Size(120, 28);
            this.timerSeconds.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(29, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "Часы";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 77);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "Минуты";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(19, 30);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 20);
            this.label6.TabIndex = 9;
            this.label6.Text = "Секунды";
            // 
            // tabPage3
            // 
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(458, 314);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Будильник";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(796, 455);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "ТикТакНаЧасах ";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stopwatchHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stopwatchMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stopwatchSeconds)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timerHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timerMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timerSeconds)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.NumericUpDown stopwatchSeconds;
        private System.Windows.Forms.TextBox stopwatchResult;
        private System.Windows.Forms.NumericUpDown stopwatchHours;
        private System.Windows.Forms.NumericUpDown stopwatchMinutes;
        private System.Windows.Forms.Button stopwatchReset;
        private System.Windows.Forms.Button stopwatchRecord;
        private System.Windows.Forms.Button stopwatchStop;
        private System.Windows.Forms.Button stopwatchStart;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.NumericUpDown timerHours;
        private System.Windows.Forms.NumericUpDown timerMinutes;
        private System.Windows.Forms.NumericUpDown timerSeconds;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label stopwatchTimeLeft;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button stopwatchClear;
        private System.Windows.Forms.Label stopwatchTimeLeftw;
        private System.Windows.Forms.Label label7;
    }
}

