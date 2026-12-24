using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timer
{
    public partial class Form1 : Form
    {
        // Переменные состояния секундомера
        private int remainingSeconds = 0;
        private bool isRunning = false;

        public Form1()
        {
            InitializeComponent();

            // Ограничения для полей ввода времени
            stopwatchHours.Minimum = 0;
            stopwatchHours.Maximum = 23;
            stopwatchMinutes.Minimum = 0;
            stopwatchMinutes.Maximum = 59;
            stopwatchSeconds.Minimum = 0;
            stopwatchSeconds.Maximum = 59;

            // Начальное состояние интерфейса
            stopwatchTimeLeft.Text = "00:00:00";
            stopwatchStop.Enabled = false;

            // Настройка таймера (1 тик = 1 секунда)
            timer1.Interval = 1000;
            timer1.Stop();
        }

        // Перевод общего количества секунд в формат ЧЧ:ММ:СС
        private string FormatTime(int totalSec)
        {
            int h = totalSec / 3600;
            int m = (totalSec % 3600) / 60;
            int s = totalSec % 60;
            return $"{h:D2}:{m:D2}:{s:D2}";
        }

        // Блокировка/разблокировка полей и кнопок во время работы
        private void SetRunningState(bool running)
        {
            stopwatchHours.Enabled = !running && remainingSeconds == 0;
            stopwatchMinutes.Enabled = !running && remainingSeconds == 0;
            stopwatchSeconds.Enabled = !running && remainingSeconds == 0;

            stopwatchStart.Enabled = !running;
            stopwatchStop.Enabled = running;
            stopwatchReset.Enabled = true;
        }

        // Тик таймера (каждую секунду)
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (remainingSeconds > 0)
            {
                remainingSeconds--;
                stopwatchTimeLeft.Text = FormatTime(remainingSeconds);
            }

            // Когда время вышло
            if (remainingSeconds == 0)
            {
                timer1.Stop();
                isRunning = false;
                stopwatchTimeLeft.Text = "00:00:00";

                // Разблокируем поля для нового ввода
                stopwatchHours.Enabled = true;
                stopwatchMinutes.Enabled = true;
                stopwatchSeconds.Enabled = true;
                stopwatchStart.Enabled = true;
                stopwatchStop.Enabled = false;

                MessageBox.Show("Время вышло!", "Секундомер", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Кнопка «Запуск»
        private void stopwatchStart_Click(object sender, EventArgs e)
        {
            if (isRunning) return; // защита от повторного нажатия

            // Если таймер стартует с нуля — берём значения из NumericUpDown
            if (remainingSeconds == 0)
            {
                int h = (int)stopwatchHours.Value;
                int m = (int)stopwatchMinutes.Value;
                int s = (int)stopwatchSeconds.Value;

                remainingSeconds = h * 3600 + m * 60 + s;

                if (remainingSeconds <= 0)
                {
                    MessageBox.Show("Установите время больше нуля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                stopwatchTimeLeft.Text = FormatTime(remainingSeconds);
            }

            isRunning = true;
            SetRunningState(true);
            timer1.Start();
        }

        // Кнопка «Стоп» (пауза)
        private void stopwatchStop_Click(object sender, EventArgs e)
        {
            if (!isRunning) return;

            timer1.Stop();
            isRunning = false;

            stopwatchStart.Enabled = true;
            stopwatchStop.Enabled = false;
        }

        // Кнопка «Сброс»
        private void stopwatchReset_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            isRunning = false;
            remainingSeconds = 0;

            stopwatchHours.Value = 0;
            stopwatchMinutes.Value = 0;
            stopwatchSeconds.Value = 0;
            stopwatchTimeLeft.Text = "00:00:00";

            stopwatchHours.Enabled = true;
            stopwatchMinutes.Enabled = true;
            stopwatchSeconds.Enabled = true;
            stopwatchStart.Enabled = true;
            stopwatchStop.Enabled = false;
        }

        // Кнопка «Запись»
        private void stopwatchRecord_Click(object sender, EventArgs e)
        {
            if (!isRunning && remainingSeconds == 0)
            {
                MessageBox.Show("Сначала запустите секундомер!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string record = $"{DateTime.Now:HH:mm:ss} — Осталось: {FormatTime(remainingSeconds)}";

            // Если stopwatchResult — это ListBox:
            stopwatchResult.AppendText(record + Environment.NewLine);

            // Если stopwatchResult — это TextBox/RichTextBox, закомментируй строку выше и раскомментируй эту:
            // stopwatchResult.AppendText(record + Environment.NewLine);
        }

        // Кнопка «Очистить»
        private void stopwatchClear_Click(object sender, EventArgs e)
        {
            // Для ListBox:
            stopwatchResult.Clear();

            // Если stopwatchResult — это TextBox/RichTextBox:
            // stopwatchResult.Clear();
        }
    }
}