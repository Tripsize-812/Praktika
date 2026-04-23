using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proekt
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            this.Load += Form3_Load;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Заполняем содержимое справки
            rtbHelp.Rtf = GetHelpRtf();

            // Добавляем элементы на форму
            rtbHelp.BringToFront();
        }

        private string GetHelpRtf()
        {
            return @"{\rtf1\ansi\deff0
{\fonttbl{\f0\fnil\fcharset204 Segoe UI;}{\f1\fnil\fcharset204 Consolas;}}
{\colortbl;\red0\green0\blue255;\red0\green128\blue0;\red255\green0\blue0;\red255\green140\blue0;}
\viewkind4\uc1\pard\qc\b\fs28 СПРАВКА ПО ПРОГРАММЕ\b0\fs20\par
\qc\fs18 Решение нелинейных уравнений\par
\par

\pard\b\fs22\cf1 Создатель программы:\b0\fs20\cf0\par
\pard\fs18------------------------------------------------------------\par
• \b Программу разработал студент 2 - го курса, Перов Владислав\par
• \b Программа нацелена на упрощение решения линейных уравнений\par
\par

\pard\b\fs22\cf1 ВВОД ФОРМУЛЫ:\b0\fs20\cf0\par
\pard\fs18------------------------------------------------------------\par
• \b Поддерживаемые операторы:\b0  +  -  *  /  ^  ( )\par
• \b Поддерживаемые функции:\b0  sin  cos  tan  ln  log  exp  sqrt\par
• \b Переменная:\b0  x\par
\par

\pard\b\fs22\cf1 ПРИМЕРЫ ФУНКЦИЙ:\b0\fs20\cf0\par
\pard\fs18------------------------------------------------------------\par
\f1\fs18 1. (x-2)^2 - 2^x - 1\par
2. x^2 - 4\par
3. sin(x)\par
4. x^3 - x - 1\par
5. exp(x) - 5\par
6. ln(x) - 1\par
7. 2^x - 8\f0\fs18\par
\par

\pard\b\fs22\cf1 МЕТОДЫ РЕШЕНИЯ:\b0\fs20\cf0\par
\pard\fs18------------------------------------------------------------\par
\b\cf4 Метод деления пополам:\b0\cf0\par
  - Надёжный, но медленный\par
  - Требует интервал [a,b], где f(a)×f(b) < 0\par
  - Гарантированно сходится\par
\par
\b\cf4 Метод Ньютона (касательных):\b0\cf0\par
  - Быстрая сходимость (квадратичная)\par
  - Требует хорошее начальное приближение\par
  - Нужно вычислять производную\par
\par

\pard\b\fs22\cf1 ГОРЯЧИЕ КЛАВИШИ:\b0\fs20\cf0\par
\pard\fs18------------------------------------------------------------\par
• \b Enter\b0     - переход к уточнению корня\par
• \b Ctrl+B\b0    - выбрать метод деления пополам\par
• \b Ctrl+N\b0    - выбрать метод Ньютона\par
• \b Ctrl+D\b0    - загрузить случайный пример\par
\par

\pard\b\fs22\cf1 РАБОТА С ГРАФИКОМ:\b0\fs20\cf0\par
\pard\fs18------------------------------------------------------------\par
• \b Xmin, Xmax\b0 - границы по оси X\par
• \b Ymin, Ymax\b0 - границы по оси Y\par
• \b Шаг\b0 - точность построения графика\par
• \b Коэффициенты a, b\b0 - интервал для метода деления пополам\par
• \b Точность\b0 - требуемая точность вычислений\par
\par

\pard\b\fs22\cf1 ВОЗМОЖНЫЕ ОШИБКИ:\b0\fs20\cf0\par
\pard\fs18------------------------------------------------------------\par
• \b Неверная формула\b0 - проверьте синтаксис\par
• \b Нет корня на интервале\b0 - измените интервал\par
• \b Производная равна нулю\b0 - выберите другое начальное приближение\par
• \b Превышение итераций\b0 - увеличьте точность или измените интервал\par
\par

\pard\qc\fs16\cf2 Версия 1.0 | © 2026\par
\cf0\par
}";
        }
    }
}