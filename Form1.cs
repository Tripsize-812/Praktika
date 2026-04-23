using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Proekt
{
    public partial class Form1 : Form
    {
        // Список примеров функций
        private Dictionary<string, string> functionExamples = new Dictionary<string, string>
        {
            { "(x-2)^2 - 2^x - 1", "Пример 1: (x-2)² - 2ˣ - 1" },
            { "(x-2)^2 * 2^x - 1", "Пример 2: (x-2)² · 2ˣ - 1" },
            { "x^2 - 4", "Пример 3: x² - 4 (корни ±2)" },
            { "x^3 - x - 1", "Пример 4: x³ - x - 1 (корень ≈1.3247)" },
            { "sin(x)", "Пример 5: sin(x) (корни 0, π, 2π...)" },
            { "cos(x)", "Пример 6: cos(x) (корни π/2, 3π/2...)" },
            { "x^3 - 2*x^2 + x - 1", "Пример 7: x³ - 2x² + x - 1" },
            { "exp(x) - 5", "Пример 8: eˣ - 5 (корень ≈1.6094)" },
            { "ln(x) - 1", "Пример 9: ln(x) - 1 (корень ≈2.7183)" },
            { "x^4 - 16", "Пример 10: x⁴ - 16 (корни ±2)" }
        };

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Настройка подсказок
            SetupTooltips();

            // Заполнение ComboBox примерами (если есть)
            SetupExamplesComboBox();

            // Установка значения по умолчанию
            textBoxFormula.Text = "(x-2)^2 * 2^x - 1";
            radioButtonBisection.Checked = true;

            // Настройка горячих клавиш
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
        }

        private void SetupTooltips()
        {
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(textBoxFormula, "Введите математическое выражение\nПоддерживаются: + - * / ^ ( ) sin cos tan ln log exp\nПример: (x-2)^2 - 2^x - 1");
            toolTip.SetToolTip(radioButtonBisection, "Метод деления отрезка пополам\nТребует интервал [a,b], где f(a)*f(b)<0");
            toolTip.SetToolTip(radioButtonNewton, "Метод касательных (Ньютона)\nТребует начальное приближение и производную");
            toolTip.SetToolTip(buttonNext, "Перейти к уточнению корня");
            toolTip.SetToolTip(buttonClear, "Очистить поле ввода");
            toolTip.SetToolTip(buttonHelp, "Показать справку");
        }

        private void SetupExamplesComboBox()
        {

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Горячие клавиши
            if (e.Control && e.KeyCode == Keys.N) // Ctrl+N - метод Ньютона
            {
                radioButtonNewton.Checked = true;
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.B) // Ctrl+B - метод деления пополам
            {
                radioButtonBisection.Checked = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter) // Enter - кнопка Дальше
            {
                nextButton_Click(sender, e);
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.D) // Ctrl+D - загрузить пример
            {
                LoadRandomExample();
                e.SuppressKeyPress = true;
            }
        }

        private void LoadRandomExample()
        {
            Random rand = new Random();
            var keys = new List<string>(functionExamples.Keys);
            string randomFunction = keys[rand.Next(keys.Count)];
            textBoxFormula.Text = randomFunction;

            // Подсветка поля
            textBoxFormula.BackColor = Color.LightYellow;
            Timer timer = new Timer();
            timer.Interval = 500;
            timer.Tick += (s, args) =>
            {
                textBoxFormula.BackColor = Color.White;
                timer.Stop();
            };
            timer.Start();

            // Показываем уведомление
            statusLabel.Text = $"Загружен пример: {functionExamples[randomFunction]}";
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxFormula.Clear();
            textBoxFormula.Focus();
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            // Открываем форму справки
            Form3 form3 = new Form3();
            form3.ShowDialog(); // Показываем как модальное окно (поверх Form1)
        }


        private void textBoxFormula_TextChanged(object sender, EventArgs e)
        {
            // Валидация формулы в реальном времени
            string formula = textBoxFormula.Text.Trim();

            if (string.IsNullOrEmpty(formula))
            {
                statusLabel.Text = "Введите формулу";
                statusLabel.ForeColor = Color.Gray;
                buttonNext.Enabled = false;
                return;
            }

            // Проверка на наличие x
            if (!formula.Contains("x"))
            {
                statusLabel.Text = "⚠️ Формула должна содержать переменную x";
                statusLabel.ForeColor = Color.Orange;
                buttonNext.Enabled = true;
                return;
            }

            // Базовая проверка скобок
            int brackets = 0;
            foreach (char c in formula)
            {
                if (c == '(') brackets++;
                if (c == ')') brackets--;
                if (brackets < 0) break;
            }

            if (brackets != 0)
            {
                statusLabel.Text = "❌ Ошибка: несогласованные скобки";
                statusLabel.ForeColor = Color.Red;
                buttonNext.Enabled = true;
                return;
            }

            statusLabel.Text = "✅ Формула корректна";
            statusLabel.ForeColor = Color.Green;
            buttonNext.Enabled = true;
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.Checked)
            {
                if (rb == radioButtonBisection)
                {
                    statusLabel.Text = "Выбран метод деления пополам (надёжный, требует интервал)";
                }
                else if (rb == radioButtonNewton)
                {
                    statusLabel.Text = "Выбран метод Ньютона (быстрый, требует начальное приближение)";
                }
            }
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            try
            {
                string formula = textBoxFormula.Text.Trim();
                string method = "";

                if (radioButtonBisection.Checked)
                    method = "Метод деления пополам";
                else if (radioButtonNewton.Checked)
                    method = "Метод Ньютона (касательных)";
                else
                {
                    MessageBox.Show("Выберите метод решения!", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(formula))
                {
                    MessageBox.Show("Введите формулу!\nПример: (x-2)^2 - 2^x - 1", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBoxFormula.Focus();
                    return;
                }

                // Дополнительная проверка формулы
                if (!IsFormulaValid(formula))
                {
                    DialogResult result = MessageBox.Show(
                        "Формула может содержать ошибки.\nПродолжить?",
                        "Предупреждение",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                        return;
                }

                // Создаём и показываем Form2
                Form2 form2 = new Form2(formula, method);
                form2.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsFormulaValid(string formula)
        {
            try
            {
                // Простая проверка: вычисляем в точке x=1
                string testExpr = formula.ToLower().Replace("x", "1");
                testExpr = testExpr.Replace("^", "**");

                var table = new System.Data.DataTable();
                var result = table.Compute(testExpr, "");
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Выйти из программы?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void buttonRandomExample_Click(object sender, EventArgs e)
        {
            // Загружаем случайный пример
            Random rand = new Random();
            var keys = new List<string>(functionExamples.Keys);
            string randomFunction = keys[rand.Next(keys.Count)];
            string description = functionExamples[randomFunction];

            textBoxFormula.Text = randomFunction;

            // Подсветка поля
            textBoxFormula.BackColor = Color.LightYellow;
            Timer timer = new Timer();
            timer.Interval = 500;
            timer.Tick += (s, args) =>
            {
                textBoxFormula.BackColor = Color.White;
                timer.Stop();
            };
            timer.Start();
        }
    }
}