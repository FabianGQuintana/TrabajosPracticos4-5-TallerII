using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace TrabajoPractico4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Handlers para restringir ingreso a dígitos
            TBDesde.KeyPress += TBDesde_KeyPress;
            TBHasta.KeyPress += TBHasta_KeyPress;

            // Si no conectaste los Click en el diseñador, podés hacerlo acá:
            // BGenerar.Click += BGenerar_Click;
            // BNumPar.Click += BNumPar_Click;
            // BImpar.Click += BImpar_Click;
            // BPrimo.Click += BPrimo_Click;
        }

        // ====== Validaciones ======

        private bool validarEntradas(out int numero1, out int numero2)
        {
            numero1 = 0;
            numero2 = 0;

            // Evitar vacíos o solo espacios
            if (string.IsNullOrWhiteSpace(TBDesde.Text) || string.IsNullOrWhiteSpace(TBHasta.Text))
            {
                MessageBox.Show("Ambos campos deben estar completos y no contener solo espacios.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Convertir a int de forma segura
            if (!int.TryParse(TBDesde.Text, out numero1))
            {
                MessageBox.Show("El campo 'Desde' debe ser un número entero válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TBDesde.Focus();
                return false;
            }

            if (!int.TryParse(TBHasta.Text, out numero2))
            {
                MessageBox.Show("El campo 'Hasta' debe ser un número entero válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TBHasta.Focus();
                return false;
            }

            // Aceptamos igualdad (genera un único número). Si querés forzar menor estricto, cambiá a (numero1 >= numero2).
            if (numero1 > numero2)
            {
                MessageBox.Show("'Desde' no puede ser mayor que 'Hasta'.", "Rango inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void TBDesde_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir dígitos y teclas de control (retroceso, suprimir, flechas)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void TBHasta_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // ====== Helpers ======

        private static bool EsPrimo(int n)
        {
            if (n < 2) return false;
            if (n % 2 == 0) return n == 2;
            int r = (int)Math.Sqrt(n);
            for (int i = 3; i <= r; i += 2)
                if (n % i == 0) return false;
            return true;
        }

        private List<int> Rango(int desde, int hasta)
        {
            var lista = new List<int>(Math.Max(0, (hasta - desde) + 1));
            for (int i = desde; i <= hasta; i++)
                lista.Add(i);
            return lista;
        }

        private void CargarLista(IEnumerable<int> nums)
        {
            LBNum.Items.Clear();
            foreach (var n in nums)
                LBNum.Items.Add(n);

            if (LBNum.Items.Count > 0)
            {
                LBNum.SelectedIndex = 0;
                LBNum.Focus();
            }
        }

        // ====== Botones ======

        private void BGenerar_Click(object sender, EventArgs e)
        {
            if (!validarEntradas(out int desde, out int hasta)) return;

            var todos = Rango(desde, hasta);
            CargarLista(todos);
        }

        private void BNumPar_Click(object sender, EventArgs e)
        {
            if (!validarEntradas(out int desde, out int hasta)) return;
            var pares = Rango(desde, hasta).Where(n => n % 2 == 0);
            CargarLista(pares);
        }

        private void BImpar_Click(object sender, EventArgs e)
        {
            if (!validarEntradas(out int desde, out int hasta)) return;
            var impares = Rango(desde, hasta).Where(n => n % 2 != 0);
            CargarLista(impares);
        }

        private void BPrimo_Click(object sender, EventArgs e)
        {
            if (!validarEntradas(out int desde, out int hasta)) return;
            var primos = Rango(desde, hasta).Where(EsPrimo);
            CargarLista(primos);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // No hace nada; podés dejarlo vacío
        }

    }
}
