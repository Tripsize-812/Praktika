using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Proekt
{
    public partial class Form2 : Form
    {
        private string functionExpression;
        private string selectedMethod;
        private List<double> iterationResults = new List<double>();

        public Form2(string function, string method)
        {
            InitializeComponent();
            functionExpression = function;
            selectedMethod = method;

            this.Load += Form2_Load;
            this.FormClosing += Form2_FormClosing;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Настройка TextBox для многострочного вывода
            if (pruningText is TextBox textBox)
            {
                textBox.Multiline = true;
                textBox.ScrollBars = ScrollBars.Vertical;
                textBox.ReadOnly = true;
                textBox.Height = 150;
                textBox.Font = new Font("Times New Roman", 12);
                textBox.Clear();
            }

            // Значения по умолчанию
            xMinText.Text = "-5";
            xMaxText.Text = "5";
            yMinText.Text = "-5";
            yMaxText.Text = "5";
            stepText.Text = "0,1";
            aText.Text = "-5";
            bText.Text = "5";
            accuracyText.Text = "0,0001";

            nameInputLabel.Text = $"Функция: y= {functionExpression}";
            nameMetodLabel.Text = $"Метод: {selectedMethod}";

            SetupChart();
            this.Shown += (s, args) => BuildGraph();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            var form1 = Application.OpenForms["Form1"];
            if (form1 != null)
            {
                form1.Show();
            }
            else
            {
                new Form1().Show();
            }
            this.Close();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Application.OpenForms["Form1"] == null)
            {
                new Form1().Show();
            }
        }

        private void SetupChart()
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();

            ChartArea chartArea = new ChartArea();
            chartArea.Name = "MainArea";
            chart.ChartAreas.Add(chartArea);

            chart.BackColor = Color.White;
            chartArea.BackColor = Color.White;
            chart.BorderlineColor = Color.Black;
            chart.BorderlineWidth = 1;

            chartArea.AxisX.Title = "X";
            chartArea.AxisX.TitleFont = new Font("Arial", 10, FontStyle.Bold);
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chartArea.AxisX.LineColor = Color.Black;
            chartArea.AxisX.LineWidth = 2;
            chartArea.AxisX.LabelStyle.Format = "0.00";
            chartArea.AxisX.LabelStyle.Font = new Font("Arial", 8);
            chartArea.AxisX.Crossing = 0;

            chartArea.AxisY.Title = "Y";
            chartArea.AxisY.TitleFont = new Font("Arial", 10, FontStyle.Bold);
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chartArea.AxisY.LineColor = Color.Black;
            chartArea.AxisY.LineWidth = 2;
            chartArea.AxisY.LabelStyle.Format = "0.00";
            chartArea.AxisY.LabelStyle.Font = new Font("Arial", 8);
            chartArea.AxisY.Crossing = 0;

            Series functionSeries = new Series("Функция");
            functionSeries.ChartType = SeriesChartType.Line;
            functionSeries.Color = Color.Blue;
            functionSeries.BorderWidth = 2;
            chart.Series.Add(functionSeries);

            Series rootSeries = new Series("Корень");
            rootSeries.ChartType = SeriesChartType.Point;
            rootSeries.Color = Color.Red;
            rootSeries.MarkerSize = 10;
            rootSeries.MarkerStyle = MarkerStyle.Circle;
            chart.Series.Add(rootSeries);

            chart.Legends.Clear();
            Legend legend = new Legend();
            legend.Docking = Docking.Top;
            legend.Font = new Font("Arial", 9);
            chart.Legends.Add(legend);
        }

        private void BuildGraph()
        {
            try
            {
                System.Threading.Tasks.Task.Run(() => BuildGraphAsync());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuildGraphAsync()
        {
            try
            {
                double xMin = Convert.ToDouble(xMinText.Text);
                double xMax = Convert.ToDouble(xMaxText.Text);
                double step = Convert.ToDouble(stepText.Text);
                double yMin = Convert.ToDouble(yMinText.Text);
                double yMax = Convert.ToDouble(yMaxText.Text);

                var points = new List<Tuple<double, double>>();

                for (double x = xMin; x <= xMax; x += step)
                {
                    double y = EvaluateFunction(x);

                    if (!double.IsNaN(y) && !double.IsInfinity(y) && y >= yMin && y <= yMax)
                    {
                        points.Add(Tuple.Create(x, y));
                    }
                }

                // Находим все корни на видимом интервале
                double accuracy = 0.0001;
                List<double> allRoots = FindAllRoots(xMin, xMax, (xMax - xMin) / 1000, accuracy);

                chart.Invoke(new Action(() =>
                {
                    chart.Series["Функция"].Points.Clear();
                    chart.Series["Корень"].Points.Clear();

                    foreach (var point in points)
                    {
                        chart.Series["Функция"].Points.AddXY(point.Item1, point.Item2);
                    }

                    // Отображаем все найденные корни
                    foreach (double root in allRoots)
                    {
                        double yRoot = EvaluateFunction(root);
                        if (!double.IsNaN(yRoot) && yRoot >= yMin && yRoot <= yMax)
                        {
                            chart.Series["Корень"].Points.AddXY(root, yRoot);
                        }
                    }

                    ChartArea chartArea = chart.ChartAreas[0];
                    chartArea.AxisX.Minimum = xMin;
                    chartArea.AxisX.Maximum = xMax;
                    chartArea.AxisY.Minimum = yMin;
                    chartArea.AxisY.Maximum = yMax;
                    chartArea.AxisX.Interval = CalculateInterval(xMin, xMax);
                    chartArea.AxisY.Interval = CalculateInterval(yMin, yMax);

                    AppendToOutput($"╔══════════════════════════════════════════════════════════════╗\r\n");
                    AppendToOutput($"║                      ПОСТРОЕНИЕ ГРАФИКА                       ║\r\n");
                    AppendToOutput($"╚══════════════════════════════════════════════════════════════╝\r\n\r\n");
                    AppendToOutput($"✅ График построен. Точек: {points.Count}\r\n");
                    AppendToOutput($"📊 Диапазон X: [{xMin}, {xMax}]\r\n");
                    AppendToOutput($"📊 Диапазон Y: [{yMin}, {yMax}]\r\n");

                    if (allRoots.Count > 0)
                    {
                        AppendToOutput($"\r\n🔍 Найдено пересечений на графике: {allRoots.Count}\r\n");
                        for (int i = 0; i < allRoots.Count; i++)
                        {
                            AppendToOutput($"   Корень {i + 1}: \r\n x = {allRoots[i]:F8},\r\n f({allRoots[i]:F8}) = {EvaluateFunction(allRoots[i]):F8}\r\n");
                        }
                    }
                    else
                    {
                        AppendToOutput($"\r\n⚠️ Корней на интервале не найдено.\r\n");
                    }
                    AppendToOutput($"\r\n{new string('─', 50)}\r\n\r\n");
                }));
            }
            catch (Exception ex)
            {
                chart.Invoke(new Action(() =>
                {
                    MessageBox.Show($"Ошибка построения графика: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }));
            }
        }

        private List<double> FindAllRoots(double a, double b, double step, double accuracy)
        {
            List<double> roots = new List<double>();
            double x1 = a;
            double x2 = a + step;

            while (x2 <= b)
            {
                double f1 = EvaluateFunction(x1);
                double f2 = EvaluateFunction(x2);

                // Проверяем смену знака
                if (f1 * f2 < 0)
                {
                    double root = BisectionMethodFast(x1, x2, accuracy);
                    if (!double.IsNaN(root) && !IsRootExists(roots, root, accuracy))
                    {
                        roots.Add(root);
                    }
                }

                // Проверка, если функция касается оси
                if (Math.Abs(f1) < accuracy)
                {
                    if (!IsRootExists(roots, x1, accuracy))
                    {
                        roots.Add(x1);
                    }
                }

                x1 = x2;
                x2 += step;
            }

            // Проверяем последнюю точку
            if (Math.Abs(EvaluateFunction(b)) < accuracy)
            {
                if (!IsRootExists(roots, b, accuracy))
                {
                    roots.Add(b);
                }
            }

            roots.Sort();
            return roots;
        }

        private double BisectionMethodFast(double a, double b, double accuracy)
        {
            double fa = EvaluateFunction(a);
            double fb = EvaluateFunction(b);

            if (fa * fb >= 0) return double.NaN;

            double c = a;
            double fc = fa;

            while ((b - a) / 2 > accuracy)
            {
                c = (a + b) / 2;
                fc = EvaluateFunction(c);

                if (Math.Abs(fc) < accuracy)
                    return c;

                if (fa * fc < 0)
                {
                    b = c;
                    fb = fc;
                }
                else
                {
                    a = c;
                    fa = fc;
                }
            }

            return (a + b) / 2;
        }

        private bool IsRootExists(List<double> roots, double newRoot, double accuracy)
        {
            foreach (double root in roots)
            {
                if (Math.Abs(root - newRoot) < accuracy)
                    return true;
            }
            return false;
        }

        private double CalculateInterval(double min, double max)
        {
            double range = max - min;
            if (range <= 2) return 0.5;
            if (range <= 5) return 1;
            if (range <= 10) return 2;
            if (range <= 20) return 5;
            if (range <= 50) return 10;
            if (range <= 100) return 20;
            return 50;
        }

        private double EvaluateFunction(double x)
        {
            try
            {
                string func = functionExpression.ToLower().Replace(" ", "");

                // Для (x-2)^2 * 2^x - 1
                if (func.Contains("(x-2)^2*2^x-1") || func.Contains("(x-2)^2 * 2^x - 1"))
                {
                    return Math.Pow(x - 2, 2) * Math.Pow(2, x) - 1;
                }

                // Для (x-2)^2 - 2^x - 1
                if (func.Contains("(x-2)^2-2^x-1") || func.Contains("(x-2)^2 - 2^x - 1"))
                {
                    return Math.Pow(x - 2, 2) - Math.Pow(2, x) - 1;
                }

                // Для x^2 - 4
                if (func == "x^2-4" || func == "x^2 - 4")
                {
                    return Math.Pow(x, 2) - 4;
                }

                // Для sin(x)
                if (func == "sin(x)" || func == "sinx")
                {
                    return Math.Sin(x);
                }

                // Для cos(x)
                if (func == "cos(x)" || func == "cosx")
                {
                    return Math.Cos(x);
                }

                return ParseFunction(func, x);
            }
            catch
            {
                return double.NaN;
            }
        }

        private double ParseFunction(string expr, double x)
        {
            try
            {
                string expression = expr.Replace("x", x.ToString());
                expression = expression.Replace("^", "**");

                var table = new System.Data.DataTable();
                var result = table.Compute(expression, "");
                return Convert.ToDouble(result);
            }
            catch
            {
                return double.NaN;
            }
        }

        private double EvaluateDerivative(double x)
        {
            double h = 0.0001;
            return (EvaluateFunction(x + h) - EvaluateFunction(x - h)) / (2 * h);
        }

        private void AppendToOutput(string text)
        {
            if (pruningText is TextBox textBox)
            {
                if (textBox.InvokeRequired)
                {
                    textBox.BeginInvoke(new Action(() => textBox.AppendText(text)));
                }
                else
                {
                    textBox.AppendText(text);
                }
            }
        }

        private void ClearOutput()
        {
            if (pruningText is TextBox textBox)
            {
                if (textBox.InvokeRequired)
                {
                    textBox.BeginInvoke(new Action(() => textBox.Clear()));
                }
                else
                {
                    textBox.Clear();
                }
            }
        }

        // Автоматический выбор начального приближения для метода Ньютона
        private double FindInitialGuess(double a, double b)
        {
            double step = (b - a) / 20;
            double bestX = a;
            double bestF = Math.Abs(EvaluateFunction(a));

            for (double x = a; x <= b; x += step)
            {
                double fx = Math.Abs(EvaluateFunction(x));
                if (fx < bestF)
                {
                    bestF = fx;
                    bestX = x;
                }
            }
            return bestX;
        }

        // Метод Ньютона
        private double NewtonMethod(double initialGuess, double accuracy, out int iterations)
        {
            iterations = 0;
            double x = initialGuess;

            for (int i = 0; i < 100; i++)
            {
                double fx = EvaluateFunction(x);
                double dfx = EvaluateDerivative(x);

                // Проверка на переполнение
                if (double.IsNaN(fx) || double.IsInfinity(fx))
                {
                    AppendToOutput($"❌ Ошибка: Значение функции не определено при x = {x:F6}\r\n");
                    return double.NaN;
                }

                if (double.IsNaN(dfx) || double.IsInfinity(dfx))
                {
                    AppendToOutput($"❌ Ошибка: Производная не определена при x = {x:F6}\r\n");
                    return double.NaN;
                }

                if (Math.Abs(dfx) < 1e-10)
                {
                    AppendToOutput($"❌ Ошибка: Производная близка к нулю (dfx = {dfx:F8})\r\n");
                    return double.NaN;
                }

                double xNew = x - fx / dfx;
                double delta = Math.Abs(xNew - x);

                // Проверка на расходимость
                if (delta > 1000)
                {
                    AppendToOutput($"❌ Ошибка: Метод расходится! Δx = {delta:F2} > 1000\r\n");
                    return double.NaN;
                }

                iterationResults.Add(xNew);
                iterations++;

                AppendToOutput($"Шаг {iterations,2}: x = {x,8:F6} | f(x) = {fx,10:F8} | f'(x) = {dfx,10:F8} | Δx = {delta,12:F8}\r\n");

                if (delta < accuracy)
                {
                    return xNew;
                }

                x = xNew;
                Application.DoEvents();
            }

            AppendToOutput("\r\n⚠️ Превышено максимальное количество итераций!\r\n");
            return x;
        }

        private void buildButton_Click(object sender, EventArgs e)
        {
            BuildGraph();
        }

        private void clarificationButton_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                double accuracy = Convert.ToDouble(accuracyText.Text);

                ClearOutput();

                if (selectedMethod.Contains("деления пополам"))
                {
                    double a = Convert.ToDouble(aText.Text);
                    double b = Convert.ToDouble(bText.Text);

                    double step = (b - a) / 1000;
                    List<double> allRoots = FindAllRoots(a, b, step, accuracy);

                    AppendToOutput("╔══════════════════════════════════════════════════════════════╗\r\n");
                    AppendToOutput("║                    ПОИСК ВСЕХ КОРНЕЙ                          ║\r\n");
                    AppendToOutput("╚══════════════════════════════════════════════════════════════╝\r\n\r\n");
                    AppendToOutput($"Функция: {functionExpression}\r\n");
                    AppendToOutput($"Метод: {selectedMethod}\r\n");
                    AppendToOutput($"Интервал: [{a}, {b}]\r\n");
                    AppendToOutput($"Точность: {accuracy}\r\n");
                    AppendToOutput(new string('─', 50) + "\r\n\r\n");

                    if (allRoots.Count == 0)
                    {
                        AppendToOutput($"❌ На интервале [{a}, {b}] корней не найдено!\r\n\r\n");
                        AppendToOutput($"📊 Значения на концах интервала:\r\n");
                        AppendToOutput($"   f({a}) = {EvaluateFunction(a):F8}\r\n");
                        AppendToOutput($"   f({b}) = {EvaluateFunction(b):F8}\r\n");
                        AppendToOutput($"\r\n💡 Рекомендации:\r\n");
                        AppendToOutput($"   • Увеличьте интервал поиска\r\n");
                        AppendToOutput($"   • Проверьте правильность формулы\r\n");
                    }
                    else
                    {
                        AppendToOutput($"✅ Найдено корней: {allRoots.Count}\r\n\r\n");

                        for (int i = 0; i < allRoots.Count; i++)
                        {
                            double root = allRoots[i];
                            double funcValue = EvaluateFunction(root);
                            AppendToOutput($"📌 Корень {i + 1}: x = {root:F8}\r\n");
                            AppendToOutput($"   Проверка: f({root:F8}) = {funcValue:F8}\r\n\r\n");
                            ShowRootOnChart(root);
                        }
                    }

                    AppendToOutput(new string('─', 50) + "\r\n");
                }
                else if (selectedMethod.Contains("Ньютона"))
                {
                    double a = Convert.ToDouble(aText.Text);
                    double b = Convert.ToDouble(bText.Text);

                    AppendToOutput("╔══════════════════════════════════════════════════════════════╗\r\n");
                    AppendToOutput("║                    МЕТОД НЬЮТОНА                             ║\r\n");
                    AppendToOutput("╚══════════════════════════════════════════════════════════════╝\r\n\r\n");
                    AppendToOutput($"Функция: {functionExpression}\r\n");
                    AppendToOutput($"Метод: {selectedMethod}\r\n");
                    AppendToOutput($"Интервал поиска: [{a}, {b}]\r\n");
                    AppendToOutput($"Точность: {accuracy}\r\n");
                    AppendToOutput(new string('─', 50) + "\r\n\r\n");

                    // Автоматический выбор начального приближения
                    double initialGuess = FindInitialGuess(a, b);
                    AppendToOutput($"🔍 Автоматически выбрано начальное приближение: {initialGuess:F8}\r\n");
                    AppendToOutput($"   (точка с наименьшим значением |f(x)| на интервале)\r\n\r\n");

                    AppendToOutput("Итерации:\r\n");
                    AppendToOutput(new string('─', 50) + "\r\n");

                    int iterations;
                    double root = NewtonMethod(initialGuess, accuracy, out iterations);

                    if (!double.IsNaN(root) && !double.IsInfinity(root))
                    {
                        double funcValue = EvaluateFunction(root);
                        AppendToOutput($"\r\n{new string('─', 50)}\r\n");
                        AppendToOutput($"✅ Достигнута точность ε = {accuracy:F6}\r\n\r\n");
                        AppendToOutput($"📌 РЕЗУЛЬТАТ: x = {root:F8}\r\n");
                        AppendToOutput($"📌 ПРОВЕРКА: f({root:F8}) = {funcValue:F8}\r\n");
                        ShowRootOnChart(root);
                    }
                    else
                    {
                        AppendToOutput($"\r\n❌ Не удалось найти корень методом Ньютона.\r\n");
                        AppendToOutput($"💡 Рекомендация: Попробуйте метод деления пополам.\r\n");
                    }
                }

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                AppendToOutput($"\r\n❌ Ошибка: {ex.Message}\r\n");
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowRootOnChart(double root)
        {
            chart.Series["Корень"].Points.Clear();
            double yRoot = EvaluateFunction(root);
            if (!double.IsNaN(yRoot))
            {
                chart.Series["Корень"].Points.AddXY(root, yRoot);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Выйти из программы?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}