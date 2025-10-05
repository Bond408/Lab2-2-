using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Lab2_2_
{
    public partial class Form1 : Form
    {
        // === UI ===
        private Panel pnlMenu;
        private Panel pnlInputs;
        private TextBox txtOutput;
        private Button btnCompute;
        private Button btnClearInputs;
        private Button btnExit;

        private Button btn1, btn2, btn3, btn4, btn5;

        // Хранение динамических полей ввода: ключ -> Control (обычно TextBox)
        private Dictionary<string, Control> inputs = new Dictionary<string, Control>();

        // Текущий режим (1..5 или 0 = none)
        private int currentMode = 0;

        // Вспомогательный ComboBox для пункта 4 (k)
        private ComboBox cbK = null;



        private void InitializeComponent()
        {
            this.Text = "Lab2";
            this.ClientSize = new Size(900, 560);

            pnlMenu = new Panel
            {
                Location = new Point(8, 8),
                Size = new Size(220, this.ClientSize.Height - 16),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            this.Controls.Add(pnlMenu);

            // Кнопки меню
            btn1 = CreateMenuButton("1. a и b по x,y,z", 10);
            btn2 = CreateMenuButton("2. Круг/Шар (r)", 60);
            btn3 = CreateMenuButton("3. Максимум и сортировка", 110);
            btn4 = CreateMenuButton("4. Площади (k)", 160);
            btn5 = CreateMenuButton("5. Инфо о самолёте", 210);
            btnExit = CreateMenuButton("Выход", 420);


            pnlMenu.Controls.AddRange(new Control[] { btn1, btn2, btn3, btn4, btn5, btnExit });

            btn1.Click += (s, e) => SetupMode(1);
            btn2.Click += (s, e) => SetupMode(2);
            btn3.Click += (s, e) => SetupMode(3);
            btn4.Click += (s, e) => SetupMode(4);
            btn5.Click += (s, e) => SetupMode(5);
            btnExit.Click += (s, e) => this.Close();

            // Правая зона — поля ввода
            pnlInputs = new Panel
            {
                Location = new Point(236, 8),
                Size = new Size(this.ClientSize.Width - 244, 300),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlInputs);

            // Кнопка вычислить
            btnCompute = new Button
            {
                Text = "Вычислить",
                Location = new Point(236, 320),
                Size = new Size(120, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            btnCompute.Click += BtnCompute_Click;
            this.Controls.Add(btnCompute);


            // Текстовое поле вывода (многострочный)
            txtOutput = new TextBox
            {
                Location = new Point(236, 370),
                Size = new Size(this.ClientSize.Width - 244, this.ClientSize.Height - 382),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.
Left | AnchorStyles.Right
            };
            this.Controls.Add(txtOutput);

            // При ресайзе — упростим поведение
            this.Resize += (s, e) =>
            {
                pnlMenu.Height = this.ClientSize.Height - 16;
                pnlInputs.Width = this.ClientSize.Width - pnlInputs.Left - 8;
                txtOutput.Width = this.ClientSize.Width - txtOutput.Left - 8;
                txtOutput.Height = this.ClientSize.Height - txtOutput.Top - 8;
            };
        }

        private Button CreateMenuButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Location = new Point(10, top),
                Size = new Size(200, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
        }

        private void SetupMode(int mode)
        {
            currentMode = mode;
            ClearInputs();
            txtOutput.Clear();

            switch (mode)
            {
                case 1:
                    // a и b по x,y,z
                    AddLabel("Вычисление a и b", new Point(10, 10), bold: true);
                    AddTextBox("x", "x:", "0", 40);
                    AddTextBox("y", "y:", "0", 90);
                    AddTextBox("z", "z:", "0", 140);
                    break;

                case 2:
                    // Круг/Шар по r
                    AddLabel("Длина окружности, площадь круга, объём шара", new Point(10, 10), bold: true);
                    AddTextBox("r", "Радиус r:", "0", 40);
                    break;

                case 3:
                    // максимум и сортировка
                    AddLabel("Максимум и сортировка (3 числа)", new Point(10, 10), bold: true);
                    AddTextBox("x", "Первое число x:", "0", 40);
                    AddTextBox("y", "Второе число y:", "0", 90);
                    AddTextBox("z", "Третье число z:", "0", 140);
                    break;

                case 4:
                    // площади по k — сначала k
                    AddLabel("Площади различных фигур (k 1..6)", new Point(10, 10), bold: true);
                    AddLabel("Выберите k (1..6):", new Point(10, 40));
                    cbK = new ComboBox { Location = new Point(160, 36), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
                    cbK.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6" });
                    cbK.SelectedIndexChanged += CbK_SelectedIndexChanged;
                    pnlInputs.Controls.Add(cbK);
                    break;

                case 5:
                    // инфо о самолёте
                    AddLabel("Информация о самолёте", new Point(10, 10), bold: true);
                    AddTextBox("Model", "Модель:", "", 40);
                    AddTextBox("Airline", "Авиакомпания:", "", 90);
                    AddTextBox("Capacity", "Вместимость (чел):", "0", 140);
                    AddTextBox("Range", "Дальность (км):", "0", 190);
                    break;
            }
        }

        private void CbK_SelectedIndexChanged(object sender, EventArgs e)
        {
            // При выборе k — показываем соответствующие поля
            if (cbK == null) return;
            int k = cbK.SelectedIndex + 1;
            // Удалим предыдущие поля (кроме метки и самого cbK)
            // Для удобства — удалим все потом заново добавим метку + combobox
            pnlInputs.Controls.Clear();
            cbK = new ComboBox(); // заново создадим ниже
            AddLabel("Площади различных фигур (формулы):", new Point(10, 10), bold: true);
            AddLabel("Выберите k (1–6):", new Point(10, 40));
            cbK = new ComboBox
            {
                Location = new Point(160, 36),
                Size = new Size(80, 26),
                DropDownStyle = ComboBoxStyle.
                DropDownList
            };
            cbK.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6" });
            cbK.SelectedIndex = k - 1; // вернуть выбор
            cbK.SelectedIndexChanged += CbK_SelectedIndexChanged;
            pnlInputs.Controls.Add(cbK);

            // Теперь добавить поля, зависящие от k
            // 1 – S = p * l         -> p, l
            // 2 – S = p * h / 2     -> p, h
            // 3 – S = 2 * pi * R * h -> R, h
            // 4 – S = 2 * pi * R * l -> R, l
            // 5 – S = pi * R^2      -> R
            // 6 – S = pi * R * (2h + a) -> R, h, a
            int topBase = 80;
            switch (k)
            {
                case 1:
                    AddTextBox("p", "p:", "0", topBase);
                    AddTextBox("l", "l:", "0", topBase + 50);
                    break;
                case 2:
                    AddTextBox("p", "p:", "0", topBase);
                    AddTextBox("h", "h:", "0", topBase + 50);
                    break;
                case 3:
                    AddTextBox("R", "R:", "0", topBase);
                    AddTextBox("h", "h:", "0", topBase + 50);
                    break;
                case 4:
                    AddTextBox("R", "R:", "0", topBase);
                    AddTextBox("l", "l:", "0", topBase + 50);
                    break;
                case 5:
                    AddTextBox("R", "R:", "0", topBase);
                    break;
                case 6:
                    AddTextBox("R", "R:", "0", topBase);
                    AddTextBox("h", "h:", "0", topBase + 50);
                    AddTextBox("a", "a:", "0", topBase + 100);
                    break;
            }
        }

        // ======== Создание динамических контролов ========
        private void AddLabel(string text, Point loc, bool bold = false)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = loc,
                AutoSize = true,
                Font = bold ? new Font(this.Font, FontStyle.Bold) : this.Font
            };
            pnlInputs.Controls.Add(lbl);
        }

        private void AddTextBox(string key, string label, string defaultValue, int top)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(10, top),
                Size = new Size(140, 26)
            };
            TextBox tb = new TextBox
            {
                Name = "tb_" + key,
                Text = defaultValue,
                Location = new Point(160, top - 2),
                Size = new Size(180, 26)
            };

            // Кнопка очистки рядом (опционально)
            Button btnClr = new Button
            {
                Text = "C",
                Location = new Point(350, top - 2),
                Size = new Size(30, 26)
            };
            btnClr.Click += (s, e) => tb.Clear();

            pnlInputs.Controls.Add(lbl);
            pnlInputs.Controls.Add(tb);
            pnlInputs.Controls.Add(btnClr);

            inputs[key] = tb;
        }

        private void ClearInputs()
        {
            pnlInputs.Controls.Clear();
            inputs.Clear();
            cbK = null;
        }

        // ======== Вспомогательные методы для чтения значений ========
        private bool TryGetDouble(string key, out double value)
        {
            value = 0;
            if (!inputs.ContainsKey(key))
            {
                MessageBox.Show($"Поле '{key}' не найдено.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            var ctrl = inputs[key] as TextBox;
            if (ctrl == null)
            {
                MessageBox.Show($"Поле '{key}' некорректно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!double.TryParse(ctrl.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out value))
            {
                MessageBox.
Show($"Поле '{key}' должно быть числом.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrl.Focus();
                return false;
            }
            return true;
        }

        private bool TryGetInt(string key, out int value)
        {
            value = 0;
            if (!inputs.ContainsKey(key))
            {
                MessageBox.Show($"Поле '{key}' не найдено.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            var ctrl = inputs[key] as TextBox;
            if (ctrl == null)
            {
                MessageBox.Show($"Поле '{key}' некорректно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!int.TryParse(ctrl.Text, out value))
            {
                MessageBox.Show($"Поле '{key}' должно быть целым числом.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrl.Focus();
                return false;
            }
            return true;
        }

        // ======== Основное событие: Вычислить ========
        private void BtnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                switch (currentMode)
                {
                    case 1: ComputeAB(); break;
                    case 2: ComputeCircleSphere(); break;
                    case 3: ComputeMaxAndSort(); break;
                    case 4: ComputeAreaByK(); break;
                    case 5: ComputeAirplaneInfo(); break;
                    default:
                        MessageBox.Show("Выберите пункт меню слева.", "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при вычислении:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======== Реализации пунктов ========
        private void ComputeAB()
        {
            if (!TryGetDouble("x", out double x)) return;
            if (!TryGetDouble("y", out double y)) return;
            if (!TryGetDouble("z", out double z)) return;

            // Проверки: знаменатель, логарифм
            double denom = z + (Math.Pow(x, 2) / 4.0);
            if (Math.Abs(denom) < 1e-12)
            {
                MessageBox.Show("Ошибка: деление на ноль в выражении (z + x^2/4).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Math.Abs(x) < 1e-12)
            {
                MessageBox.Show("Ошибка: x ≈ 0 — деление в выражении (x+y)/x приведёт к бесконечности.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double left = y - Math.Sqrt(Math.Abs(x));
            double right = x - y / denom;
            double product = left * right;
            double absProduct = Math.Abs(product);

            if (absProduct <= 0.0)
            {
                MessageBox.Show("Ошибка: логарифм от нуля или не положительного значения недопустим.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double a = Math.Log(absProduct);
            double b = x - (Math.Pow(x, 2) / 3.0) + (x + y) / x;

            txtOutput.Text = $"Результаты:\r\n a = {a}\r\n b = {b}";
        }

        private void ComputeCircleSphere()
        {
            if (!TryGetDouble("r", out double r)) return;
            if (r < 0)
            {
                MessageBox.Show("Радиус не может быть отрицательным.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double L = 2.0 * Math.PI * r;
            double S = Math.PI * r * r;
            double V = (4.0 / 3.0) * Math.PI * Math.Pow(r, 3);

            txtOutput.Text = $"Результаты:\r\nДлина окружности L = {L}\r\nПлощадь круга S = {S}\r\nОбъём шара V = {V}";
        }
        private void ComputeMaxAndSort()
        {
            if (!TryGetDouble("x", out double x)) return;
            if (!TryGetDouble("y", out double y)) return;
            if (!TryGetDouble("z", out double z)) return;

            double max = Math.Max(x, Math.Max(y, z));
            double[] arr = new double[] { x, y, z };
            Array.Sort(arr);

            txtOutput.Text = $"Максимальное число: {max}\r\nЧисла по возрастанию: {arr[0]}, {arr[1]}, {arr[2]}";
        }

        private void ComputeAreaByK()
        {
            // если combobox не создан или не выбран — ошибка
            if (cbK == null)
            {
                MessageBox.Show("Выберите k (1–6).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (cbK.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите k (1–6) в выпадающем списке.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int k = cbK.SelectedIndex + 1;
            double S = 0;

            switch (k)
            {
                case 1:
                    if (!TryGetDouble("p", out double p1)) return;
                    if (!TryGetDouble("l", out double l1)) return;
                    S = p1 * l1;
                    break;
                case 2:
                    if (!TryGetDouble("p", out double p2)) return;
                    if (!TryGetDouble("h", out double h2)) return;
                    S = p2 * h2 / 2.0;
                    break;
                case 3:
                    if (!TryGetDouble("R", out double R3)) return;
                    if (!TryGetDouble("h", out double h3)) return;
                    S = 2.0 * Math.PI * R3 * h3;
                    break;
                case 4:
                    if (!TryGetDouble("R", out double R4)) return;
                    if (!TryGetDouble("l", out double l4)) return;
                    S = 2.0 * Math.PI * R4 * l4;
                    break;
                case 5:
                    if (!TryGetDouble("R", out double R5)) return;
                    S = Math.PI * Math.Pow(R5, 2);
                    break;
                case 6:
                    if (!TryGetDouble("R", out double R6)) return;
                    if (!TryGetDouble("h", out double h6)) return;
                    if (!TryGetDouble("a", out double a6)) return;
                    S = Math.PI * R6 * (2.0 * h6 + a6);
                    break;
            }

            txtOutput.Text = $"k = {k}\r\nПлощадь S = {S}";
        }

        private void ComputeAirplaneInfo()
        {
            // Поддерживаем строки и целые числа для Capacity и Range
            if (!inputs.ContainsKey("Model") || !inputs.ContainsKey("Airline") || !inputs.ContainsKey("Capacity") || !inputs.ContainsKey("Range"))
            {
                MessageBox.Show("Заполните все поля для информации о самолёте.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var model = (inputs["Model"] as TextBox).Text;
            var airline = (inputs["Airline"] as TextBox).Text;
            if (string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(airline))
            {
                MessageBox.Show("Модель и авиакомпания не могут быть пустыми.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!TryGetInt("Capacity", out int capacity)) return;
            if (!TryGetInt("Range", out int range)) return;

            string info = "=== Информация о самолёте ===\r\n" +
                          $"Модель: {model}\r\n" +
                          $"Авиакомпания: {airline}\r\n" +
                          $"Вместимость: {capacity} пассажиров\r\n" +
                          $"Дальность полёта: {range} км";

            txtOutput.Text = info;
        }
    }
}

